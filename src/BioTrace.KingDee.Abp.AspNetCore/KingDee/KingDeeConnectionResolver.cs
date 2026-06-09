using BioTrace.KingDee.Abp.Settings;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Settings;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeConnectionResolver : IKingDeeConnectionResolver, ITransientDependency
{
    private readonly ISettingProvider _settingProvider;
    private readonly IOptions<KingDeeAbpOptions> _defaultOptions;
    private readonly ICurrentTenant _currentTenant;

    public KingDeeConnectionResolver(
        ISettingProvider settingProvider,
        IOptions<KingDeeAbpOptions> defaultOptions,
        ICurrentTenant currentTenant)
    {
        _settingProvider = settingProvider;
        _defaultOptions = defaultOptions;
        _currentTenant = currentTenant;
    }

    public virtual async Task<KingDeeConnectionSettings> ResolveAsync(CancellationToken cancellationToken = default)
    {
        var defaults = _defaultOptions.Value;
        var scopeKey = _currentTenant.Id?.ToString("D") ?? "host";

        var serverUrl = await GetSettingOrDefaultAsync(KingDeeSettingNames.ServerUrl, defaults.ServerUrl);
        var acctId = await GetSettingOrDefaultAsync(KingDeeSettingNames.AcctId, defaults.AcctId);
        var authModeStr = await GetSettingOrDefaultAsync(KingDeeSettingNames.AuthMode, defaults.AuthMode.ToString());
        var appId = await GetSettingOrDefaultAsync(KingDeeSettingNames.AppId, defaults.AppId);
        var appSecret = await GetSettingOrDefaultAsync(KingDeeSettingNames.AppSecret, defaults.AppSecret);
        var userName = await GetSettingOrDefaultAsync(KingDeeSettingNames.UserName, defaults.UserName);
        var password = await GetSettingOrDefaultAsync(KingDeeSettingNames.Password, defaults.Password);
        var lcidStr = await GetSettingOrDefaultAsync(KingDeeSettingNames.Lcid, defaults.Lcid.ToString());

        Enum.TryParse<KingDeeAuthMode>(authModeStr, ignoreCase: true, out var authMode);
        if (!Enum.IsDefined(authMode))
        {
            authMode = defaults.AuthMode;
        }

        int.TryParse(lcidStr, out var lcid);
        if (lcid == 0)
        {
            lcid = defaults.Lcid;
        }

        return new KingDeeConnectionSettings
        {
            ServerUrl = serverUrl,
            AcctId = acctId,
            AuthMode = authMode,
            AppId = appId,
            AppSecret = appSecret,
            UserName = userName,
            Password = password,
            Lcid = lcid,
            ProxyUrl = defaults.ProxyUrl,
            SessionRefreshMinutes = defaults.SessionRefreshMinutes,
            SessionSlidingMinutes = defaults.SessionSlidingMinutes,
            SessionAbsoluteMinutes = defaults.SessionAbsoluteMinutes,
            TimeoutSeconds = defaults.TimeoutSeconds,
            EnableRequestLogging = defaults.EnableRequestLogging,
            EnableResponseLogging = defaults.EnableResponseLogging,
            ScopeKey = scopeKey
        };
    }

    protected virtual async Task<string> GetSettingOrDefaultAsync(string settingName, string defaultValue)
    {
        var value = await _settingProvider.GetOrNullAsync(settingName);
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }
}
