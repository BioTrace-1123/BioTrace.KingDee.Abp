using BioTrace.KingDee.Abp.Localization;
using Volo.Abp.Application.Services;

namespace BioTrace.KingDee.Abp;

public abstract class AbpAppService : ApplicationService
{
    protected AbpAppService()
    {
        LocalizationResource = typeof(AbpResource);
        ObjectMapperContext = typeof(AbpApplicationModule);
    }
}
