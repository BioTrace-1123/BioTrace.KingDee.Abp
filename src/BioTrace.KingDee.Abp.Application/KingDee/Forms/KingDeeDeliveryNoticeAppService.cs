using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.DeliveryNotice.Default)]
public class KingDeeDeliveryNoticeAppService : KingDeeSalFormAppServiceBase, IKingDeeDeliveryNoticeAppService
{
    protected override string FormId => KingDeeSalFormIds.DeliveryNotice;
    protected override string SavePermission => AbpKingDeePermissions.Forms.DeliveryNotice.Save;
    protected override string ViewPermission => AbpKingDeePermissions.Forms.DeliveryNotice.View;
    protected override string SubmitPermission => AbpKingDeePermissions.Forms.DeliveryNotice.Submit;
    protected override string AuditPermission => AbpKingDeePermissions.Forms.DeliveryNotice.Audit;
    protected override string UnAuditPermission => AbpKingDeePermissions.Forms.DeliveryNotice.UnAudit;
    protected override string DeletePermission => AbpKingDeePermissions.Forms.DeliveryNotice.Delete;
    protected override string PushPermission => AbpKingDeePermissions.Forms.DeliveryNotice.Push;

    public KingDeeDeliveryNoticeAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }
}
