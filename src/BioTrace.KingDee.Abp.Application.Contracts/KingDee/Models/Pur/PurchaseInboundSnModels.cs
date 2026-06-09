using System.Text.Json.Serialization;
using BioTrace.KingDee.Abp.KingDee.Models.Sal;

namespace BioTrace.KingDee.Abp.KingDee.Models.Pur;

/// <summary>收料通知单 Save 片段（SN 回写、仓库补全等部分更新）。</summary>
public sealed class PurReceiveBillSaveSnModel
{
    [JsonPropertyName("FID")]
    [JsonPropertyOrder(0)]
    public long FId { get; set; }

    [JsonPropertyName("FBillNo")]
    [JsonPropertyOrder(1)]
    public string? FBillNo { get; set; }

    [JsonPropertyName("FDate")]
    [JsonPropertyOrder(2)]
    public string? FDate { get; set; }

    [JsonPropertyName("FDetailEntity")]
    [JsonPropertyOrder(3)]
    public List<PurReceiveBillEntrySnModel>? FDetailEntity { get; set; }
}

public sealed class PurReceiveBillEntrySnModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    /// <summary>仓库（与 BOS 字段名 <c>FStockID</c> 一致）。</summary>
    [JsonPropertyName("FStockID")]
    public KingDeeBaseDataNumber? FStockID { get; set; }

    [JsonPropertyName("FSerialSubEntity")]
    public List<SalOutStockSerialRowModel>? FSerialSubEntity { get; set; }
}

/// <summary>采购入库单 Save 片段（SN 回写等局部更新）。无 <c>FID</c> 时金蝶会按新建单处理并校验头表必填项。</summary>
public sealed class StkInStockSaveSnModel
{
    /// <summary>单据头内码（View 返回 <c>Id</c> / <c>FID</c>）。</summary>
    [JsonPropertyName("FID")]
    [JsonPropertyOrder(0)]
    public long FId { get; set; }

    [JsonPropertyName("FBillNo")]
    [JsonPropertyOrder(1)]
    public string? FBillNo { get; set; }

    /// <summary>表头业务日期（局部 Save 时与 <c>NeedUpDateFields</c> 含 <c>FDate</c> 联用）。</summary>
    [JsonPropertyName("FDate")]
    [JsonPropertyOrder(2)]
    public string? FDate { get; set; }

    [JsonPropertyName("FInStockEntry")]
    [JsonPropertyOrder(3)]
    public List<StkInStockEntrySnModel>? FInStockEntry { get; set; }
}

public sealed class StkInStockEntrySnModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FSerialSubEntity")]
    public List<SalOutStockSerialRowModel>? FSerialSubEntity { get; set; }
}
