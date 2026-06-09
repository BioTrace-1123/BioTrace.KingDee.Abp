using System.Text.Json.Serialization;
using BioTrace.KingDee.Abp.KingDee.Models.Sal;

namespace BioTrace.KingDee.Abp.KingDee.Models.Pur;

/// <summary>
/// 采购订单分录基础资料映射：金蝶官方示例中 <c>FMaterialId</c> 等内层键名为全大写 <c>FNUMBER</c>，
/// 与 <see cref="KingDeeBaseDataNumber"/>（<c>FNumber</c>）区分；与 <see cref="KingDeeStockLocId"/>（内层 <c>FNUMBER</c>）序列化形状相同。
/// </summary>
public sealed class K3PurEntryBaseNumber
{
    [JsonPropertyName("FNUMBER")]
    public string? FNumber { get; set; }
}

/// <summary>单据类型（<c>FBillTypeID.FNUMBER</c>，与官方示例一致）。</summary>
public sealed class K3PurBillTypeId
{
    [JsonPropertyName("FNUMBER")]
    public string? FNumber { get; set; }
}

/// <summary>采购订单财务信息（<c>FPOOrderFinance</c>）；结算币别等放在此节点与官方示例一致。</summary>
public sealed class PurPurchaseOrderFinanceModel
{
    [JsonPropertyName("FEntryId")]
    [JsonPropertyOrder(0)]
    public long FEntryId { get; set; }

    [JsonPropertyName("FSettleCurrId")]
    [JsonPropertyOrder(1)]
    public KingDeeBaseDataNumber? FSettleCurrId { get; set; }
}

/// <summary>采购订单 Save 模型（PUR_PurchaseOrder），与金蝶 WebAPI 单条 Save 示例对齐；未赋值属性不序列化。</summary>
public sealed class PurPurchaseOrderSaveModel
{
    [JsonPropertyName("FID")]
    [JsonPropertyOrder(0)]
    public long FId { get; set; }

    [JsonPropertyName("FBillTypeID")]
    [JsonPropertyOrder(1)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public K3PurBillTypeId? FBillTypeId { get; set; }

    [JsonPropertyName("FBillNo")]
    [JsonPropertyOrder(2)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FBillNo { get; set; }

    [JsonPropertyName("FDate")]
    [JsonPropertyOrder(3)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FDate { get; set; }

    /// <summary>须在 <see cref="FSupplierId"/> 之前（与现有业务/元数据约定一致）。</summary>
    [JsonPropertyName("FPurchaseOrgId")]
    [JsonPropertyOrder(4)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KingDeeBaseDataNumber? FPurchaseOrgId { get; set; }

    [JsonPropertyName("FSupplierId")]
    [JsonPropertyOrder(5)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KingDeeBaseDataNumber? FSupplierId { get; set; }

    [JsonPropertyName("FPOOrderFinance")]
    [JsonPropertyOrder(6)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PurPurchaseOrderFinanceModel? FPOOrderFinance { get; set; }

    [JsonPropertyName("F_IsFanZhongTaiBill")]
    [JsonPropertyOrder(7)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FIsFanZhongTaiBill { get; set; }

    /// <summary>泛中台交易号（一对多，<c>;</c> 分隔，末尾带 <c>;</c>）。</summary>
    [JsonPropertyName("FanZhongTaiTransaction")]
    [JsonPropertyOrder(8)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FanZhongTaiTransaction { get; set; }

    [JsonPropertyName("FPOOrderEntry")]
    [JsonPropertyOrder(9)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<PurPurchaseOrderEntryModel>? FPOOrderEntry { get; set; }
}

/// <summary>采购订单明细分录（聚合场景最小字段集 + 新增行 <c>FEntryID=0</c>）。</summary>
public sealed class PurPurchaseOrderEntryModel
{
    [JsonPropertyName("FEntryID")]
    [JsonPropertyOrder(0)]
    public int FEntryId { get; set; }

    /// <summary>二开 .PO 号（与金蝶元数据 <c>F_kdyc_POH</c> 一致）。</summary>
    [JsonPropertyName("F_kdyc_POH")]
    [JsonPropertyOrder(1)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FKdycPoh { get; set; }

    /// <remarks>分录物料：官方模板内层为 <c>FNUMBER</c>。</remarks>
    [JsonPropertyName("FMaterialId")]
    [JsonPropertyOrder(2)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public K3PurEntryBaseNumber? FMaterialId { get; set; }

    [JsonPropertyName("FQty")]
    [JsonPropertyOrder(3)]
    public decimal FQty { get; set; }

    /// <summary>含税单价（来自 E02 <c>OriTaxUnitPrice</c>）。</summary>
    [JsonPropertyName("FTaxPrice")]
    [JsonPropertyOrder(4)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? FTaxPrice { get; set; }

    /// <summary>二开收料仓库（元数据 <c>F_KDYC_CK</c>）；内层 <c>FNUMBER</c> 与 <see cref="KingDeeStockLocId"/> 一致。</summary>
    [JsonPropertyName("F_KDYC_CK")]
    [JsonPropertyOrder(5)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KingDeeStockLocId? FKdycCk { get; set; }
}
