using System.Collections.Generic;
using System.Text.Json;

namespace BioTrace.KingDee.Abp.KingDee.Parsing;

/// <summary>金蝶 WebAPI 返回中 Result.ResponseStatus 内 SuccessEntitys / FailureEntitys 的通用解析。</summary>
public static class KingDeeResponseStatusParser
{
    public readonly record struct KingDeeSuccessEntityRow(
        string? Number,
        string? Id,
        int? DIndex,
        string? SourceBillNumber);

    public readonly record struct KingDeeFailureEntityRow(
        string? Number,
        int? DIndex,
        string? Message);

    public static bool TryParseAll(
        string? responseJson,
        out bool isSuccessFlag,
        out List<KingDeeSuccessEntityRow> successes,
        out List<KingDeeFailureEntityRow> failures)
    {
        isSuccessFlag = false;
        successes = [];
        failures = [];
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            if (!TryGetResponseStatusFromRoot(doc.RootElement, out var status))
            {
                return false;
            }

            isSuccessFlag = status.TryGetProperty("IsSuccess", out var ok) && ok.ValueKind == JsonValueKind.True;
            successes = ParseSuccessRows(status);
            failures = ParseFailureRows(status);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static List<KingDeeSuccessEntityRow> ParseSuccessRows(JsonElement status)
    {
        var list = new List<KingDeeSuccessEntityRow>();
        if (!status.TryGetProperty("SuccessEntitys", out var entities)
            || entities.ValueKind != JsonValueKind.Array)
        {
            return list;
        }

        foreach (var el in entities.EnumerateArray())
        {
            var number = TryGetStringProp(el, "Number", "FNumber", "FBillNo");
            var id = TryGetStringProp(el, "Id", "FID");
            var dIndex = TryGetIntProp(el, "DIndex");
            var src = TryGetSourceBillNumber(el);
            list.Add(new KingDeeSuccessEntityRow(number, id, dIndex, src));
        }

        return list;
    }

    public static List<KingDeeFailureEntityRow> ParseFailureRows(JsonElement status)
    {
        var list = new List<KingDeeFailureEntityRow>();

        if (status.TryGetProperty("FailEntitys", out var fail1) && fail1.ValueKind == JsonValueKind.Array)
        {
            AppendFailures(list, fail1);
        }

        if (status.TryGetProperty("FailureEntitys", out var fail2) && fail2.ValueKind == JsonValueKind.Array)
        {
            AppendFailures(list, fail2);
        }

        if (status.TryGetProperty("Errors", out var errs) && errs.ValueKind == JsonValueKind.Array)
        {
            foreach (var e in errs.EnumerateArray())
            {
                var msg = e.ValueKind == JsonValueKind.String
                    ? e.GetString()
                    : e.GetRawText();
                list.Add(new KingDeeFailureEntityRow(null, null, msg));
            }
        }

        return list;
    }

    private static void AppendFailures(List<KingDeeFailureEntityRow> list, JsonElement arr)
    {
        foreach (var el in arr.EnumerateArray())
        {
            var number = TryGetStringProp(el, "Number", "FNumber", "FBillNo");
            var dIndex = TryGetIntProp(el, "DIndex");
            var msg = TryGetStringProp(el, "Message", "FieldName", "RowMsg");
            if (string.IsNullOrWhiteSpace(msg) && el.ValueKind == JsonValueKind.String)
            {
                msg = el.GetString();
            }

            list.Add(new KingDeeFailureEntityRow(number, dIndex, msg));
        }
    }

    private static bool TryGetResponseStatusFromRoot(JsonElement root, out JsonElement status)
    {
        status = default;
        if (!TryGetResult(root, out var result))
        {
            return false;
        }

        return result.TryGetProperty("ResponseStatus", out status);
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

    private static string? TryGetSourceBillNumber(JsonElement el)
    {
        var s = TryGetStringProp(el,
            "SourceBillNumber",
            "SrcBillNumber",
            "SrcBillNo",
            "FSrcBillNo",
            "OriginNumber",
            "SrcInterId");
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }

    private static string? TryGetStringProp(JsonElement el, params string[] names)
    {
        foreach (var name in names)
        {
            if (!el.TryGetProperty(name, out var p))
            {
                continue;
            }

            if (p.ValueKind == JsonValueKind.String)
            {
                return p.GetString();
            }

            if (p.ValueKind == JsonValueKind.Number)
            {
                return p.GetRawText();
            }
        }

        return null;
    }

    private static int? TryGetIntProp(JsonElement el, string name)
    {
        if (!el.TryGetProperty(name, out var p))
        {
            return null;
        }

        if (p.ValueKind == JsonValueKind.Number)
        {
            return p.GetInt32();
        }

        if (p.ValueKind == JsonValueKind.String && int.TryParse(p.GetString(), out var v))
        {
            return v;
        }

        return null;
    }
}
