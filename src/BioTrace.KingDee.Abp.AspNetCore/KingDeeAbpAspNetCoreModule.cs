using BioTrace.KingDee.Abp.KingDee;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.AspNetCore;
using Volo.Abp.Modularity;

namespace BioTrace.KingDee.Abp;

[DependsOn(
    typeof(AbpAspNetCoreModule),
    typeof(AbpApplicationModule))]
public class KingDeeAbpAspNetCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        Configure<KingDeeAbpOptions>(options => configuration.GetSection("KingDee").Bind(options));

        var kingDeeOptions = context.Services.ExecutePreConfiguredActions<KingDeeAbpOptions>();
        ValidateKingDeeOptions(kingDeeOptions);

        context.Services.AddMemoryCache();

        context.Services.AddHttpClient("KingDee.Api", client =>
        {
            ConfigureHttpClient(client, kingDeeOptions);
        });
    }

    protected virtual void ConfigureHttpClient(HttpClient client, KingDeeAbpOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ServerUrl))
        {
            client.BaseAddress = new Uri(options.ServerUrl);
        }

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 300);
    }

    protected virtual void ValidateKingDeeOptions(KingDeeAbpOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ServerUrl))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeServerUrlNotConfigured);
        }

        if (string.IsNullOrWhiteSpace(options.AcctId))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("Reason", "AcctId is required.");
        }

        if (options.AuthMode == KingDeeAuthMode.ThirdPartyAuth)
        {
            if (string.IsNullOrWhiteSpace(options.AppId) || string.IsNullOrWhiteSpace(options.AppSecret))
            {
                throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                    .WithData("Reason", "AppId and AppSecret are required for ThirdPartyAuth.");
            }
        }
        else if (string.IsNullOrWhiteSpace(options.UserName) ||
                 (options.AuthMode == KingDeeAuthMode.ValidateUser && string.IsNullOrWhiteSpace(options.Password)))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("Reason", "UserName and Password are required for session auth modes.");
        }
    }
}
