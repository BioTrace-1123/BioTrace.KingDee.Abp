using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>销售出库单 Save 模型（SAL_OUTSTOCK），参考网关 OutService.SAL_OUTSTOCK。</summary>
public sealed class SalOutStockSaveModel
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

    [JsonPropertyName("FStockOrgId")]
    public KingDeeBaseDataNumber? FStockOrgId { get; set; }

    [JsonPropertyName("FPAYORGID")]
    public KingDeeBaseDataNumber? FPayOrgId { get; set; }

    [JsonPropertyName("FCustomerID")]
    public KingDeeBaseDataNumber? FCustomerId { get; set; }

    [JsonPropertyName("FIsWMS")]
    public bool? FIsWms { get; set; }

    [JsonPropertyName("FIsT2")]
    public bool? FIsT2 { get; set; }

    [JsonPropertyName("FUUID")]
    public string? FUuid { get; set; }

    [JsonPropertyName("F_BJYC_PTDH")]
    public string? FBjycPtdh { get; set; }

    [JsonPropertyName("F_PAEZ_JDDH")]
    public string? FPaezJddh { get; set; }

    [JsonPropertyName("SubHeadEntity")]
    public SalOutStockSubHeadModel? SubHeadEntity { get; set; }

    [JsonPropertyName("FEntity")]
    public List<SalOutStockEntryModel>? FEntity { get; set; }
}

public sealed class SalOutStockSubHeadModel
{
    [JsonPropertyName("FSettleCurrID")]
    public KingDeeBaseDataNumber? FSettleCurrId { get; set; }

    [JsonPropertyName("FExchangeTypeId")]
    public KingDeeBaseDataNumber? FExchangeTypeId { get; set; }

    [JsonPropertyName("FExchangeRate")]
    public decimal? FExchangeRate { get; set; }
}

public sealed class SalOutStockEntryModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FMaterialId")]
    public KingDeeBaseDataNumber? FMaterialId { get; set; }

    [JsonPropertyName("FRealQty")]
    public decimal? FRealQty { get; set; }

    [JsonPropertyName("FSTOCKID")]
    public KingDeeBaseDataNumber? FStockId { get; set; }

    [JsonPropertyName("FIsFree")]
    public bool? FIsFree { get; set; }

    [JsonPropertyName("FLOT")]
    public KingDeeBaseDataNumber? FLot { get; set; }

    [JsonPropertyName("FSrcType")]
    public string? FSrcType { get; set; }

    [JsonPropertyName("FSrcBillNo")]
    public string? FSrcBillNo { get; set; }

    [JsonPropertyName("FSRCRowId")]
    public string? FSrcRowId { get; set; }

    [JsonPropertyName("FSoorDerno")]
    public string? FSoorDerno { get; set; }

    [JsonPropertyName("FEntity_Link")]
    public List<SalOutStockEntryLinkModel>? FEntityLink { get; set; }

    [JsonPropertyName("FSerialSubEntity")]
    public List<SalOutStockSerialRowModel>? FSerialSubEntity { get; set; }
}

public sealed class SalOutStockEntryLinkModel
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

    [JsonPropertyName("FEntity_Link_FSalBaseQtyOld")]
    public decimal? FEntityLinkFSalBaseQtyOld { get; set; }
}

public sealed class SalOutStockSerialRowModel
{
    /// <summary>子表行内码；新增序列号行时金蝶要求传 <c>0</c>（与 WebAPI Save 插件写法一致）。</summary>
    [JsonPropertyName("FDetailID")]
    public string? FDetailId { get; set; }

    [JsonPropertyName("FSerialNo")]
    public string? FSerialNo { get; set; }
}
