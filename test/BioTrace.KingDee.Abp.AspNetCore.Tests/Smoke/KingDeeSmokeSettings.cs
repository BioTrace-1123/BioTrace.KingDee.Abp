using BioTrace.KingDee.Abp;

namespace BioTrace.KingDee.Abp.Smoke;

public static class KingDeeSmokeSettings
{
    public static string? GetSkipReason()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_SERVER_URL")))
        {
            return "未配置 KINGDEE_SERVER_URL，跳过金蝶冒烟测试。";
        }

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_ACCT_ID")))
        {
            return "未配置 KINGDEE_ACCT_ID，跳过金蝶冒烟测试。";
        }

        var hasThirdParty = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_APP_ID"))
                            && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_APP_SECRET"));
        var hasUser = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_USER_NAME"))
                      && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_PASSWORD"));

        if (!hasThirdParty && !hasUser)
        {
            return "未配置金蝶认证凭据（ThirdParty 或 User/Password），跳过冒烟测试。";
        }

        return null;
    }

    public static KingDeeConnectionSettings BuildConnectionSettings()
    {
        var authMode = Environment.GetEnvironmentVariable("KINGDEE_AUTH_MODE");
        var mode = Enum.TryParse<KingDeeAuthMode>(authMode, ignoreCase: true, out var parsed)
            ? parsed
            : (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("KINGDEE_APP_ID"))
                ? KingDeeAuthMode.ThirdPartyAuth
                : KingDeeAuthMode.ValidateUser);

        return new KingDeeConnectionSettings
        {
            ServerUrl = Environment.GetEnvironmentVariable("KINGDEE_SERVER_URL")!,
            AcctId = Environment.GetEnvironmentVariable("KINGDEE_ACCT_ID")!,
            AppId = Environment.GetEnvironmentVariable("KINGDEE_APP_ID") ?? string.Empty,
            AppSecret = Environment.GetEnvironmentVariable("KINGDEE_APP_SECRET") ?? string.Empty,
            UserName = Environment.GetEnvironmentVariable("KINGDEE_USER_NAME") ?? string.Empty,
            Password = Environment.GetEnvironmentVariable("KINGDEE_PASSWORD") ?? string.Empty,
            AuthMode = mode,
            Lcid = int.TryParse(Environment.GetEnvironmentVariable("KINGDEE_LCID"), out var lcid) ? lcid : 2052,
            ScopeKey = "smoke"
        };
    }
}
