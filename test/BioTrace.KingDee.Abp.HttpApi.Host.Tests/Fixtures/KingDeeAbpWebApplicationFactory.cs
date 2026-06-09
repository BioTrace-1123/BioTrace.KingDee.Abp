using BioTrace.KingDee.Abp.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BioTrace.KingDee.Abp.Fixtures;

public class KingDeeAbpWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string BaseUrl = "http://127.0.0.1:17443";

    private static bool _postgresChecked;
    private static bool _postgresAvailable;

    public static async Task EnsurePostgresReadyAsync(CancellationToken cancellationToken = default)
    {
        if (_postgresChecked)
        {
            if (!_postgresAvailable)
            {
                throw new InvalidOperationException(PostgresAvailability.SkipReason);
            }

            return;
        }

        _postgresAvailable = await PostgresAvailability.IsAvailableAsync(cancellationToken);
        _postgresChecked = true;

        if (!_postgresAvailable)
        {
            throw new InvalidOperationException(PostgresAvailability.SkipReason);
        }

        await PostgresAvailability.EnsureTestDatabasesAsync(cancellationToken);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        builder.UseSetting(WebHostDefaults.ServerUrlsKey, BaseUrl);

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IStartupFilter, IntegrationTestHttpsStartupFilter>();
        });

        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            var postgresBase = IntegrationTestPostgresSettings.GetConnectionBase();

            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["App:SelfUrl"] = BaseUrl,
                ["App:CorsOrigins:0"] = BaseUrl,
                ["AuthServer:Authority"] = BaseUrl,
                ["AuthServer:AllowPasswordGrantForIntegrationTests"] = "true",
                ["AuthServer:SwaggerClientId"] = "BioTrace_KingDee_Abp_Swagger",
                ["ConnectionStrings:Abp"] = $"{postgresBase};Database=BioTrace_Abp_Test",
                ["ConnectionStrings:KingDee"] = $"{postgresBase};Database=BioTrace_KingDee_Test",
                ["KingDee:ServerUrl"] = "http://127.0.0.1/k3cloud/",
                ["KingDee:AcctId"] = "test-acct-id",
                ["KingDee:AppId"] = "test-app-id",
                ["KingDee:AppSecret"] = "test-app-secret",
                ["KingDee:UserName"] = "Administrator",
                ["KingDee:AuthMode"] = "ThirdPartyAuth",
                ["KingDee:RunMigrations"] = "true",
                ["OpenIddict:Applications:IntegrationTests:ClientId"] = OpenIddictTokenClient.ClientId,
                ["OpenIddict:Applications:IntegrationTests:ClientSecret"] = OpenIddictTokenClient.ClientSecret,
                ["Host:WaitForDatabase"] = "false"
            });
        });
    }

    protected override void ConfigureClient(HttpClient client)
    {
        client.BaseAddress = new Uri(BaseUrl);
        client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
        client.DefaultRequestHeaders.TryAddWithoutValidation("X-Forwarded-Proto", "https");
    }
}
