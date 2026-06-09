using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using BioTrace.KingDee.Abp.KingDee.Models;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Timing;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeApiClient : IKingDeeApiClient
{
    public const int DefaultBillQueryBillNoChunkSize = 30;

    private static readonly JsonSerializerOptions BillQueryJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly KingDeeConnectionSettings _settings;
    private readonly IKingDeeAuthenticationService _authService;
    private readonly ILogger<KingDeeApiClient> _logger;
    private readonly IClock _clock;

    public KingDeeApiClient(
        HttpClient httpClient,
        KingDeeConnectionSettings settings,
        IKingDeeAuthenticationService authService,
        ILogger<KingDeeApiClient> logger,
        IClock clock)
    {
        _httpClient = httpClient;
        _settings = settings;
        _authService = authService;
        _logger = logger;
        _clock = clock;
        _httpClient.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds > 0 ? settings.TimeoutSeconds : 300);
        if (_httpClient.DefaultRequestHeaders.Accept.Count == 0)
        {
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
        }
    }

    public virtual Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input, CancellationToken cancellationToken = default)
    {
        var query = new KingDeeBillQueryRequest
        {
            FormId = input.FormId,
            FieldKeys = input.FieldKeys,
            FilterString = input.FilterString ?? string.Empty,
            OrderString = input.OrderString ?? string.Empty,
            TopRowCount = input.TopRowCount,
            StartRow = input.StartRow,
            Limit = input.Limit
        };
        return ExecuteBillQueryAsync(query, cancellationToken);
    }

    public virtual Task<string> ExecuteBillQueryAsync(KingDeeBillQueryRequest query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var requestPayload = new { data = query };
        var json = JsonSerializer.Serialize(requestPayload, BillQueryJsonOptions);
        return PostKdsvcAsync(KingDeeApiPaths.ExecuteBillQuery, json, cancellationToken);
    }

    public virtual async Task<string> ExecuteBillQueryByBillNosAsync(
        string formId,
        string fieldKeys,
        Func<IReadOnlyList<string>, string> buildFilterFromBillNos,
        IReadOnlyList<string> billNos,
        string? orderString = null,
        int billNoChunkSize = DefaultBillQueryBillNoChunkSize,
        int limit = 2000,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(buildFilterFromBillNos);
        ArgumentNullException.ThrowIfNull(billNos);

        var normalized = billNos
            .Select(b => b?.Trim())
            .Where(b => !string.IsNullOrEmpty(b))
            .Select(b => b!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (normalized.Count == 0)
        {
            return "[]";
        }

        var chunkSize = billNoChunkSize > 0 ? billNoChunkSize : DefaultBillQueryBillNoChunkSize;
        var merged = new JsonArray();
        for (var i = 0; i < normalized.Count; i += chunkSize)
        {
            var take = Math.Min(chunkSize, normalized.Count - i);
            var chunk = normalized.GetRange(i, take);
            var filter = buildFilterFromBillNos(chunk);
            var json = await ExecuteBillQueryAsync(
                new KingDeeBillQueryRequest
                {
                    FormId = formId,
                    FieldKeys = fieldKeys,
                    FilterString = filter,
                    OrderString = orderString ?? string.Empty,
                    TopRowCount = Math.Max(chunk.Count, 1),
                    StartRow = 0,
                    Limit = limit
                },
                cancellationToken);

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return json;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                merged.Add(JsonNode.Parse(el.GetRawText())!);
            }
        }

        return merged.ToJsonString(BillQueryJsonOptions);
    }

    public virtual Task<string> ViewAsync(string formId, string data, CancellationToken cancellationToken = default)
        => ExecuteFormAsync(KingDeeApiPaths.View, formId, data, cancellationToken);

    public virtual Task<string> ViewByNumberAsync(string formId, string number, CancellationToken cancellationToken = default)
    {
        var dataJson = SerializeRequest(new { Number = number, Id = "" });
        return ExecuteFormAsync(KingDeeApiPaths.View, formId, dataJson, cancellationToken);
    }

    public virtual Task<string> ViewByIdAsync(string formId, string id, CancellationToken cancellationToken = default)
    {
        var dataJson = SerializeRequest(new { Number = "", Id = id.Trim() });
        return ExecuteFormAsync(KingDeeApiPaths.View, formId, dataJson, cancellationToken);
    }

    public virtual Task<string> SaveAsync(string formId, string data, CancellationToken cancellationToken = default)
        => ExecuteFormAsync(KingDeeApiPaths.Save, formId, data, cancellationToken);

    public virtual Task<string> SaveWithOptionsAsync(string formId, object model, KingDeeSaveOptions options, CancellationToken cancellationToken = default)
    {
        var requestData = new { formid = formId, data = options.ToApiData(model) };
        return ExecuteKdsvcRequestAsync(KingDeeApiPaths.Save, requestData, cancellationToken);
    }

    public virtual Task<string> SaveDynamicFormAsync(string formId, string saveDataJson, CancellationToken cancellationToken = default)
        => ExecuteFormAsync(KingDeeApiPaths.Save, formId, saveDataJson, cancellationToken);

    public virtual Task<string> BatchSaveAsync(string formId, IEnumerable<object> models, CancellationToken cancellationToken = default)
    {
        var modelJson = SerializeRequest(new { Model = models });
        return ExecuteFormAsync(KingDeeApiPaths.BatchSave, formId, modelJson, cancellationToken);
    }

    public virtual Task<string> SubmitAsync(string formId, string data, CancellationToken cancellationToken = default)
        => ExecuteFormAsync(KingDeeApiPaths.Submit, formId, data, cancellationToken);

    public virtual Task<string> SubmitByNumbersAsync(string formId, params string[] numbers)
    {
        var dataJson = SerializeRequest(new { CreateOrgId = "0", Numbers = numbers, Ids = "" });
        return ExecuteFormAsync(KingDeeApiPaths.Submit, formId, dataJson);
    }

    public virtual Task<string> AuditAsync(string formId, string data, CancellationToken cancellationToken = default)
        => ExecuteFormAsync(KingDeeApiPaths.Audit, formId, data, cancellationToken);

    public virtual Task<string> AuditByNumbersAsync(string formId, params string[] numbers)
    {
        var dataJson = SerializeRequest(new { CreateOrgId = "0", Numbers = numbers, Ids = "" });
        return ExecuteFormAsync(KingDeeApiPaths.Audit, formId, dataJson);
    }

    public virtual Task<string> UnAuditByNumbersAsync(string formId, params string[] numbers)
    {
        var dataJson = SerializeRequest(new { CreateOrgId = "0", Numbers = numbers, Ids = "" });
        return ExecuteFormAsync(KingDeeApiPaths.UnAudit, formId, dataJson);
    }

    public virtual Task<string> DeleteByNumbersAsync(string formId, params string[] numbers)
    {
        var ids = string.Join(",", numbers);
        var dataJson = SerializeRequest(new { Ids = ids });
        return ExecuteFormAsync(KingDeeApiPaths.Delete, formId, dataJson);
    }

    public virtual Task<string> PushAsync(
        string sourceFormId,
        string? targetFormId,
        string ruleId,
        string[] sourceNumbers,
        string? targetOrgId = null,
        bool isEnableDefaultRule = false,
        string? targetBillTypeId = null,
        string[]? sourceIds = null)
    {
        var useIds = sourceIds is { Length: > 0 };
        var pushData = new
        {
            Ids = useIds ? string.Join(",", sourceIds!) : "",
            Numbers = useIds ? Array.Empty<string>() : sourceNumbers,
            RuleId = ruleId,
            TargetBillTypeId = string.IsNullOrWhiteSpace(targetBillTypeId) ? "" : targetBillTypeId,
            TargetOrgId = string.IsNullOrWhiteSpace(targetOrgId) ? "0" : targetOrgId,
            TargetFormId = targetFormId ?? "",
            IsEnableDefaultRule = isEnableDefaultRule.ToString().ToLowerInvariant()
        };

        var dataJson = SerializeRequest(pushData);
        return ExecuteFormAsync(KingDeeApiPaths.Push, sourceFormId, dataJson);
    }

    public virtual Task<string> PushSimpleAsync(string sourceFormId, string targetFormId, params string[] sourceNumbers)
    {
        var ruleId = $"{sourceFormId}-{targetFormId}";
        return PushAsync(sourceFormId, targetFormId, ruleId, sourceNumbers, null, true, null, null);
    }

    public virtual Task<string> ExecuteRawJsonAsync(string servicePath, string jsonBody, CancellationToken cancellationToken = default)
        => PostKdsvcAsync(servicePath, jsonBody, cancellationToken);

    public virtual Task<string> ExecuteFormAsync(string servicePath, string formId, object requestData, CancellationToken cancellationToken = default)
    {
        var data = requestData is string s ? s : SerializeRequest(requestData);
        return PostKdsvcAsync(servicePath, SerializeRequest(new { formid = formId, data }), cancellationToken);
    }

    public virtual Task<string> ExecuteKdsvcRequestAsync(string servicePath, object requestData, CancellationToken cancellationToken = default)
        => PostKdsvcAsync(servicePath, SerializeRequest(requestData), cancellationToken);

    public virtual Task<string> InvokeAsync(string servicePath, object[]? parameters, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            format = 1,
            useragent = "BioTrace.KingDee.Abp",
            rid = Guid.NewGuid().ToString("N"),
            parameters = parameters ?? Array.Empty<object>(),
            timestamp = _clock.Now.ToUniversalTime().Subtract(DateTime.UnixEpoch).TotalSeconds.ToString("0"),
            v = "1.0"
        };

        return PostKdsvcAsync(servicePath, JsonSerializer.Serialize(payload), cancellationToken);
    }

    private async Task<string> PostKdsvcAsync(string endpoint, string json, CancellationToken cancellationToken, bool isRetry = false)
    {
        var url = BuildUrl(endpoint);

        if (_settings.EnableRequestLogging)
        {
            _logger.LogDebug("金蝶 API 请求: {Url}, Data: {Data}", url, json);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        ApplyAuthHeaders(request);

        if (_settings.AuthMode != KingDeeAuthMode.ThirdPartyAuth)
        {
            var session = await _authService.GetSessionAsync(cancellationToken);
            request.Headers.TryAddWithoutValidation("Cookie", session.GetCookieHeader());
        }

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (_settings.EnableResponseLogging)
        {
            _logger.LogDebug("金蝶 API 响应: StatusCode={StatusCode}, Body={Body}", response.StatusCode, responseContent);
        }

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            if (!isRetry && _settings.AuthMode != KingDeeAuthMode.ThirdPartyAuth)
            {
                await _authService.InvalidateSessionCacheAsync(cancellationToken);
                await _authService.RefreshSessionAsync(cancellationToken);
                return await PostKdsvcAsync(endpoint, json, cancellationToken, isRetry: true);
            }

            throw new BusinessException(AbpErrorCodes.KingDeeApiCallFailed)
                .WithData("ServicePath", endpoint)
                .WithData("StatusCode", (int)response.StatusCode)
                .WithData("Response", responseContent);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new BusinessException(AbpErrorCodes.KingDeeApiCallFailed)
                .WithData("ServicePath", endpoint)
                .WithData("StatusCode", (int)response.StatusCode)
                .WithData("Response", responseContent);
        }

        return responseContent;
    }

    private void ApplyAuthHeaders(HttpRequestMessage request)
    {
        if (_settings.AuthMode != KingDeeAuthMode.ThirdPartyAuth)
        {
            return;
        }

        request.Headers.TryAddWithoutValidation("X-KDApi-AcctID", _settings.AcctId);
        request.Headers.TryAddWithoutValidation("X-KDApi-AppID", _settings.AppId);
        request.Headers.TryAddWithoutValidation("X-KDApi-AppSec", _settings.AppSecret);
        request.Headers.TryAddWithoutValidation("X-KDApi-UserName", _settings.UserName);
        request.Headers.TryAddWithoutValidation("X-KDApi-LCID", _settings.Lcid.ToString());
        request.Headers.TryAddWithoutValidation("X-KDApi-ServerUrl", _settings.ServerUrl);
    }

    private string BuildUrl(string endpoint)
    {
        if (string.IsNullOrWhiteSpace(_settings.ServerUrl))
        {
            throw new BusinessException(AbpErrorCodes.KingDeeServerUrlNotConfigured);
        }

        var baseUrl = _settings.ServerUrl.TrimEnd('/');
        var path = endpoint.TrimStart('/');
        return $"{baseUrl}/{path}";
    }

    private static string SerializeRequest(object data)
    {
        return JsonSerializer.Serialize(data, GetJsonSerializerOptions());
    }

    private static JsonSerializerOptions GetJsonSerializerOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
            PropertyNameCaseInsensitive = true,
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }
}

public static class KingDeeHttpClientNames
{
    public const string ApiClient = "KingDee.Api";
}
