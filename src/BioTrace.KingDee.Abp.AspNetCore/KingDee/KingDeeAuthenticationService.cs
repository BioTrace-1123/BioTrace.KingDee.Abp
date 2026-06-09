using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Timing;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeAuthenticationService : IKingDeeAuthenticationService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> SessionSemaphores = new();

    private static readonly JsonSerializerOptions LoginJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly KingDeeConnectionSettings _settings;
    private readonly IKingDeeSessionCache _sessionCache;
    private readonly ILogger<KingDeeAuthenticationService> _logger;
    private readonly IClock _clock;

    public KingDeeAuthenticationService(
        HttpClient httpClient,
        KingDeeConnectionSettings settings,
        IKingDeeSessionCache sessionCache,
        ILogger<KingDeeAuthenticationService> logger,
        IClock clock)
    {
        _httpClient = httpClient;
        _settings = settings;
        _sessionCache = sessionCache;
        _logger = logger;
        _clock = clock;
    }

    public virtual async Task<KingDeeToken> GetSessionAsync(CancellationToken cancellationToken = default)
    {
        if (_settings.AuthMode == KingDeeAuthMode.ThirdPartyAuth)
        {
            return new KingDeeToken
            {
                ExpiresAt = _clock.Now.ToUniversalTime().AddHours(1)
            };
        }

        var cacheKey = GetSessionCacheKey();
        var cached = await _sessionCache.GetTokenAsync(cacheKey);
        if (cached != null && !cached.IsAboutToExpire(_clock))
        {
            return cached;
        }

        return await RefreshSessionAsync(cancellationToken);
    }

    public virtual async Task<KingDeeToken> RefreshSessionAsync(CancellationToken cancellationToken = default)
    {
        var cacheKey = GetSessionCacheKey();
        var sem = SessionSemaphores.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
        await sem.WaitAsync(cancellationToken);
        try
        {
            var cached = await _sessionCache.GetTokenAsync(cacheKey);
            if (cached != null && !cached.IsAboutToExpire(_clock))
            {
                return cached;
            }

            _logger.LogInformation("金蝶登录，认证方式: {AuthMode}", _settings.AuthMode);

            var token = _settings.AuthMode switch
            {
                KingDeeAuthMode.ValidateUser => await LoginValidateUserAsync(cancellationToken),
                KingDeeAuthMode.LoginByAppSecret => await LoginByAppSecretAsync(cancellationToken),
                KingDeeAuthMode.ThirdPartyAuth => new KingDeeToken { ExpiresAt = _clock.Now.ToUniversalTime().AddHours(1) },
                _ => throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                    .WithData("Reason", $"不支持的认证模式: {_settings.AuthMode}")
            };

            var sliding = TimeSpan.FromMinutes(_settings.SessionSlidingMinutes > 0 ? _settings.SessionSlidingMinutes : 10);
            var absolute = TimeSpan.FromMinutes(_settings.SessionAbsoluteMinutes > 0 ? _settings.SessionAbsoluteMinutes : 30);
            token.ExpiresAt = _clock.Now.ToUniversalTime().Add(absolute);
            await _sessionCache.SetSessionAsync(cacheKey, token, sliding, absolute);
            return token;
        }
        finally
        {
            sem.Release();
        }
    }

    public virtual Task InvalidateSessionCacheAsync(CancellationToken cancellationToken = default)
    {
        return _sessionCache.RemoveTokenAsync(GetSessionCacheKey());
    }

    private async Task<KingDeeToken> LoginValidateUserAsync(CancellationToken cancellationToken)
    {
        var body = new ValidateUserRequest
        {
            AcctId = _settings.AcctId,
            UserName = _settings.UserName,
            Password = _settings.Password,
            Lcid = _settings.Lcid
        };

        var url = BuildServiceUrl(KingDeeApiPaths.ValidateUser);
        var json = JsonSerializer.Serialize(body, LoginJsonOptions);
        var response = await PostRawAsync(url, json, cancellationToken);
        return ParseLoginResponse(response);
    }

    private async Task<KingDeeToken> LoginByAppSecretAsync(CancellationToken cancellationToken)
    {
        var body = new LoginByAppSecretRequest
        {
            AcctId = _settings.AcctId,
            UserName = _settings.UserName,
            AppId = _settings.AppId,
            AppSecret = _settings.AppSecret,
            Lcid = _settings.Lcid
        };

        var url = BuildServiceUrl(KingDeeApiPaths.LoginByAppSecret);
        var json = JsonSerializer.Serialize(body, LoginJsonOptions);
        var response = await PostRawAsync(url, json, cancellationToken);
        return ParseLoginResponse(response);
    }

    private static KingDeeToken ParseLoginResponse(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        var root = doc.RootElement;

        int? loginType = null;
        if (root.TryGetProperty("LoginResultType", out var lrt))
        {
            if (lrt.ValueKind == JsonValueKind.Number)
            {
                loginType = lrt.GetInt32();
            }
            else if (lrt.ValueKind == JsonValueKind.String && int.TryParse(lrt.GetString(), out var n))
            {
                loginType = n;
            }
        }

        if (loginType != 1)
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("LoginResultType", loginType?.ToString() ?? "null");
        }

        var kdSvc = root.TryGetProperty("KDSVCSessionId", out var kds)
            ? kds.GetString() ?? string.Empty
            : string.Empty;

        string? sessionId = null;
        if (root.TryGetProperty("Context", out var ctx) && ctx.ValueKind == JsonValueKind.Object
            && ctx.TryGetProperty("SessionId", out var sid))
        {
            sessionId = sid.GetString();
        }

        if (string.IsNullOrEmpty(sessionId))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("Reason", "登录响应缺少 Context.SessionId");
        }

        return new KingDeeToken
        {
            AccessToken = sessionId,
            KdSvcSessionId = kdSvc,
            TokenType = "Session"
        };
    }

    private async Task<string> PostRawAsync(string url, string json, CancellationToken cancellationToken)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        if (_settings.EnableRequestLogging)
        {
            _logger.LogDebug("金蝶登录请求: {Url}, Body: {Body}", url, json);
        }

        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (_settings.EnableResponseLogging)
        {
            _logger.LogDebug("金蝶登录响应: StatusCode={StatusCode}, Body={Body}", response.StatusCode, responseContent);
        }

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("StatusCode", (int)response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("StatusCode", (int)response.StatusCode)
                .WithData("Response", responseContent);
        }

        return responseContent;
    }

    private string BuildServiceUrl(string stubFile)
    {
        var baseUrl = _settings.ServerUrl.TrimEnd('/');
        var stub = stubFile.TrimStart('/');
        return $"{baseUrl}/{stub}";
    }

    private string GetSessionCacheKey()
    {
        var userPart = _settings.AuthMode == KingDeeAuthMode.ValidateUser
            ? _settings.UserName
            : _settings.UserName;
        return $"KingDee_Session_{_settings.ScopeKey}_{_settings.ServerUrl}_{_settings.AcctId}_{userPart}_{_settings.AuthMode}";
    }

    private sealed class ValidateUserRequest
    {
        [JsonPropertyName("acctID")]
        public string AcctId { get; set; } = string.Empty;

        [JsonPropertyName("username")]
        public string UserName { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("lcid")]
        public int Lcid { get; set; }
    }

    private sealed class LoginByAppSecretRequest
    {
        [JsonPropertyName("acctID")]
        public string AcctId { get; set; } = string.Empty;

        [JsonPropertyName("username")]
        public string UserName { get; set; } = string.Empty;

        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        [JsonPropertyName("appSecret")]
        public string AppSecret { get; set; } = string.Empty;

        [JsonPropertyName("lcid")]
        public int Lcid { get; set; }
    }
}
