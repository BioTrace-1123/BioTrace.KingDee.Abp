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

        context.Services.AddHttpClient(KingDeeHttpClientNames.ApiClient, client =>
        {
            if (!string.IsNullOrWhiteSpace(kingDeeOptions.ServerUrl))
            {
                client.BaseAddress = new Uri(kingDeeOptions.ServerUrl);
            }

            client.Timeout = TimeSpan.FromMinutes(2);
        });

        context.Services.AddTransient<IKingDeeApiClient, KingDeeApiClient>();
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
        else if (string.IsNullOrWhiteSpace(options.UserName) || string.IsNullOrWhiteSpace(options.Password))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("Reason", "UserName and Password are required for ValidateUser.");
        }
    }
}
