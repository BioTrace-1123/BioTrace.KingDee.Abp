using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeApiClient : IKingDeeApiClient, ITransientDependency
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<KingDeeAbpOptions> _options;
    private readonly ILogger<KingDeeApiClient> _logger;
    private readonly SemaphoreSlim _sessionLock = new(1, 1);

    private string? _sessionId;
    private DateTime _sessionExpiresAt = DateTime.MinValue;

    public KingDeeApiClient(
        IHttpClientFactory httpClientFactory,
        IOptions<KingDeeAbpOptions> options,
        ILogger<KingDeeApiClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options;
        _logger = logger;
    }

    public Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input, CancellationToken cancellationToken = default)
    {
        var parameters = new object[]
        {
            new
            {
                input.FormId,
                input.FieldKeys,
                FilterString = input.FilterString ?? string.Empty,
                OrderString = input.OrderString ?? string.Empty,
                input.TopRowCount,
                input.StartRow,
                input.Limit
            }
        };

        return PostAsync(KingDeeApiPaths.ExecuteBillQuery, parameters, cancellationToken);
    }

    public Task<string> ViewAsync(string formId, string data, CancellationToken cancellationToken = default)
        => PostAsync(KingDeeApiPaths.View, new object[] { formId, data }, cancellationToken);

    public Task<string> SaveAsync(string formId, string data, CancellationToken cancellationToken = default)
        => PostAsync(KingDeeApiPaths.Save, new object[] { formId, data }, cancellationToken);

    public Task<string> SubmitAsync(string formId, string data, CancellationToken cancellationToken = default)
        => PostAsync(KingDeeApiPaths.Submit, new object[] { formId, data }, cancellationToken);

    public Task<string> AuditAsync(string formId, string data, CancellationToken cancellationToken = default)
        => PostAsync(KingDeeApiPaths.Audit, new object[] { formId, data }, cancellationToken);

    public Task<string> InvokeAsync(string servicePath, object[]? parameters, CancellationToken cancellationToken = default)
        => PostAsync(servicePath, parameters ?? Array.Empty<object>(), cancellationToken);

    private async Task<string> PostAsync(string servicePath, object[] parameters, CancellationToken cancellationToken)
    {
        await EnsureSessionAsync(cancellationToken);

        var options = _options.Value;
        var url = BuildServiceUrl(options.ServerUrl, servicePath);
        var client = _httpClientFactory.CreateClient(KingDeeHttpClientNames.ApiClient);

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        ApplyAuthHeaders(request, options);

        if (!string.IsNullOrWhiteSpace(_sessionId))
        {
            request.Headers.TryAddWithoutValidation("kdservice-sessionid", _sessionId);
        }

        var payload = new
        {
            format = 1,
            useragent = "BioTrace.KingDee.Abp",
            rid = Guid.NewGuid().ToString("N"),
            parameters,
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            v = "1.0"
        };

        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var response = await client.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "KingDee API call failed. Path={Path}, Status={Status}, Body={Body}",
                servicePath,
                (int)response.StatusCode,
                content);

            throw new BusinessException(AbpErrorCodes.KingDeeApiCallFailed)
                .WithData("ServicePath", servicePath)
                .WithData("StatusCode", (int)response.StatusCode)
                .WithData("Response", content);
        }

        return content;
    }

    private async Task EnsureSessionAsync(CancellationToken cancellationToken)
    {
        var options = _options.Value;
        if (options.AuthMode == KingDeeAuthMode.ThirdPartyAuth)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(_sessionId) && DateTime.UtcNow < _sessionExpiresAt)
        {
            return;
        }

        await _sessionLock.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(_sessionId) && DateTime.UtcNow < _sessionExpiresAt)
            {
                return;
            }

            _sessionId = await LoginValidateUserAsync(options, cancellationToken);
            _sessionExpiresAt = DateTime.UtcNow.AddMinutes(options.SessionRefreshMinutes);
        }
        finally
        {
            _sessionLock.Release();
        }
    }

    private async Task<string?> LoginValidateUserAsync(KingDeeAbpOptions options, CancellationToken cancellationToken)
    {
        var url = BuildServiceUrl(options.ServerUrl, KingDeeApiPaths.ValidateUser);
        var client = _httpClientFactory.CreateClient(KingDeeHttpClientNames.ApiClient);
        var cookieContainer = new CookieContainer();
        using var handler = new HttpClientHandler { CookieContainer = cookieContainer, UseCookies = true };
        using var loginClient = new HttpClient(handler) { BaseAddress = client.BaseAddress };

        var parameters = new object[] { options.AcctId, options.UserName, options.Password, options.Lcid };
        var payload = JsonSerializer.Serialize(parameters);

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        var response = await loginClient.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("StatusCode", (int)response.StatusCode)
                .WithData("Response", content);
        }

        using var document = JsonDocument.Parse(content);
        if (document.RootElement.TryGetProperty("LoginResultType", out var loginResult) &&
            loginResult.GetInt32() is not (1 or -5))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeAuthenticationFailed)
                .WithData("Response", content);
        }

        var sessionCookie = cookieContainer
            .GetCookies(new Uri(options.ServerUrl))
            .Cast<Cookie>()
            .FirstOrDefault(c => c.Name.Equals("kdservice-sessionid", StringComparison.OrdinalIgnoreCase));

        return sessionCookie?.Value;
    }

    private static void ApplyAuthHeaders(HttpRequestMessage request, KingDeeAbpOptions options)
    {
        if (options.AuthMode != KingDeeAuthMode.ThirdPartyAuth)
        {
            return;
        }

        request.Headers.TryAddWithoutValidation("X-KDApi-AcctID", options.AcctId);
        request.Headers.TryAddWithoutValidation("X-KDApi-AppID", options.AppId);
        request.Headers.TryAddWithoutValidation("X-KDApi-AppSec", options.AppSecret);
        request.Headers.TryAddWithoutValidation("X-KDApi-UserName", options.UserName);
        request.Headers.TryAddWithoutValidation("X-KDApi-LCID", options.Lcid.ToString());
        request.Headers.TryAddWithoutValidation("X-KDApi-ServerUrl", options.ServerUrl);
    }

    private static string BuildServiceUrl(string serverUrl, string servicePath)
    {
        if (string.IsNullOrWhiteSpace(serverUrl))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeServerUrlNotConfigured);
        }

        return $"{serverUrl.TrimEnd('/')}/{servicePath}";
    }
}

public static class KingDeeHttpClientNames
{
    public const string ApiClient = "KingDee.Api";
}
