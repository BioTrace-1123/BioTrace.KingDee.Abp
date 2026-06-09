using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.SalesOutStock.Default)]
public class KingDeeSalesOutStockAppService : KingDeeSalFormAppServiceBase, IKingDeeSalesOutStockAppService
{
    protected override string FormId => KingDeeSalFormIds.SalOutStock;
    protected override string SavePermission => AbpKingDeePermissions.Forms.SalesOutStock.Save;
    protected override string ViewPermission => AbpKingDeePermissions.Forms.SalesOutStock.View;
    protected override string SubmitPermission => AbpKingDeePermissions.Forms.SalesOutStock.Submit;
    protected override string AuditPermission => AbpKingDeePermissions.Forms.SalesOutStock.Audit;
    protected override string UnAuditPermission => AbpKingDeePermissions.Forms.SalesOutStock.UnAudit;
    protected override string DeletePermission => AbpKingDeePermissions.Forms.SalesOutStock.Delete;
    protected override string PushPermission => AbpKingDeePermissions.Forms.SalesOutStock.Push;

    public KingDeeSalesOutStockAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }
}
