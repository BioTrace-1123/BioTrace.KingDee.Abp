using BioTrace.KingDee.Abp.KingDee.Models;

namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeApiClient
{
    Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input, CancellationToken cancellationToken = default);

    Task<string> ExecuteBillQueryAsync(KingDeeBillQueryRequest query, CancellationToken cancellationToken = default);

    Task<string> ExecuteBillQueryByBillNosAsync(
        string formId,
        string fieldKeys,
        Func<IReadOnlyList<string>, string> buildFilterFromBillNos,
        IReadOnlyList<string> billNos,
        string? orderString = null,
        int billNoChunkSize = 30,
        int limit = 2000,
        CancellationToken cancellationToken = default);

    Task<string> ViewAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> ViewByNumberAsync(string formId, string number, CancellationToken cancellationToken = default);

    Task<string> ViewByIdAsync(string formId, string id, CancellationToken cancellationToken = default);

    Task<string> SaveAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> SaveWithOptionsAsync(string formId, object model, KingDeeSaveOptions options, CancellationToken cancellationToken = default);

    Task<string> SaveDynamicFormAsync(string formId, string saveDataJson, CancellationToken cancellationToken = default);

    Task<string> BatchSaveAsync(string formId, IEnumerable<object> models, CancellationToken cancellationToken = default);

    Task<string> SubmitAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> SubmitByNumbersAsync(string formId, params string[] numbers);

    Task<string> AuditAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> AuditByNumbersAsync(string formId, params string[] numbers);

    Task<string> UnAuditByNumbersAsync(string formId, params string[] numbers);

    Task<string> DeleteByNumbersAsync(string formId, params string[] numbers);

    Task<string> PushAsync(
        string sourceFormId,
        string? targetFormId,
        string ruleId,
        string[] sourceNumbers,
        string? targetOrgId = null,
        bool isEnableDefaultRule = false,
        string? targetBillTypeId = null,
        string[]? sourceIds = null);

    Task<string> PushSimpleAsync(string sourceFormId, string targetFormId, params string[] sourceNumbers);

    Task<string> ExecuteRawJsonAsync(string servicePath, string jsonBody, CancellationToken cancellationToken = default);

    Task<string> ExecuteFormAsync(string servicePath, string formId, object requestData, CancellationToken cancellationToken = default);

    Task<string> ExecuteKdsvcRequestAsync(string servicePath, object requestData, CancellationToken cancellationToken = default);

    Task<string> InvokeAsync(string servicePath, object[]? parameters, CancellationToken cancellationToken = default);
}
