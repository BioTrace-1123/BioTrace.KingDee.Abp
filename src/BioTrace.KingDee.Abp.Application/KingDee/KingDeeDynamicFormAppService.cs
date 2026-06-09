using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee;

[Authorize(AbpKingDeePermissions.Api.Default)]
public class KingDeeDynamicFormAppService : AbpAppService, IKingDeeDynamicFormAppService
{
    private readonly IKingDeeApiClient _kingDeeApiClient;

    public KingDeeDynamicFormAppService(IKingDeeApiClient kingDeeApiClient)
    {
        _kingDeeApiClient = kingDeeApiClient;
    }

    [Authorize(AbpKingDeePermissions.Api.Query)]
    public Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input)
        => _kingDeeApiClient.ExecuteBillQueryAsync(input);

    [Authorize(AbpKingDeePermissions.Api.View)]
    public Task<string> ViewAsync(KingDeeFormOperationInput input)
        => _kingDeeApiClient.ViewAsync(input.FormId, input.Data);

    [Authorize(AbpKingDeePermissions.Api.Save)]
    public Task<string> SaveAsync(KingDeeFormOperationInput input)
        => _kingDeeApiClient.SaveAsync(input.FormId, input.Data);

    [Authorize(AbpKingDeePermissions.Api.Submit)]
    public Task<string> SubmitAsync(KingDeeFormOperationInput input)
        => _kingDeeApiClient.SubmitAsync(input.FormId, input.Data);

    [Authorize(AbpKingDeePermissions.Api.Audit)]
    public Task<string> AuditAsync(KingDeeFormOperationInput input)
        => _kingDeeApiClient.AuditAsync(input.FormId, input.Data);

    [Authorize(AbpKingDeePermissions.Api.Invoke)]
    public Task<string> InvokeAsync(KingDeeInvokeInput input)
        => _kingDeeApiClient.InvokeAsync(input.ServicePath, input.Parameters);
}
