using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace BioTrace.KingDee.Abp;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(AbpDomainSharedModule)
)]
public class AbpDomainModule : AbpModule
{

}
