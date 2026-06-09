using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace BioTrace.KingDee.Abp.KingDee.Parsing;

/// <summary>
/// 解析下推（Push）等返回 JSON 中首张目标单单号或批量源单→目标单映射。
/// </summary>
public static class KingDeePushResultParser
{
    public readonly record struct KingDeePushMappedBill(string? SourceBillNumber, string TargetBillNumber, string? TargetBillId);

    public static bool TryParseConvertSuccessFirstBillRef(string? responseJson, out string? billId, out string? billNo)
    {
        billId = null;
        billNo = null;
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            if (!doc.RootElement.TryGetProperty("Result", out var result))
            {
                return false;
            }

            if (!result.TryGetProperty("ConvertResponseStatus", out var cv))
            {
                return false;
            }

            if (!cv.TryGetProperty("IsSuccess", out var ok) || ok.ValueKind != JsonValueKind.True)
            {
                return false;
            }

            if (!cv.TryGetProperty("SuccessEntitys", out var entities)
                || entities.ValueKind != JsonValueKind.Array
                || entities.GetArrayLength() == 0)
            {
                return false;
            }

            var first = entities[0];
            if (first.TryGetProperty("Id", out var idEl))
            {
                billId = idEl.ValueKind switch
                {
                    JsonValueKind.String => idEl.GetString(),
                    JsonValueKind.Number => idEl.GetRawText(),
                    _ => null
                };
            }

            if (first.TryGetProperty("Number", out var numEl) && numEl.ValueKind != JsonValueKind.Null)
            {
                billNo = numEl.ValueKind == JsonValueKind.String ? numEl.GetString() : numEl.GetRawText();
            }

            return !string.IsNullOrWhiteSpace(billId) || !string.IsNullOrWhiteSpace(billNo);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static bool TryParseFirstBillNo(string? responseJson, out string? billNo, out string? billId)
    {
        billNo = null;
        billId = null;
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;
            if (!TryGetResult(root, out var result))
            {
                return false;
            }

            if (!result.TryGetProperty("ResponseStatus", out var status))
            {
                return false;
            }

            if (!status.TryGetProperty("IsSuccess", out var ok) || ok.ValueKind != JsonValueKind.True)
            {
                return false;
            }

            if (!status.TryGetProperty("SuccessEntitys", out var entities)
                || entities.ValueKind != JsonValueKind.Array
                || entities.GetArrayLength() == 0)
            {
                return false;
            }

            var first = entities[0];
            if (first.TryGetProperty("Number", out var num))
            {
                billNo = num.ValueKind == JsonValueKind.String ? num.GetString() : num.GetRawText();
            }

            if (first.TryGetProperty("Id", out var id))
            {
                billId = id.ValueKind == JsonValueKind.String ? id.GetString() : id.GetRawText();
            }

            return !string.IsNullOrWhiteSpace(billNo);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static bool TryParseAllPushMappings(
        string? responseJson,
        IReadOnlyList<string> requestedSourceBillNumbers,
        out List<KingDeePushMappedBill> mappings,
        out string? errorSummary)
    {
        mappings = [];
        errorSummary = null;
        if (!KingDeeResponseStatusParser.TryParseAll(responseJson, out var isOk, out var successes, out var failures))
        {
            errorSummary = "无法解析下推响应";
            return false;
        }

        if (successes.Count == 0)
        {
            errorSummary = failures.Count > 0
                ? string.Join("; ", failures.Select(f => f.Message ?? f.Number ?? "失败"))
                : (isOk ? "下推成功但无 SuccessEntitys" : "下推失败且无明细");
            return false;
        }

        for (var i = 0; i < successes.Count; i++)
        {
            var row = successes[i];
            if (string.IsNullOrWhiteSpace(row.Number))
            {
                continue;
            }

            string? src = row.SourceBillNumber;
            if (string.IsNullOrWhiteSpace(src) && row.DIndex is >= 0 and var d
                                                 && d < requestedSourceBillNumbers.Count)
            {
                src = requestedSourceBillNumbers[d];
            }

            if (string.IsNullOrWhiteSpace(src) && i < requestedSourceBillNumbers.Count)
            {
                src = requestedSourceBillNumbers[i];
            }

            mappings.Add(new KingDeePushMappedBill(src?.Trim(), row.Number!.Trim(), row.Id?.Trim()));
        }

        return mappings.Count > 0;
    }

    private static bool TryGetResult(JsonElement root, out JsonElement result)
    {
        if (root.TryGetProperty("Result", out result))
        {
            return true;
        }

        if (root.TryGetProperty("result", out result))
        {
            return true;
        }

        result = default;
        return false;
    }
}
