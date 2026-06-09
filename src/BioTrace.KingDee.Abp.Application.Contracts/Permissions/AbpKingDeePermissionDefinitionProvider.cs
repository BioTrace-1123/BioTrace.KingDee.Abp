using BioTrace.KingDee.Abp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace BioTrace.KingDee.Abp.Permissions;

public class AbpKingDeePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(AbpKingDeePermissions.GroupName, L("Permission:Abp.KingDee"));

        group.AddPermission(AbpKingDeePermissions.Admin, L("Permission:Abp.KingDee.Admin"));

        var api = group.AddPermission(AbpKingDeePermissions.Api.Default, L("Permission:Abp.KingDee.Api"));
        api.AddChild(AbpKingDeePermissions.Api.Query, L("Permission:Abp.KingDee.Api.Query"));
        api.AddChild(AbpKingDeePermissions.Api.View, L("Permission:Abp.KingDee.Api.View"));
        api.AddChild(AbpKingDeePermissions.Api.Save, L("Permission:Abp.KingDee.Api.Save"));
        api.AddChild(AbpKingDeePermissions.Api.Submit, L("Permission:Abp.KingDee.Api.Submit"));
        api.AddChild(AbpKingDeePermissions.Api.Audit, L("Permission:Abp.KingDee.Api.Audit"));
        api.AddChild(AbpKingDeePermissions.Api.Invoke, L("Permission:Abp.KingDee.Api.Invoke"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpResource>(name);
    }
}
