using BioTrace.KingDee.Abp.KingDee.Models;
using BioTrace.KingDee.Abp.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

[Authorize(AbpKingDeePermissions.Api.Query)]
public class KingDeeBillQueryAssistAppService : KingDeeFormAppServiceBase, IKingDeeBillQueryAssistAppService
{
    public KingDeeBillQueryAssistAppService(IKingDeeApiClientFactory clientFactory)
        : base(clientFactory)
    {
    }

    public virtual async Task<string> QueryCustomersByUseOrgIdAsync(long useOrgId, int topRowCount = 10000, int startRow = 0)
    {
        const string formId = "BD_Customer";
        var client = await GetClientAsync();
        return await client.ExecuteBillQueryAsync(new KingDeeBillQueryRequest
        {
            FormId = formId,
            FieldKeys = "FName,FNumber",
            FilterString = $"FUSEORGID = {useOrgId}",
            OrderString = "FNumber",
            TopRowCount = topRowCount,
            StartRow = startRow
        });
    }

    public virtual async Task<string> QuerySaleOrderExistsByDateAndCustomerAsync(long saleOrgId, string billDate, string customerNumber)
    {
        if (string.IsNullOrWhiteSpace(billDate))
        {
            throw new ArgumentException("单据日期不能为空", nameof(billDate));
        }

        if (string.IsNullOrWhiteSpace(customerNumber))
        {
            throw new ArgumentException("客户编码不能为空", nameof(customerNumber));
        }

        var filter =
            $"FSaleOrgId = {saleOrgId} AND FDate = '{EscapeFilter(billDate)}' AND FCustId.FNumber = '{EscapeFilter(customerNumber)}'";
        var client = await GetClientAsync();
        return await client.ExecuteBillQueryAsync(new KingDeeBillQueryRequest
        {
            FormId = KingDeeSalFormIds.SaleOrder,
            FieldKeys = "FID,FBillNo",
            FilterString = filter,
            OrderString = "FBillNo",
            TopRowCount = 1,
            StartRow = 0
        });
    }

    public virtual async Task<string> QueryStockRowByNumberAsync(string stockNumber)
    {
        if (string.IsNullOrWhiteSpace(stockNumber))
        {
            throw new ArgumentException("仓库编码不能为空", nameof(stockNumber));
        }

        var filter = $"FNumber = '{EscapeFilter(stockNumber)}'";
        var client = await GetClientAsync();
        return await client.ExecuteBillQueryAsync(new KingDeeBillQueryRequest
        {
            FormId = "BD_STOCK",
            FieldKeys = "FNumber,F_UNW_SHRSZSF,F_UNW_SHRSZCS,F_UNW_SHRSZDQ",
            FilterString = filter,
            OrderString = "FNumber",
            TopRowCount = 1,
            StartRow = 0
        });
    }

    protected virtual string EscapeFilter(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
