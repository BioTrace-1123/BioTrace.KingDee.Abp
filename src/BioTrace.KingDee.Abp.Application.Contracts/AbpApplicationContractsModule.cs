using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace BioTrace.KingDee.Abp;

[DependsOn(
    typeof(AbpDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class AbpApplicationContractsModule : AbpModule
{

}
