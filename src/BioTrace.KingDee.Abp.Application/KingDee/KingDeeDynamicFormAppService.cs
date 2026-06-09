using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee;

[Authorize(AbpKingDeePermissions.Api.Default)]
public class KingDeeDynamicFormAppService : AbpAppService, IKingDeeDynamicFormAppService
{
    private readonly IKingDeeApiClientFactory _clientFactory;

    public KingDeeDynamicFormAppService(IKingDeeApiClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    [Authorize(AbpKingDeePermissions.Api.Query)]
    public virtual async Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ExecuteBillQueryAsync(input);
    }

    [Authorize(AbpKingDeePermissions.Api.View)]
    public virtual async Task<string> ViewAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ViewAsync(input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Save)]
    public virtual async Task<string> SaveAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.SaveAsync(input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.BatchSave)]
    public virtual async Task<string> BatchSaveAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ExecuteFormAsync(KingDeeApiPaths.BatchSave, input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Submit)]
    public virtual async Task<string> SubmitAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.SubmitAsync(input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Audit)]
    public virtual async Task<string> AuditAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.AuditAsync(input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.UnAudit)]
    public virtual async Task<string> UnAuditAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ExecuteFormAsync(KingDeeApiPaths.UnAudit, input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Delete)]
    public virtual async Task<string> DeleteAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ExecuteFormAsync(KingDeeApiPaths.Delete, input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Push)]
    public virtual async Task<string> PushAsync(KingDeeFormOperationInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.ExecuteFormAsync(KingDeeApiPaths.Push, input.FormId, input.Data);
    }

    [Authorize(AbpKingDeePermissions.Api.Invoke)]
    public virtual async Task<string> InvokeAsync(KingDeeInvokeInput input)
    {
        var client = await _clientFactory.GetClientAsync();
        return await client.InvokeAsync(input.ServicePath, input.Parameters);
    }
}
