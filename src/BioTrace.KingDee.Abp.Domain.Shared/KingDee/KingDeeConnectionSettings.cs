namespace BioTrace.KingDee.Abp;

/// <summary>运行时解析后的金蝶连接配置（租户 Setting 与全局 Options 合并结果）。</summary>
public class KingDeeConnectionSettings
{
    public string ServerUrl { get; set; } = string.Empty;
    public string AcctId { get; set; } = string.Empty;
    public string AppId { get; set; } = string.Empty;
    public string AppSecret { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Lcid { get; set; } = 2052;
    public KingDeeAuthMode AuthMode { get; set; } = KingDeeAuthMode.ThirdPartyAuth;
    public string? ProxyUrl { get; set; }
    public int SessionRefreshMinutes { get; set; } = 30;
    public int SessionSlidingMinutes { get; set; } = 10;
    public int SessionAbsoluteMinutes { get; set; } = 30;
    public int TimeoutSeconds { get; set; } = 300;
    public bool EnableRequestLogging { get; set; }
    public bool EnableResponseLogging { get; set; }
    public string ScopeKey { get; set; } = "host";
}
