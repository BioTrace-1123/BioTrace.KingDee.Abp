using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>发货通知单 Save 模型（SAL_DELIVERYNOTICE）。</summary>
public sealed class SalDeliveryNoticeSaveModel
{
    [JsonPropertyName("FID")]
    public long? FId { get; set; }

    [JsonPropertyName("FBillNo")]
    public string? FBillNo { get; set; }

    [JsonPropertyName("FBillTypeID")]
    public KingDeeBillTypeId? FBillTypeId { get; set; }

    [JsonPropertyName("FDate")]
    public string? FDate { get; set; }

    [JsonPropertyName("FSaleOrgId")]
    public KingDeeBaseDataNumber? FSaleOrgId { get; set; }

    [JsonPropertyName("FCustomerId")]
    public KingDeeBaseDataNumber? FCustomerId { get; set; }

    [JsonPropertyName("FDeliveryOrgID")]
    public KingDeeBaseDataNumber? FDeliveryOrgId { get; set; }

    [JsonPropertyName("FSaleOrderNo")]
    public string? FSaleOrderNo { get; set; }

    [JsonPropertyName("F_IsFanZhongTaiBill")]
    public int? FIsFanZhongTaiBill { get; set; }

    [JsonPropertyName("F_BJYC_PTID")]
    public string? FBjycPtId { get; set; }

    [JsonPropertyName("F_BJYC_PTDH")]
    public string? FBjycPtdh { get; set; }

    [JsonPropertyName("F_BJYC_XTDH")]
    public string? FBjycXtdh { get; set; }

    [JsonPropertyName("FDeliveryNoticeEntry")]
    public List<SalDeliveryNoticeEntryModel>? FDeliveryNoticeEntry { get; set; }
}

public sealed class SalDeliveryNoticeEntryModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FMaterialId")]
    public KingDeeBaseDataNumber? FMaterialId { get; set; }

    [JsonPropertyName("FUnitId")]
    public KingDeeBaseDataNumber? FUnitId { get; set; }

    [JsonPropertyName("FQty")]
    public decimal? FQty { get; set; }

    [JsonPropertyName("FBaseQty")]
    public decimal? FBaseQty { get; set; }

    [JsonPropertyName("FDeliveryDate")]
    public string? FDeliveryDate { get; set; }

    [JsonPropertyName("FStockId")]
    public KingDeeBaseDataNumber? FStockId { get; set; }

    [JsonPropertyName("FStockOrgId")]
    public KingDeeBaseDataNumber? FStockOrgId { get; set; }

    [JsonPropertyName("FSettleOrgIds")]
    public KingDeeBaseDataNumber? FSettleOrgIds { get; set; }
}
