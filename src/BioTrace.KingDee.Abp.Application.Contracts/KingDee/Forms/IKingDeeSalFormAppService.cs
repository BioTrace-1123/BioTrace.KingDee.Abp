using BioTrace.KingDee.Abp.KingDee.Models;
using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

public interface IKingDeeSalFormAppService : IApplicationService
{
    Task<string> SaveAsync(object model, bool isVerifyBaseData = true, bool isAutoSubmitAndAudit = false);

    Task<string> SaveWithOptionsAsync(object model, KingDeeSaveOptions options);

    Task<string> GetAsync(string billNumber);

    Task<string> SubmitAsync(params string[] billNumbers);

    Task<string> AuditAsync(params string[] billNumbers);

    Task<string> UnAuditAsync(params string[] billNumbers);

    Task<string> DeleteAsync(params string[] billNumbers);

    Task<string> PushAsync(string targetFormId, string ruleId, params string[] sourceBillNumbers);
}
