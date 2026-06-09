namespace BioTrace.KingDee.Abp.KingDee;

/// <summary>
/// 单据转换规则编码与关联源表名（与 BOS 常量对齐，供 Save 关联分录使用）。
/// </summary>
public static class KingDeeConvertRules
{
    public const string SaleOrderToDeliveryNotice = "SaleOrder-DeliveryNotice";
    public const string DeliveryNoticeToOutStock = "DeliveryNotice-OutStock";
    public const string SaleOrderToReturnSaleOrder = "SaleOrder-ReturnSaleOrder";
    public const string SalOrderToSalReturnNotice = "SalOrder-SalReturnNotice";
    public const string SalReturnNoticeToSalReturnStock = "SalReturnNotice-SalReturnStock";

    public const string TableSalOrderEntry = "T_SAL_ORDERENTRY";
    public const string TableSalDeliveryNoticeEntry = "T_SAL_DELIVERYNOTICEENTRY";
    public const string TableSalReturnNoticeEntry = "T_SAL_RETURNNOTICEENTRY";
}
