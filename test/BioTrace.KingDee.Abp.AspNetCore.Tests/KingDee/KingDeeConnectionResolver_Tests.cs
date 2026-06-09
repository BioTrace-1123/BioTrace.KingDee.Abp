using BioTrace.KingDee.Abp.Settings;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Settings;
using Xunit;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeConnectionResolver_Tests
{
    [Fact]
    public async Task ResolveAsync_should_merge_tenant_setting_over_global_default()
    {
        var settingProvider = Substitute.For<ISettingProvider>();
        settingProvider.GetOrNullAsync(KingDeeSettingNames.ServerUrl).Returns("https://tenant.k3cloud/");
        settingProvider.GetOrNullAsync(KingDeeSettingNames.AcctId).Returns("TENANT_ACCT");
        settingProvider.GetOrNullAsync(KingDeeSettingNames.AuthMode).Returns((string?)null);
        settingProvider.GetOrNullAsync(KingDeeSettingNames.AppId).Returns((string?)null);
        settingProvider.GetOrNullAsync(KingDeeSettingNames.AppSecret).Returns((string?)null);
        settingProvider.GetOrNullAsync(KingDeeSettingNames.UserName).Returns((string?)null);
        settingProvider.GetOrNullAsync(KingDeeSettingNames.Password).Returns((string?)null);
        settingProvider.GetOrNullAsync(KingDeeSettingNames.Lcid).Returns((string?)null);

        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.Id.Returns(tenantId);

        var options = Options.Create(new KingDeeAbpOptions
        {
            ServerUrl = "https://host.k3cloud/",
            AcctId = "HOST_ACCT",
            AppId = "host-app",
            AppSecret = "host-secret",
            AuthMode = KingDeeAuthMode.ThirdPartyAuth
        });

        var resolver = new KingDeeConnectionResolver(settingProvider, options, currentTenant);
        var settings = await resolver.ResolveAsync();

        settings.ServerUrl.ShouldBe("https://tenant.k3cloud/");
        settings.AcctId.ShouldBe("TENANT_ACCT");
        settings.AppId.ShouldBe("host-app");
        settings.ScopeKey.ShouldBe(tenantId.ToString("D"));
    }

    [Fact]
    public async Task ResolveAsync_should_use_host_defaults_when_no_tenant()
    {
        var settingProvider = Substitute.For<ISettingProvider>();
        settingProvider.GetOrNullAsync(Arg.Any<string>()).Returns((string?)null);

        var currentTenant = Substitute.For<ICurrentTenant>();
        currentTenant.Id.Returns((Guid?)null);

        var options = Options.Create(new KingDeeAbpOptions
        {
            ServerUrl = "https://host.k3cloud/",
            AcctId = "HOST_ACCT",
            AuthMode = KingDeeAuthMode.ValidateUser,
            UserName = "admin",
            Password = "pwd"
        });

        var resolver = new KingDeeConnectionResolver(settingProvider, options, currentTenant);
        var settings = await resolver.ResolveAsync();

        settings.ServerUrl.ShouldBe("https://host.k3cloud/");
        settings.AcctId.ShouldBe("HOST_ACCT");
        settings.UserName.ShouldBe("admin");
        settings.ScopeKey.ShouldBe("host");
    }
}
