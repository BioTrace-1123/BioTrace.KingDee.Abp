using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>销售退货单 Save 模型（SAL_RETURNSTOCK），参考网关 InService.SAL_RETURNSTOCK。</summary>
public sealed class SalReturnStockSaveModel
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

    [JsonPropertyName("FStockOrgId")]
    public KingDeeBaseDataNumber? FStockOrgId { get; set; }

    [JsonPropertyName("FIsWMS")]
    public bool? FIsWms { get; set; }

    [JsonPropertyName("FUUID")]
    public string? FUuid { get; set; }

    [JsonPropertyName("F_BJYC_PTID")]
    public string? FBjycPtId { get; set; }

    [JsonPropertyName("F_BJYC_PTDH")]
    public string? FBjycPtdh { get; set; }

    [JsonPropertyName("F_BJYC_SHDH")]
    public string? FBjycShdh { get; set; }

    [JsonPropertyName("F_BJYC_KDDH")]
    public string? FBjycKddh { get; set; }

    [JsonPropertyName("SubHeadEntity")]
    public SalReturnStockSubHeadModel? SubHeadEntity { get; set; }

    [JsonPropertyName("FEntity")]
    public List<SalReturnStockEntryModel>? FEntity { get; set; }
}

public sealed class SalReturnStockSubHeadModel
{
    [JsonPropertyName("FSettleCurrId")]
    public KingDeeBaseDataNumber? FSettleCurrId { get; set; }

    [JsonPropertyName("FSettleOrgId")]
    public KingDeeBaseDataNumber? FSettleOrgId { get; set; }
}

public sealed class SalReturnStockEntryModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FMaterialId")]
    public KingDeeBaseDataNumber? FMaterialId { get; set; }

    [JsonPropertyName("FRealQty")]
    public decimal? FRealQty { get; set; }

    [JsonPropertyName("FIsFree")]
    public bool? FIsFree { get; set; }

    [JsonPropertyName("FUnitId")]
    public KingDeeBaseDataNumber? FUnitId { get; set; }

    [JsonPropertyName("FSTOCKSTATUSID")]
    public KingDeeBaseDataNumber? FStockStatusId { get; set; }

    [JsonPropertyName("FMustqty")]
    public decimal? FMustQty { get; set; }

    [JsonPropertyName("FStockId")]
    public KingDeeBaseDataNumber? FStockId { get; set; }

    [JsonPropertyName("FMrbEntryId")]
    public string? FMrbEntryId { get; set; }

    [JsonPropertyName("FMrbBillNo")]
    public string? FMrbBillNo { get; set; }

    [JsonPropertyName("FOrderNo")]
    public string? FOrderNo { get; set; }

    [JsonPropertyName("FDeliveryDate")]
    public string? FDeliveryDate { get; set; }

    [JsonPropertyName("FReturnType")]
    public KingDeeBaseDataNumber? FReturnType { get; set; }

    [JsonPropertyName("FSrcBillTypeID")]
    public string? FSrcBillTypeId { get; set; }

    [JsonPropertyName("FSrcBillNo")]
    public string? FSrcBillNo { get; set; }

    [JsonPropertyName("FSRCRowId")]
    public string? FSrcRowId { get; set; }

    [JsonPropertyName("FEntity_Link")]
    public List<SalReturnStockEntryLinkModel>? FEntityLink { get; set; }

    [JsonPropertyName("FSerialSubEntity")]
    public List<SalReturnStockSerialRowModel>? FSerialSubEntity { get; set; }
}

public sealed class SalReturnStockEntryLinkModel
{
    [JsonPropertyName("FEntity_Link_FRuleId")]
    public string? FEntityLinkFRuleId { get; set; }

    [JsonPropertyName("FEntity_Link_FSTableName")]
    public string? FEntityLinkFSTableName { get; set; }

    [JsonPropertyName("FEntity_Link_FSBillId")]
    public string? FEntityLinkFSBillId { get; set; }

    [JsonPropertyName("FEntity_Link_FSId")]
    public string? FEntityLinkFSId { get; set; }

    [JsonPropertyName("FEntity_Link_FBaseUnitQtyOld")]
    public decimal? FEntityLinkFBaseUnitQtyOld { get; set; }

    [JsonPropertyName("FEntity_Link_FBaseUnitQty")]
    public decimal? FEntityLinkFBaseUnitQty { get; set; }
}

public sealed class SalReturnStockSerialRowModel
{
    [JsonPropertyName("FSerialNo")]
    public string? FSerialNo { get; set; }
}
