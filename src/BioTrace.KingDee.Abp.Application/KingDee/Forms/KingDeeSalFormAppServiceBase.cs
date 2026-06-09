using BioTrace.KingDee.Abp.KingDee.Models;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

public abstract class KingDeeSalFormAppServiceBase : KingDeeFormAppServiceBase
{
    protected abstract string FormId { get; }
    protected abstract string SavePermission { get; }
    protected abstract string ViewPermission { get; }
    protected abstract string SubmitPermission { get; }
    protected abstract string AuditPermission { get; }
    protected abstract string UnAuditPermission { get; }
    protected abstract string DeletePermission { get; }
    protected abstract string PushPermission { get; }

    protected KingDeeSalFormAppServiceBase(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }

    [Authorize]
    public virtual async Task<string> SaveAsync(object model, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false)
    {
        await CheckPolicyAsync(SavePermission);
        var options = KingDeeSaveOptions.CreateDefault();
        options.IsVerifyBaseDataField = isVerifyBaseData;
        options.IsAutoSubmitAndAudit = isAutoSubmitAndAudit;
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(FormId, model, options);
    }

    [Authorize]
    public virtual async Task<string> SaveWithOptionsAsync(object model, KingDeeSaveOptions options)
    {
        await CheckPolicyAsync(SavePermission);
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(FormId, model, options);
    }

    [Authorize]
    public virtual async Task<string> GetAsync(string billNumber)
    {
        await CheckPolicyAsync(ViewPermission);
        var client = await GetClientAsync();
        return await client.ViewByNumberAsync(FormId, billNumber);
    }

    [Authorize]
    public virtual async Task<string> SubmitAsync(params string[] billNumbers)
    {
        await CheckPolicyAsync(SubmitPermission);
        var client = await GetClientAsync();
        return await client.SubmitByNumbersAsync(FormId, billNumbers);
    }

    [Authorize]
    public virtual async Task<string> AuditAsync(params string[] billNumbers)
    {
        await CheckPolicyAsync(AuditPermission);
        var client = await GetClientAsync();
        return await client.AuditByNumbersAsync(FormId, billNumbers);
    }

    [Authorize]
    public virtual async Task<string> UnAuditAsync(params string[] billNumbers)
    {
        await CheckPolicyAsync(UnAuditPermission);
        var client = await GetClientAsync();
        return await client.UnAuditByNumbersAsync(FormId, billNumbers);
    }

    [Authorize]
    public virtual async Task<string> DeleteAsync(params string[] billNumbers)
    {
        await CheckPolicyAsync(DeletePermission);
        var client = await GetClientAsync();
        return await client.DeleteByNumbersAsync(FormId, billNumbers);
    }

    [Authorize]
    public virtual async Task<string> PushAsync(string targetFormId, string ruleId, params string[] sourceBillNumbers)
    {
        await CheckPolicyAsync(PushPermission);
        var client = await GetClientAsync();
        return await client.PushAsync(FormId, targetFormId, ruleId, sourceBillNumbers, isEnableDefaultRule: true);
    }
}
