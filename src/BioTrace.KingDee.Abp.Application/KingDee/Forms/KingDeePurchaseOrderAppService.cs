using BioTrace.KingDee.Abp.KingDee.Models;
using BioTrace.KingDee.Abp.KingDee.Models.Pur;
using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.PurchaseOrder.Default)]
public class KingDeePurchaseOrderAppService : KingDeeFormAppServiceBase, IKingDeePurchaseOrderAppService
{
    public KingDeePurchaseOrderAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }

    [Authorize(AbpKingDeePermissions.Forms.PurchaseOrder.Save)]
    public virtual async Task<string> SaveAsync(PurPurchaseOrderSaveModel model, bool isVerifyBaseData = true)
    {
        var options = KingDeeSaveOptions.CreateDefault();
        options.IsVerifyBaseDataField = isVerifyBaseData;
        var client = await GetClientAsync();
        return await client.SaveWithOptionsAsync(KingDeePurFormIds.PurchaseOrder, model, options);
    }
}
