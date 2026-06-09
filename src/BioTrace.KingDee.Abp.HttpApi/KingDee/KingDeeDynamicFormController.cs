using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace BioTrace.KingDee.Abp.KingDee;

[RemoteService(Name = AbpRemoteServiceConsts.RemoteServiceName)]
[Area(AbpRemoteServiceConsts.ModuleName)]
[Route("api/abp/kingdee/dynamic-form")]
public class KingDeeDynamicFormController : AbpController, IKingDeeDynamicFormAppService
{
    private readonly IKingDeeDynamicFormAppService _appService;

    public KingDeeDynamicFormController(IKingDeeDynamicFormAppService appService)
    {
        _appService = appService;
    }

    [HttpPost("execute-bill-query")]
    public Task<string> ExecuteBillQueryAsync(KingDeeBillQueryInput input)
        => _appService.ExecuteBillQueryAsync(input);

    [HttpPost("view")]
    public Task<string> ViewAsync(KingDeeFormOperationInput input)
        => _appService.ViewAsync(input);

    [HttpPost("save")]
    public Task<string> SaveAsync(KingDeeFormOperationInput input)
        => _appService.SaveAsync(input);

    [HttpPost("submit")]
    public Task<string> SubmitAsync(KingDeeFormOperationInput input)
        => _appService.SubmitAsync(input);

    [HttpPost("audit")]
    public Task<string> AuditAsync(KingDeeFormOperationInput input)
        => _appService.AuditAsync(input);

    [HttpPost("un-audit")]
    public Task<string> UnAuditAsync(KingDeeFormOperationInput input)
        => _appService.UnAuditAsync(input);

    [HttpPost("delete")]
    public Task<string> DeleteAsync(KingDeeFormOperationInput input)
        => _appService.DeleteAsync(input);

    [HttpPost("batch-save")]
    public Task<string> BatchSaveAsync(KingDeeFormOperationInput input)
        => _appService.BatchSaveAsync(input);

    [HttpPost("push")]
    public Task<string> PushAsync(KingDeeFormOperationInput input)
        => _appService.PushAsync(input);

    [HttpPost("invoke")]
    public Task<string> InvokeAsync(KingDeeInvokeInput input)
        => _appService.InvokeAsync(input);
}
