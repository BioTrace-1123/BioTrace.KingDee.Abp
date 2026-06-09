using System.Text.Json.Serialization;

namespace BioTrace.KingDee.Abp.KingDee.Models;

/// <summary>
/// 金蝶 <c>DynamicFormService.Save</c> 请求体中的 <c>data</c> 节（与官方 WebAPI 示例一致：控制项为字符串 <c>"true"</c>/<c>"false"</c>，非批量接口）。
/// </summary>
public sealed class KingDeeSaveRequestPayload
{
    [JsonPropertyName("NeedUpDateFields")]
    [JsonPropertyOrder(0)]
    public string[] NeedUpDateFields { get; init; } = [];

    [JsonPropertyName("NeedReturnFields")]
    [JsonPropertyOrder(1)]
    public string[] NeedReturnFields { get; init; } = [];

    [JsonPropertyName("IsDeleteEntry")]
    [JsonPropertyOrder(2)]
    public string IsDeleteEntry { get; init; } = "true";

    [JsonPropertyName("SubSystemId")]
    [JsonPropertyOrder(3)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SubSystemId { get; init; }

    [JsonPropertyName("IsVerifyBaseDataField")]
    [JsonPropertyOrder(4)]
    public string IsVerifyBaseDataField { get; init; } = "false";

    [JsonPropertyName("IsEntryBatchFill")]
    [JsonPropertyOrder(5)]
    public string IsEntryBatchFill { get; init; } = "true";

    [JsonPropertyName("ValidateFlag")]
    [JsonPropertyOrder(6)]
    public string ValidateFlag { get; init; } = "true";

    [JsonPropertyName("NumberSearch")]
    [JsonPropertyOrder(7)]
    public string NumberSearch { get; init; } = "true";

    [JsonPropertyName("IsAutoAdjustField")]
    [JsonPropertyOrder(8)]
    public string IsAutoAdjustField { get; init; } = "false";

    [JsonPropertyName("InterationFlags")]
    [JsonPropertyOrder(9)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InterationFlags { get; init; }

    [JsonPropertyName("IgnoreInterationFlag")]
    [JsonPropertyOrder(10)]
    public string IgnoreInterationFlag { get; init; } = "true";

    [JsonPropertyName("IsControlPrecision")]
    [JsonPropertyOrder(11)]
    public string IsControlPrecision { get; init; } = "false";

    [JsonPropertyName("ValidateRepeatJson")]
    [JsonPropertyOrder(12)]
    public string ValidateRepeatJson { get; init; } = "false";

    [JsonPropertyName("Model")]
    [JsonPropertyOrder(13)]
    public object? Model { get; init; }

    [JsonPropertyName("IsAutoSubmitAndAudit")]
    [JsonPropertyOrder(14)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IsAutoSubmitAndAudit { get; init; }
}
