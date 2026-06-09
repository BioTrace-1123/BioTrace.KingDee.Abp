using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models;

/// <summary>
/// ExecuteBillQuery 请求参数（对应 data 节点）。
/// </summary>
public sealed class KingDeeBillQueryRequest
{
    [JsonPropertyName("FormId")]
    public required string FormId { get; init; }

    [JsonPropertyName("FieldKeys")]
    public required string FieldKeys { get; init; }

    [JsonPropertyName("FilterString")]
    public string FilterString { get; init; } = string.Empty;

    [JsonPropertyName("OrderString")]
    public string OrderString { get; init; } = string.Empty;

    [JsonPropertyName("TopRowCount")]
    public int TopRowCount { get; init; } = 0;

    [JsonPropertyName("StartRow")]
    public int StartRow { get; init; } = 0;

    [JsonPropertyName("Limit")]
    public int Limit { get; init; } = 2000;

    [JsonPropertyName("SubSystemId")]
    public string SubSystemId { get; init; } = string.Empty;
}
