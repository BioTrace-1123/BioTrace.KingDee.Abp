using BioTrace.KingDee.Abp.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace BioTrace.KingDee.Abp.Settings;

public class KingDeeSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(KingDeeSettingNames.ServerUrl, displayName: L("Setting:KingDee.ServerUrl")),
            new SettingDefinition(KingDeeSettingNames.AcctId, displayName: L("Setting:KingDee.AcctId")),
            new SettingDefinition(KingDeeSettingNames.AuthMode, displayName: L("Setting:KingDee.AuthMode")),
            new SettingDefinition(KingDeeSettingNames.AppId, displayName: L("Setting:KingDee.AppId")),
            new SettingDefinition(KingDeeSettingNames.AppSecret, isEncrypted: true, displayName: L("Setting:KingDee.AppSecret")),
            new SettingDefinition(KingDeeSettingNames.UserName, displayName: L("Setting:KingDee.UserName")),
            new SettingDefinition(KingDeeSettingNames.Password, isEncrypted: true, displayName: L("Setting:KingDee.Password")),
            new SettingDefinition(KingDeeSettingNames.Lcid, "2052", displayName: L("Setting:KingDee.Lcid")));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpResource>(name);
    }
}
