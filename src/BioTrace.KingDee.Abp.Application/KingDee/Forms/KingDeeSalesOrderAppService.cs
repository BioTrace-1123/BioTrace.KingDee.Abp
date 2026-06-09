using BioTrace.KingDee.Abp.KingDee.Models;
using BioTrace.KingDee.Abp.KingDee.Models.Sal;
using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.SalesOrder.Default)]
public class KingDeeSalesOrderAppService : KingDeeFormAppServiceBase, IKingDeeSalesOrderAppService
{
    private const string FormId = KingDeeSalFormIds.SaleOrder;

    private static readonly string[] DefaultNeedReturnFields =
    {
        "FBillNo",
        "FID",
        "FSaleOrderEntry.FENTRYID"
    };

    public KingDeeSalesOrderAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Save)]
    public virtual async Task<string> CreateAsync(SalSaleOrderSaveModel model, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false)
    {
        var options = KingDeeSaveOptions.CreateDefault();
        options.IsVerifyBaseDataField = isVerifyBaseData;
        options.IsAutoSubmitAndAudit = isAutoSubmitAndAudit;
        options.NeedReturnFields = DefaultNeedReturnFields;
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(FormId, model, options);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Save)]
    public virtual async Task<string> BatchCreateAsync(IEnumerable<SalSaleOrderSaveModel> models, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false)
    {
        var options = KingDeeSaveOptions.CreateDefault();
        options.IsVerifyBaseDataField = isVerifyBaseData;
        options.IsAutoSubmitAndAudit = isAutoSubmitAndAudit;
        options.NeedReturnFields = DefaultNeedReturnFields;
        var client = await GetClientAsync();
        var requestData = new { formid = FormId, data = options.ToApiData(models.ToList()) };
        return await client.ExecuteKdsvcRequestAsync(KingDeeApiPaths.BatchSave, requestData);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Save)]
    public virtual async Task<string> UpdateAsync(SalSaleOrderSaveModel model, string[] needUpdateFields, bool isVerifyBaseData = true)
    {
        var options = KingDeeSaveOptions.CreateForUpdate(needUpdateFields);
        options.IsVerifyBaseDataField = isVerifyBaseData;
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(FormId, model, options);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.View)]
    public virtual async Task<string> GetAsync(string orderNumber)
    {
        var client = await GetClientAsync();
        return await client.ViewByNumberAsync(FormId, orderNumber);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Submit)]
    public virtual async Task<string> SubmitAsync(params string[] orderNumbers)
    {
        var client = await GetClientAsync();
        return await client.SubmitByNumbersAsync(FormId, orderNumbers);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Audit)]
    public virtual async Task<string> AuditAsync(params string[] orderNumbers)
    {
        var client = await GetClientAsync();
        return await client.AuditByNumbersAsync(FormId, orderNumbers);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.UnAudit)]
    public virtual async Task<string> UnAuditAsync(params string[] orderNumbers)
    {
        var client = await GetClientAsync();
        return await client.UnAuditByNumbersAsync(FormId, orderNumbers);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Delete)]
    public virtual async Task<string> DeleteAsync(params string[] orderNumbers)
    {
        var client = await GetClientAsync();
        return await client.DeleteByNumbersAsync(FormId, orderNumbers);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Push)]
    public virtual async Task<string> PushToOutboundAsync(params string[] orderNumbers)
    {
        var client = await GetClientAsync();
        return await client.PushSimpleAsync(FormId, KingDeeSalFormIds.SalOutStock, orderNumbers);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Push)]
    public virtual async Task<string> PushToReturnNoticeAsync(string[] returnSaleOrderBillNumbers, string? targetBillTypeId = null, string? ruleId = null)
    {
        var rid = string.IsNullOrWhiteSpace(ruleId) ? KingDeeConvertRules.SalOrderToSalReturnNotice : ruleId.Trim();
        var client = await GetClientAsync();
        return await client.PushAsync(
            FormId,
            KingDeeSalFormIds.ReturnNotice,
            rid,
            returnSaleOrderBillNumbers,
            targetOrgId: null,
            isEnableDefaultRule: true,
            targetBillTypeId: string.IsNullOrWhiteSpace(targetBillTypeId) ? null : targetBillTypeId.Trim(),
            sourceIds: null);
    }

    [Authorize(AbpKingDeePermissions.Forms.SalesOrder.Save)]
    public virtual async Task<string> CreateWithOptionsAsync(SalSaleOrderSaveModel model, KingDeeSaveOptions options)
    {
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(FormId, model, options);
    }
}
