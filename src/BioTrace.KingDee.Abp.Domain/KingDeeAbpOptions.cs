namespace BioTrace.KingDee.Abp;

public class KingDeeAbpOptions
{
    /// <summary>金蝶 K/3 Cloud 服务地址，如 https://your-server/k3cloud/</summary>
    public string ServerUrl { get; set; } = string.Empty;

    /// <summary>账套 ID（X-KDApi-AcctID）</summary>
    public string AcctId { get; set; } = string.Empty;

    /// <summary>第三方应用 ID（X-KDApi-AppID）</summary>
    public string AppId { get; set; } = string.Empty;

    /// <summary>第三方应用密钥（X-KDApi-AppSec）</summary>
    public string AppSecret { get; set; } = string.Empty;

    /// <summary>用户名（ValidateUser 模式）</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>密码（ValidateUser 模式）</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>语系，默认简体中文 2052</summary>
    public int Lcid { get; set; } = 2052;

    /// <summary>认证模式：ThirdPartyAuth（推荐）或 ValidateUser</summary>
    public KingDeeAuthMode AuthMode { get; set; } = KingDeeAuthMode.ThirdPartyAuth;

    /// <summary>HTTP 代理地址（可选）</summary>
    public string? ProxyUrl { get; set; }

    /// <summary>会话刷新间隔（分钟，ValidateUser 模式）</summary>
    public int SessionRefreshMinutes { get; set; } = 30;

    /// <summary>会话滑动过期（分钟）</summary>
    public int SessionSlidingMinutes { get; set; } = 10;

    /// <summary>会话绝对过期（分钟）</summary>
    public int SessionAbsoluteMinutes { get; set; } = 30;

    /// <summary>HTTP 请求超时（秒）</summary>
    public int TimeoutSeconds { get; set; } = 300;

    /// <summary>是否记录请求调试日志</summary>
    public bool EnableRequestLogging { get; set; }

    /// <summary>是否记录响应调试日志</summary>
    public bool EnableResponseLogging { get; set; }

    /// <summary>本模块审计/同步日志库连接名</summary>
    public string ConnectionStringName { get; set; } = KingDeeAbpDbProperties.ConnectionStringName;

    /// <summary>是否在启动时迁移 KingDee 模块数据库</summary>
    public bool RunMigrations { get; set; } = true;
}

