namespace BioTrace.KingDee.Abp.KingDee;

/// <summary>金蝶采购/收料/入库链 FormId 与默认转换规则。</summary>
public static class KingDeePurFormIds
{
    public const string PurchaseOrder = "PUR_PurchaseOrder";
    public const string ReceiveBill = "PUR_ReceiveBill";
    public const string InStock = "STK_InStock";

    public const string PurchaseOrderToReceiveBill = "PUR_PurchaseOrder-PUR_ReceiveBill";
    public const string ReceiveBillToInStock = "PUR_ReceiveBill-STK_InStock";
}
