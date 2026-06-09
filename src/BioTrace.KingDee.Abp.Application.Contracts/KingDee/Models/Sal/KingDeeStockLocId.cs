using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>
/// 销售订单分录仓库/仓位（<c>FSOStockId</c> 等）。金蝶 SAL_SaleOrder 元数据常见内层键名为全大写 <c>FNUMBER</c>，与 <see cref="KingDeeBaseDataNumber"/> 的 <c>FNumber</c> 区分。
/// </summary>
public sealed class KingDeeStockLocId
{
    [JsonPropertyName("FNUMBER")]
    public string? FNumber { get; set; }
}
