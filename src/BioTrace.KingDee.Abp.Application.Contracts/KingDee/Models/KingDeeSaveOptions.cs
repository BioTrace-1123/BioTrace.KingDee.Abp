namespace BioTrace.KingDee.Abp.KingDee.Models;

/// <summary>
/// 金蝶K3 Save操作参数配置
/// </summary>
public class KingDeeSaveOptions
{
    /// <summary>
    /// 需要更新的字段（仅更新操作时使用）
    /// </summary>
    public string[]? NeedUpDateFields { get; set; }

    /// <summary>
    /// 需要返回的字段集合，格式：[key, entitykey.key, ...]
    /// </summary>
    public string[]? NeedReturnFields { get; set; }

    /// <summary>
    /// 是否删除已存在的分录，默认 true
    /// </summary>
    public bool IsDeleteEntry { get; set; } = true;

    /// <summary>
    /// 表单所在的子系统内码
    /// </summary>
    public string? SubSystemId { get; set; }

    /// <summary>
    /// 是否验证所有的基础资料有效性，默认 false
    /// </summary>
    public bool IsVerifyBaseDataField { get; set; } = false;

    /// <summary>
    /// 是否批量填充分录，默认 true
    /// </summary>
    public bool IsEntryBatchFill { get; set; } = true;

    /// <summary>
    /// 是否验证数据合法性标志，默认 true（设为 false 时不对数据合法性进行校验）
    /// </summary>
    public bool ValidateFlag { get; set; } = true;

    /// <summary>
    /// 是否用编码搜索基础资料，默认 true
    /// </summary>
    public bool NumberSearch { get; set; } = true;

    /// <summary>
    /// 是否自动调整JSON字段顺序，默认 false
    /// 注意：建议保持 false，否则可能会有字段值被覆盖或丢失
    /// </summary>
    public bool IsAutoAdjustField { get; set; } = false;

    /// <summary>
    /// 交互标志集合，分号分隔，格式："flag1;flag2;..."
    /// 例如：允许负库存标识：STK_InvCheckResult
    /// </summary>
    public string? InterationFlags { get; set; }

    /// <summary>
    /// 是否允许忽略交互，默认 true
    /// </summary>
    public bool IgnoreInterationFlag { get; set; } = true;

    /// <summary>
    /// 是否控制精度，为 true 时对金额、单价和数量字段进行精度验证，默认 false
    /// </summary>
    public bool IsControlPrecision { get; set; } = false;

    /// <summary>
    /// 校验Json数据包是否重复传入，一旦重复传入，接口调用失败，默认 false
    /// </summary>
    public bool ValidateRepeatJson { get; set; } = false;

    /// <summary>
    /// 是否自动提交并审核（非标准参数，业务扩展）
    /// </summary>
    public bool IsAutoSubmitAndAudit { get; set; } = false;

    /// <summary>
    /// 创建默认配置（适用于创建操作）
    /// </summary>
    public static KingDeeSaveOptions CreateDefault() => new()
    {
        IsVerifyBaseDataField = true,
        IsDeleteEntry = true,
        IsEntryBatchFill = true,
        ValidateFlag = true,
        NumberSearch = true,
        IsAutoAdjustField = false,
        IgnoreInterationFlag = true,
        IsControlPrecision = false,
        ValidateRepeatJson = false,
        IsAutoSubmitAndAudit = false
    };

    /// <summary>
    /// 创建更新操作配置
    /// </summary>
    /// <param name="needUpdateFields">需要更新的字段列表</param>
    public static KingDeeSaveOptions CreateForUpdate(string[] needUpdateFields) => new()
    {
        NeedUpDateFields = needUpdateFields ?? throw new ArgumentNullException(nameof(needUpdateFields)),
        IsVerifyBaseDataField = true,
        IsDeleteEntry = false,
        IsEntryBatchFill = false,
        ValidateFlag = true,
        NumberSearch = true,
        IsAutoAdjustField = false
    };

    /// <summary>
    /// 转换为金蝶 DynamicFormService.Save（<c>Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Save.common.kdsvc</c>）所需的 <c>data</c> 对象（单条保存；控制项为字符串 <c>"true"</c>/<c>"false"</c>，与官方示例一致）。
    /// </summary>
    public object ToApiData(object model)
    {
        return new KingDeeSaveRequestPayload
        {
            NeedUpDateFields = NeedUpDateFields ?? Array.Empty<string>(),
            NeedReturnFields = NeedReturnFields ?? Array.Empty<string>(),
            IsDeleteEntry = ToK3BoolString(IsDeleteEntry),
            SubSystemId = string.IsNullOrWhiteSpace(SubSystemId) ? null : SubSystemId.Trim(),
            IsVerifyBaseDataField = ToK3BoolString(IsVerifyBaseDataField),
            IsEntryBatchFill = ToK3BoolString(IsEntryBatchFill),
            ValidateFlag = ToK3BoolString(ValidateFlag),
            NumberSearch = ToK3BoolString(NumberSearch),
            IsAutoAdjustField = ToK3BoolString(IsAutoAdjustField),
            InterationFlags = string.IsNullOrWhiteSpace(InterationFlags) ? null : InterationFlags.Trim(),
            IgnoreInterationFlag = ToK3BoolString(IgnoreInterationFlag),
            IsControlPrecision = ToK3BoolString(IsControlPrecision),
            ValidateRepeatJson = ToK3BoolString(ValidateRepeatJson),
            Model = model,
            IsAutoSubmitAndAudit = IsAutoSubmitAndAudit ? "true" : null
        };
    }

    private static string ToK3BoolString(bool value) => value ? "true" : "false";
}
