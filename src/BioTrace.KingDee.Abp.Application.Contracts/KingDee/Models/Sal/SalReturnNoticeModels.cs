using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>退货通知单 Save 模型（SAL_RETURNNOTICE），与 A30 BuildReturnNoticeSaveRoot 对齐。</summary>
public sealed class SalReturnNoticeSaveModel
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

    [JsonPropertyName("FRetcustId")]
    public KingDeeBaseDataNumber? FRetcustId { get; set; }

    [JsonPropertyName("FRetorgId")]
    public KingDeeBaseDataNumber? FRetorgId { get; set; }

    [JsonPropertyName("F_IsFanZhongTaiBill")]
    public int? FIsFanZhongTaiBill { get; set; }

    [JsonPropertyName("F_BJYC_PTID")]
    public string? FBjycPtId { get; set; }

    [JsonPropertyName("F_BJYC_XTDH")]
    public string? FBjycXtdh { get; set; }

    [JsonPropertyName("F_BJYC_PTDH")]
    public string? FBjycPtdh { get; set; }

    [JsonPropertyName("SubHeadEntity")]
    public SalReturnNoticeSubHeadModel? SubHeadEntity { get; set; }

    [JsonPropertyName("FEntity")]
    public List<SalReturnNoticeEntryModel>? FEntity { get; set; }
}

public sealed class SalReturnNoticeSubHeadModel
{
    [JsonPropertyName("FSettleCurrId")]
    public KingDeeBaseDataNumber? FSettleCurrId { get; set; }

    [JsonPropertyName("FSettleOrgId")]
    public KingDeeBaseDataNumber? FSettleOrgId { get; set; }
}

public sealed class SalReturnNoticeEntryModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FMaterialId")]
    public KingDeeBaseDataNumber? FMaterialId { get; set; }

    [JsonPropertyName("FQty")]
    public decimal? FQty { get; set; }

    [JsonPropertyName("FStockId")]
    public KingDeeBaseDataNumber? FStockId { get; set; }

    /// <summary>金蝶部分账套为字符串 "true"/"false"。</summary>
    [JsonPropertyName("FIsFree")]
    public string? FIsFree { get; set; }

    [JsonPropertyName("FRmType")]
    public KingDeeBaseDataNumber? FRmType { get; set; }

    [JsonPropertyName("FOrderNo")]
    public string? FOrderNo { get; set; }

    [JsonPropertyName("FSRCRowId")]
    public string? FSrcRowId { get; set; }

    [JsonPropertyName("FEntity_Link")]
    public List<SalReturnNoticeEntryLinkModel>? FEntityLink { get; set; }
}

public sealed class SalReturnNoticeEntryLinkModel
{
    [JsonPropertyName("FEntity_Link_FRuleId")]
    public string? FEntityLinkFRuleId { get; set; }

    [JsonPropertyName("FEntity_Link_FSTableName")]
    public string? FEntityLinkFSTableName { get; set; }

    [JsonPropertyName("FEntity_Link_FSBillId")]
    public string? FEntityLinkFSBillId { get; set; }

    [JsonPropertyName("FEntity_Link_FSId")]
    public string? FEntityLinkFSId { get; set; }

    [JsonPropertyName("FEntity_Link_FBASEUNITQTYOLD")]
    public decimal? FEntityLinkFBaseUnitQtyOld { get; set; }

    [JsonPropertyName("FEntity_Link_FBASEUNITQTY")]
    public decimal? FEntityLinkFBaseUnitQty { get; set; }

    [JsonPropertyName("FEntity_Link_FSALBASEQTYOLD")]
    public decimal? FEntityLinkFSalBaseQtyOld { get; set; }

    [JsonPropertyName("FEntity_Link_FSALBASEQTY")]
    public decimal? FEntityLinkFSalBaseQty { get; set; }
}
