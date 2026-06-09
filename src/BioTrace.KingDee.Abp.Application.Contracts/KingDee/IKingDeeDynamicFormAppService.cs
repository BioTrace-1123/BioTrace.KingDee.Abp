using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee;

public interface IKingDeeDynamicFormAppService : IApplicationService
{
    Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input);

    Task<string> ViewAsync(KingDeeFormOperationInput input);

    Task<string> SaveAsync(KingDeeFormOperationInput input);

    Task<string> SubmitAsync(KingDeeFormOperationInput input);

    Task<string> AuditAsync(KingDeeFormOperationInput input);

    Task<string> UnAuditAsync(KingDeeFormOperationInput input);

    Task<string> DeleteAsync(KingDeeFormOperationInput input);

    Task<string> BatchSaveAsync(KingDeeFormOperationInput input);

    Task<string> PushAsync(KingDeeFormOperationInput input);

    Task<string> InvokeAsync(KingDeeInvokeInput input);
}
