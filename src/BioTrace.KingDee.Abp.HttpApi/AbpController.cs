using BioTrace.KingDee.Abp.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BioTrace.KingDee.Abp;

public abstract class AbpController : AbpControllerBase
{
    protected AbpController()
    {
        LocalizationResource = typeof(AbpResource);
    }
}
