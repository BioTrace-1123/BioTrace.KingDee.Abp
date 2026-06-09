using System.Text.Json;

namespace BioTrace.KingDee.Abp.KingDee.Parsing;

/// <summary>
/// Save / BatchSave 等接口返回 JSON 的通用解析（与 BOS 插件中 Result.ResponseStatus 结构对齐）。
/// </summary>
public static class KingDeeSaveResponseParser
{
    public static bool TryParse(string? responseJson, out KingDeeSaveOperationResult result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(responseJson))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;
            if (!TryGetResponseStatus(root, out var status))
            {
                return false;
            }

            var isSuccess = status.TryGetProperty("IsSuccess", out var ok) && ok.ValueKind == JsonValueKind.True;
            string? billId = null;
            string? billNo = null;

            if (status.TryGetProperty("SuccessEntitys", out var entities)
                && entities.ValueKind == JsonValueKind.Array
                && entities.GetArrayLength() > 0)
            {
                var first = entities[0];
                if (first.TryGetProperty("Id", out var idEl))
                {
                    billId = idEl.ValueKind == JsonValueKind.String ? idEl.GetString() : idEl.GetRawText();
                }

                if (first.TryGetProperty("Number", out var numEl))
                {
                    billNo = numEl.ValueKind == JsonValueKind.String ? numEl.GetString() : numEl.GetRawText();
                }
            }

            string? errors = null;
            if (status.TryGetProperty("Errors", out var errArr) && errArr.ValueKind == JsonValueKind.Array)
            {
                errors = errArr.GetRawText();
            }

            result = new KingDeeSaveOperationResult(isSuccess, billId, billNo, status.GetRawText(), errors);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool TryGetResponseStatus(JsonElement root, out JsonElement status)
    {
        if (root.TryGetProperty("Result", out var r) && r.TryGetProperty("ResponseStatus", out status))
        {
            return true;
        }

        if (root.TryGetProperty("result", out var r2) && r2.TryGetProperty("ResponseStatus", out status))
        {
            return true;
        }

        status = default;
        return false;
    }
}

public readonly record struct KingDeeSaveOperationResult(
    bool IsSuccess,
    string? BillId,
    string? BillNo,
    string? ResponseStatusJson,
    string? ErrorsJson);
