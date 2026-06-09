using BioTrace.KingDee.Abp.KingDee.Models.Pur;
using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp.KingDee.Forms;

public interface IKingDeePurchaseOrderAppService : IApplicationService
{
    Task<string> SaveAsync(PurPurchaseOrderSaveModel model, bool isVerifyBaseData = true);
}
