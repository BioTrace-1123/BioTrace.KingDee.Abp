using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Forms.ReturnNotice.Default)]
public class KingDeeReturnNoticeAppService : KingDeeSalFormAppServiceBase, IKingDeeReturnNoticeAppService
{
    protected override string FormId => KingDeeSalFormIds.ReturnNotice;
    protected override string SavePermission => AbpKingDeePermissions.Forms.ReturnNotice.Save;
    protected override string ViewPermission => AbpKingDeePermissions.Forms.ReturnNotice.View;
    protected override string SubmitPermission => AbpKingDeePermissions.Forms.ReturnNotice.Submit;
    protected override string AuditPermission => AbpKingDeePermissions.Forms.ReturnNotice.Audit;
    protected override string UnAuditPermission => AbpKingDeePermissions.Forms.ReturnNotice.UnAudit;
    protected override string DeletePermission => AbpKingDeePermissions.Forms.ReturnNotice.Delete;
    protected override string PushPermission => AbpKingDeePermissions.Forms.ReturnNotice.Push;

    public KingDeeReturnNoticeAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }
}
