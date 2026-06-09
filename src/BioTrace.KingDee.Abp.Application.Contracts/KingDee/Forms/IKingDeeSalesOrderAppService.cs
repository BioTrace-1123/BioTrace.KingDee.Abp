using BioTrace.KingDee.Abp.KingDee.Models;
using BioTrace.KingDee.Abp.KingDee.Models.Sal;
using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

public interface IKingDeeSalesOrderAppService : IApplicationService
{
    Task<string> CreateAsync(SalSaleOrderSaveModel model, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false);

    Task<string> BatchCreateAsync(IEnumerable<SalSaleOrderSaveModel> models, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false);

    Task<string> UpdateAsync(SalSaleOrderSaveModel model, string[] needUpdateFields, bool isVerifyBaseData = true);

    Task<string> GetAsync(string orderNumber);

    Task<string> SubmitAsync(params string[] orderNumbers);

    Task<string> AuditAsync(params string[] orderNumbers);

    Task<string> UnAuditAsync(params string[] orderNumbers);

    Task<string> DeleteAsync(params string[] orderNumbers);

    Task<string> PushToOutboundAsync(params string[] orderNumbers);

    Task<string> PushToReturnNoticeAsync(string[] returnSaleOrderBillNumbers, string? targetBillTypeId = null, string? ruleId = null);

    Task<string> CreateWithOptionsAsync(SalSaleOrderSaveModel model, KingDeeSaveOptions options);
}
