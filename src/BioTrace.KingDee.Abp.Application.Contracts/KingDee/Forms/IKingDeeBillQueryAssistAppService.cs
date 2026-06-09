using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

public interface IKingDeeBillQueryAssistAppService : IApplicationService
{
    Task<string> QueryCustomersByUseOrgIdAsync(long useOrgId, int topRowCount = 10000, int startRow = 0);

    Task<string> QuerySaleOrderExistsByDateAndCustomerAsync(long saleOrgId, string billDate, string customerNumber);

    Task<string> QueryStockRowByNumberAsync(string stockNumber);
}
