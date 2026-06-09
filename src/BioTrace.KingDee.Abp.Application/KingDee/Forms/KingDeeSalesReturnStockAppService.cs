using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.SalesReturnStock.Default)]
public class KingDeeSalesReturnStockAppService : KingDeeSalFormAppServiceBase, IKingDeeSalesReturnStockAppService
{
    protected override string FormId => KingDeeSalFormIds.SalReturnStock;
    protected override string SavePermission => AbpKingDeePermissions.Forms.SalesReturnStock.Save;
    protected override string ViewPermission => AbpKingDeePermissions.Forms.SalesReturnStock.View;
    protected override string SubmitPermission => AbpKingDeePermissions.Forms.SalesReturnStock.Submit;
    protected override string AuditPermission => AbpKingDeePermissions.Forms.SalesReturnStock.Audit;
    protected override string UnAuditPermission => AbpKingDeePermissions.Forms.SalesReturnStock.UnAudit;
    protected override string DeletePermission => AbpKingDeePermissions.Forms.SalesReturnStock.Delete;
    protected override string PushPermission => AbpKingDeePermissions.Forms.SalesReturnStock.Push;

    public KingDeeSalesReturnStockAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }
}
