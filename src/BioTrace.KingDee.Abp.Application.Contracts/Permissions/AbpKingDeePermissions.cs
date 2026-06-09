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
        public const string UnAudit = Default + ".UnAudit";
        public const string Delete = Default + ".Delete";
        public const string BatchSave = Default + ".BatchSave";
        public const string Push = Default + ".Push";
        public const string Invoke = Default + ".Invoke";
    }

    public static class Forms
    {
        public const string Default = GroupName + ".Forms";

        public static class SalesOrder
        {
            public const string Default = Forms.Default + ".SalesOrder";
            public const string Save = Default + ".Save";
            public const string View = Default + ".View";
            public const string Submit = Default + ".Submit";
            public const string Audit = Default + ".Audit";
            public const string UnAudit = Default + ".UnAudit";
            public const string Delete = Default + ".Delete";
            public const string Push = Default + ".Push";
        }

        public static class DeliveryNotice
        {
            public const string Default = Forms.Default + ".DeliveryNotice";
            public const string Save = Default + ".Save";
            public const string View = Default + ".View";
            public const string Submit = Default + ".Submit";
            public const string Audit = Default + ".Audit";
            public const string UnAudit = Default + ".UnAudit";
            public const string Delete = Default + ".Delete";
            public const string Push = Default + ".Push";
        }

        public static class SalesOutStock
        {
            public const string Default = Forms.Default + ".SalesOutStock";
            public const string Save = Default + ".Save";
            public const string View = Default + ".View";
            public const string Submit = Default + ".Submit";
            public const string Audit = Default + ".Audit";
            public const string UnAudit = Default + ".UnAudit";
            public const string Delete = Default + ".Delete";
            public const string Push = Default + ".Push";
        }

        public static class ReturnNotice
        {
            public const string Default = Forms.Default + ".ReturnNotice";
            public const string Save = Default + ".Save";
            public const string View = Default + ".View";
            public const string Submit = Default + ".Submit";
            public const string Audit = Default + ".Audit";
            public const string UnAudit = Default + ".UnAudit";
            public const string Delete = Default + ".Delete";
            public const string Push = Default + ".Push";
        }

        public static class SalesReturnStock
        {
            public const string Default = Forms.Default + ".SalesReturnStock";
            public const string Save = Default + ".Save";
            public const string View = Default + ".View";
            public const string Submit = Default + ".Submit";
            public const string Audit = Default + ".Audit";
            public const string UnAudit = Default + ".UnAudit";
            public const string Delete = Default + ".Delete";
            public const string Push = Default + ".Push";
        }

        public static class PurchaseOrder
        {
            public const string Default = Forms.Default + ".PurchaseOrder";
            public const string Save = Default + ".Save";
        }
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(AbpKingDeePermissions));
    }
}
