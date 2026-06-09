using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models.Sal;

/// <summary>按编码映射的基础资料（组织、客户、物料、仓库等）。</summary>
public sealed class KingDeeBaseDataNumber
{
    [JsonPropertyName("FNumber")]
    public string? FNumber { get; set; }
}
