using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>销售订单 Save 模型（SAL_SaleOrder），字段与 A30/WebAPI 对齐。</summary>
public sealed class SalSaleOrderSaveModel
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

    [JsonPropertyName("FCustId")]
    public KingDeeBaseDataNumber? FCustId { get; set; }

    [JsonPropertyName("FSalerId")]
    public KingDeeBaseDataNumber? FSalerId { get; set; }

    [JsonPropertyName("FBusinessType")]
    public string? FBusinessType { get; set; }

    [JsonPropertyName("F_IsFanZhongTaiBill")]
    public int? FIsFanZhongTaiBill { get; set; }

    /// <summary>泛中台交易号（DO/RO 等），幂等与退货关联键。</summary>
    [JsonPropertyName("FanZhongTaiTransaction")]
    public string? FanZhongTaiTransaction { get; set; }

    [JsonPropertyName("F_BJYC_PTID")]
    public string? FBjycPtId { get; set; }

    [JsonPropertyName("F_BJYC_XTDH")]
    public string? FBjycXtdh { get; set; }

    [JsonPropertyName("F_BJYC_PTDH")]
    public string? FBjycPtdh { get; set; }

    /// <summary>与表头 <see cref="FBjycPtdh"/> 同源（金蝶二开平台单号字段 <c>F_BJYC_PTDHA</c>）。</summary>
    [JsonPropertyName("F_BJYC_PTDHA")]
    public string? FBjycPtdha { get; set; }

    [JsonPropertyName("FSaleOrderFinance")]
    public SalSaleOrderFinanceModel? FSaleOrderFinance { get; set; }

    [JsonPropertyName("FSaleOrderEntry")]
    public List<SalSaleOrderEntryModel>? FSaleOrderEntry { get; set; }

    [JsonPropertyName("F_kdyc_Combo1")]
    public string? FKdycCombo1 { get; set; }

    [JsonPropertyName("F_kdyc_Text")]
    public string? FKdycText { get; set; }

    [JsonPropertyName("F_kdyc_Text1")]
    public string? FKdycText1 { get; set; }

    [JsonPropertyName("F_kdyc_Text2")]
    public string? FKdycText2 { get; set; }

    [JsonPropertyName("F_kdyc_Text3")]
    public string? FKdycText3 { get; set; }

    [JsonPropertyName("F_kdyc_Text4")]
    public string? FKdycText4 { get; set; }

    [JsonPropertyName("F_kdyc_Text5")]
    public string? FKdycText5 { get; set; }

    [JsonPropertyName("F_kdyc_Text6")]
    public string? FKdycText6 { get; set; }

    [JsonPropertyName("F_kdyc_Text7")]
    public string? FKdycText7 { get; set; }

    [JsonPropertyName("F_kdyc_Text8")]
    public string? FKdycText8 { get; set; }

    /// <summary>销售订单标准必填：结算币别等。</summary>
    [JsonPropertyName("FNote")]
    public string? FNote { get; set; }

    /// <summary>平台来源（与线上下行、K3SalesOrderModel 一致）。</summary>
    [JsonPropertyName("FPlatformSource")]
    public string? FPlatformSource { get; set; }

    [JsonPropertyName("FPlatformStoreName")]
    public string? FPlatformStoreName { get; set; }

    [JsonPropertyName("FplatformOrderCode")]
    public string? FplatformOrderCode { get; set; }

    [JsonPropertyName("FplatformStoreCode")]
    public string? FplatformStoreCode { get; set; }

    [JsonPropertyName("Fddqty")]
    public decimal? Fddqty { get; set; }

    /// <summary>订单标签（金蝶元数据字段键名为 <c>FLabel</c>）。</summary>
    [JsonPropertyName("FLabel")]
    public string? FLabel { get; set; }

    [JsonPropertyName("Foaid")]
    public string? Foaid { get; set; }

    [JsonPropertyName("FexpressTypeCode")]
    public string? FexpressTypeCode { get; set; }

    [JsonPropertyName("FextProps")]
    public string? FextProps { get; set; }

    [JsonPropertyName("FencryptionName")]
    public string? FencryptionName { get; set; }

    [JsonPropertyName("Fname")]
    public string? Fname { get; set; }

    [JsonPropertyName("Ftelephone")]
    public string? Ftelephone { get; set; }

    [JsonPropertyName("Fmoblie")]
    public string? Fmoblie { get; set; }

    [JsonPropertyName("FencryptionMobile")]
    public string? FencryptionMobile { get; set; }

    [JsonPropertyName("FencryptionTelephone")]
    public string? FencryptionTelephone { get; set; }

    [JsonPropertyName("FGcountry")]
    public string? FGcountry { get; set; }

    [JsonPropertyName("Faddress")]
    public string? Faddress { get; set; }

    [JsonPropertyName("FencryptionAddress")]
    public string? FencryptionAddress { get; set; }

    [JsonPropertyName("ForderPaymentTime")]
    public string? ForderPaymentTime { get; set; }

    [JsonPropertyName("Fprovince")]
    public string? FProvince { get; set; }

    [JsonPropertyName("Fcity")]
    public string? FCity { get; set; }

    [JsonPropertyName("Fdistrict")]
    public string? FDistrict { get; set; }

    /// <summary>二开：终端客户（与星空 WebAPI 导出模板 <c>F_kdyc_ZZKH</c> 一致）。</summary>
    [JsonPropertyName("F_kdyc_ZZKH")]
    public KingDeeBaseDataNumber? FKdycZzkh { get; set; }

    [JsonPropertyName("F_kdyc_Combo")]
    public string? FKdycCombo { get; set; }

    /// <summary>二开辅助资料（内层 <c>FNumber</c>）。</summary>
    [JsonPropertyName("F_kdyc_Assistant")]
    public KingDeeBaseDataNumber? FKdycAssistant { get; set; }

    /// <summary>二开基础资料（内层全大写 <c>FNUMBER</c>，与单据类型一致）。</summary>
    [JsonPropertyName("F_kdyc_Base")]
    public KingDeeBillTypeId? FKdycBase { get; set; }

    [JsonPropertyName("F_BJYC_ProvinceCity")]
    public KingDeeBillTypeId? FBjycProvinceCity { get; set; }

    [JsonPropertyName("F_SAEG_PT")]
    public KingDeeBillTypeId? FSaegPt { get; set; }

    [JsonPropertyName("F_SAEG_PTQD")]
    public KingDeeBillTypeId? FSaegPtqd { get; set; }

    [JsonPropertyName("F_SAEG_PTQDA")]
    public KingDeeBillTypeId? FSaegPtqda { get; set; }

    [JsonPropertyName("F_SAEG_DYWL")]
    public KingDeeBillTypeId? FSaegDywl { get; set; }

    [JsonPropertyName("F_RPAI_GSLB")]
    public KingDeeBaseDataNumber? FRpaiGslb { get; set; }

    [JsonPropertyName("F_RPAI_ZF")]
    public KingDeeBaseDataNumber? FRpaiZf { get; set; }

    /// <summary>
    /// 标准「折扣额」；若账套销售订单未扩展该字段，切勿赋值（Save 会报实体无 Discount 属性）。
    /// </summary>
    [JsonPropertyName("FDiscount")]
    public decimal? FDiscount { get; set; }

    /// <summary>二开：优惠券金额字段（由账套/业务自行赋值；网关销售订单 Save 不写入）。</summary>
    [JsonPropertyName("F_BJYC_YHQJE")]
    public decimal? FBjycYhqje { get; set; }
}


public sealed class SalSaleOrderFinanceModel
{
    [JsonPropertyName("FEntryId")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSettleCurrId")]
    public KingDeeBaseDataNumber? FSettleCurrId { get; set; }

    [JsonPropertyName("FRecConditionId")]
    public KingDeeBaseDataNumber? FRecConditionId { get; set; }

    [JsonPropertyName("FIsPriceExcludeTax")]
    public string? FIsPriceExcludeTax { get; set; }

    [JsonPropertyName("FSettleModeId")]
    public KingDeeBaseDataNumber? FSettleModeId { get; set; }

    [JsonPropertyName("FIsIncludedTax")]
    public string? FIsIncludedTax { get; set; }

    [JsonPropertyName("FPriceListId")]
    public KingDeeBaseDataNumber? FPriceListId { get; set; }

    [JsonPropertyName("FDiscountListId")]
    public KingDeeBaseDataNumber? FDiscountListId { get; set; }

    [JsonPropertyName("FExchangeTypeId")]
    public KingDeeBaseDataNumber? FExchangeTypeId { get; set; }

    /// <summary>付款方（客户）。</summary>
    [JsonPropertyName("FChargeId")]
    public KingDeeBaseDataNumber? FChargeId { get; set; }
}

public sealed class SalSaleOrderEntryModel
{
    [JsonPropertyName("FEntryID")]
    public long? FEntryId { get; set; }

    [JsonPropertyName("FSeq")]
    public int? FSeq { get; set; }

    [JsonPropertyName("FMaterialId")]
    public KingDeeBaseDataNumber? FMaterialId { get; set; }

    [JsonPropertyName("FUnitID")]
    public KingDeeBaseDataNumber? FUnitId { get; set; }

    [JsonPropertyName("FQty")]
    public decimal? FQty { get; set; }

    [JsonPropertyName("FDeliveryDate")]
    public string? FDeliveryDate { get; set; }

    [JsonPropertyName("FSettleOrgIds")]
    public KingDeeBaseDataNumber? FSettleOrgIds { get; set; }

    [JsonPropertyName("FStockOrgId")]
    public KingDeeBaseDataNumber? FStockOrgId { get; set; }

    /// <summary>发货仓库（元数据内层键名常为 <c>FNUMBER</c>，使用 <see cref="KingDeeStockLocId"/>）。</summary>
    [JsonPropertyName("FSOStockId")]
    public KingDeeStockLocId? FSoStockId { get; set; }

    [JsonPropertyName("FTaxPrice")]
    public decimal? FTaxPrice { get; set; }

    /// <summary>单价（与线上下行/A30 一致；与 <see cref="FTaxPrice"/> 按账套二选一或并存）。</summary>
    [JsonPropertyName("FPrice")]
    public decimal? FPrice { get; set; }

    /// <summary>金额。</summary>
    [JsonPropertyName("FAmount")]
    public decimal? FAmount { get; set; }

    /// <summary>分录折扣额。</summary>
    [JsonPropertyName("FDiscount")]
    public decimal? FDiscount { get; set; }

    /// <summary>二开：明细优惠券金额（由账套/业务自行赋值；网关销售订单 Save 不写入）。</summary>
    [JsonPropertyName("F_BJYC_YHQJE")]
    public decimal? FBjycYhqje { get; set; }

    [JsonPropertyName("FEntryTaxRate")]
    public decimal? FEntryTaxRate { get; set; }

    [JsonPropertyName("FEntryvalueAddedService")]
    public string? FEntryvalueAddedService { get; set; }

    [JsonPropertyName("FSerialNo")]
    public string? FSerialNo { get; set; }

    [JsonPropertyName("FReturnType")]
    public string? FReturnType { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link")]
    public List<SalSaleOrderEntryLinkModel>? FSaleOrderEntryLink { get; set; }
}

/// <summary>退货类型销售订单分录关联原销售订单分录。</summary>
public sealed class SalSaleOrderEntryLinkModel
{
    [JsonPropertyName("FSaleOrderEntry_Link_FRuleId")]
    public string? FSaleOrderEntryLinkFRuleId { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FSTableName")]
    public string? FSaleOrderEntryLinkFSTableName { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FSBillId")]
    public string? FSaleOrderEntryLinkFSBillId { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FSId")]
    public string? FSaleOrderEntryLinkFSId { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FBASEUNITQTY")]
    public decimal? FSaleOrderEntryLinkFBaseUnitQty { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FSTOCKBASEQTY")]
    public decimal? FSaleOrderEntryLinkFStockBaseQty { get; set; }

    [JsonPropertyName("FSaleOrderEntry_Link_FPURBASEQTY")]
    public decimal? FSaleOrderEntryLinkFPurBaseQty { get; set; }
}
