using BioTrace.KingDee.Abp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace BioTrace.KingDee.Abp.Permissions;

public class AbpKingDeePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(AbpKingDeePermissions.GroupName, L("Permission:Abp.KingDee"));

        group.AddPermission(AbpKingDeePermissions.Admin, L("Permission:Abp.KingDee.Admin"));

        var api = group.AddPermission(
            AbpKingDeePermissions.Api.Default,
            L("Permission:Abp.KingDee.Api"),
            multiTenancySide: MultiTenancySides.Both);
        api.AddChild(AbpKingDeePermissions.Api.Query, L("Permission:Abp.KingDee.Api.Query"));
        api.AddChild(AbpKingDeePermissions.Api.View, L("Permission:Abp.KingDee.Api.View"));
        api.AddChild(AbpKingDeePermissions.Api.Save, L("Permission:Abp.KingDee.Api.Save"));
        api.AddChild(AbpKingDeePermissions.Api.BatchSave, L("Permission:Abp.KingDee.Api.BatchSave"));
        api.AddChild(AbpKingDeePermissions.Api.Submit, L("Permission:Abp.KingDee.Api.Submit"));
        api.AddChild(AbpKingDeePermissions.Api.Audit, L("Permission:Abp.KingDee.Api.Audit"));
        api.AddChild(AbpKingDeePermissions.Api.UnAudit, L("Permission:Abp.KingDee.Api.UnAudit"));
        api.AddChild(AbpKingDeePermissions.Api.Delete, L("Permission:Abp.KingDee.Api.Delete"));
        api.AddChild(AbpKingDeePermissions.Api.Push, L("Permission:Abp.KingDee.Api.Push"));
        api.AddChild(AbpKingDeePermissions.Api.Invoke, L("Permission:Abp.KingDee.Api.Invoke"));

        AddFormPermissions(group, AbpKingDeePermissions.Forms.SalesOrder.Default, "SalesOrder");
        AddFormPermissions(group, AbpKingDeePermissions.Forms.DeliveryNotice.Default, "DeliveryNotice");
        AddFormPermissions(group, AbpKingDeePermissions.Forms.SalesOutStock.Default, "SalesOutStock");
        AddFormPermissions(group, AbpKingDeePermissions.Forms.ReturnNotice.Default, "ReturnNotice");
        AddFormPermissions(group, AbpKingDeePermissions.Forms.SalesReturnStock.Default, "SalesReturnStock");

        var purchase = group.AddPermission(
            AbpKingDeePermissions.Forms.PurchaseOrder.Default,
            L("Permission:Abp.KingDee.Forms.PurchaseOrder"),
            multiTenancySide: MultiTenancySides.Both);
        purchase.AddChild(AbpKingDeePermissions.Forms.PurchaseOrder.Save, L("Permission:Abp.KingDee.Forms.PurchaseOrder.Save"));
    }

    private void AddFormPermissions(PermissionGroupDefinition group, string defaultPermission, string formKey)
    {
        var form = group.AddPermission(
            defaultPermission,
            L($"Permission:Abp.KingDee.Forms.{formKey}"),
            multiTenancySide: MultiTenancySides.Both);
        form.AddChild(defaultPermission + ".Save", L($"Permission:Abp.KingDee.Forms.{formKey}.Save"));
        form.AddChild(defaultPermission + ".View", L($"Permission:Abp.KingDee.Forms.{formKey}.View"));
        form.AddChild(defaultPermission + ".Submit", L($"Permission:Abp.KingDee.Forms.{formKey}.Submit"));
        form.AddChild(defaultPermission + ".Audit", L($"Permission:Abp.KingDee.Forms.{formKey}.Audit"));
        form.AddChild(defaultPermission + ".UnAudit", L($"Permission:Abp.KingDee.Forms.{formKey}.UnAudit"));
        form.AddChild(defaultPermission + ".Delete", L($"Permission:Abp.KingDee.Forms.{formKey}.Delete"));
        form.AddChild(defaultPermission + ".Push", L($"Permission:Abp.KingDee.Forms.{formKey}.Push"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpResource>(name);
    }
}
