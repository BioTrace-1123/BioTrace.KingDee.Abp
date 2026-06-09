using System.Text;
using Volo.Abp.Timing;

namespace BioTrace.KingDee.Abp.KingDee;

/// <summary>
/// 金蝶 K3 Cloud 会话信息（非 Bearer Token）。AccessToken 存的是 ASP.NET SessionId。
/// </summary>
public class KingDeeToken
{
    public string AccessToken { get; set; } = string.Empty;

    public string KdSvcSessionId { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Session";

    public DateTime ExpiresAt { get; set; }

    public bool IsExpired(IClock clock) => clock.Now.ToUniversalTime() >= ExpiresAt;

    public bool IsAboutToExpire(IClock clock) => clock.Now.ToUniversalTime().AddMinutes(5) >= ExpiresAt;

    public string GetCookieHeader()
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(KdSvcSessionId))
        {
            sb.Append("kdservice-sessionid=").Append(KdSvcSessionId).Append("; ");
        }

        sb.Append("ASP.NET_SessionId=").Append(AccessToken);
        return sb.ToString();
    }
}
