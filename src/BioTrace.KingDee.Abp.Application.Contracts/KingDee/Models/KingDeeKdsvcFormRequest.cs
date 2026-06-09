using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models;

/// <summary>
/// 金蝶 kdsvc DynamicForm 调用外层载荷：<c>{ "formid", "data" }</c>（与 OpenAPI 示例一致）。
/// </summary>
public sealed class KingDeeKdsvcFormRequest
{
    [JsonPropertyName("formid")]
    public required string FormId { get; init; }

    /// <summary>Save 时为 <see cref="KingDeeSaveRequestPayload"/> 等业务对象（由 <see cref="KingDeeSaveOptions.ToApiData"/> 生成）。</summary>
    [JsonPropertyName("data")]
    public required object Data { get; init; }
}
