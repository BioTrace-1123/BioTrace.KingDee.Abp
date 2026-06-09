namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeApiClient
{
    Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input, CancellationToken cancellationToken = default);

    Task<string> ViewAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> SaveAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> SubmitAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> AuditAsync(string formId, string data, CancellationToken cancellationToken = default);

    Task<string> InvokeAsync(string servicePath, object[]? parameters, CancellationToken cancellationToken = default);
}
