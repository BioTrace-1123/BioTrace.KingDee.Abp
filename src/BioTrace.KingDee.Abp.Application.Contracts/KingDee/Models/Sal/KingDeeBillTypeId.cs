using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>单据类型基础资料（WebAPI 键名为 FNUMBER）。</summary>
public sealed class KingDeeBillTypeId
{
    [JsonPropertyName("FNUMBER")]
    public string? FNumber { get; set; }
}
