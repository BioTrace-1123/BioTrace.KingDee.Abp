using Volo.Abp.Reflection;

namespace BioTrace.KingDee.Abp.Permissions;

public static class AbpKingDeePermissions
{
    public const string GroupName = "Abp.KingDee";

    public const string Admin = GroupName + ".Admin";

    public static class Api
    {
        public const string Default = GroupName + ".Api";
        public const string Query = Default + ".Query";
        public const string View = Default + ".View";
        public const string Save = Default + ".Save";
        public const string Submit = Default + ".Submit";
        public const string Audit = Default + ".Audit";
        public const string Invoke = Default + ".Invoke";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(AbpKingDeePermissions));
    }
}
