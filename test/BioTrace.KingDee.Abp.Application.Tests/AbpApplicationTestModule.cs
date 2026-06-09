using Volo.Abp.Modularity;

namespace BioTrace.KingDee.Abp;

[DependsOn(
    typeof(AbpApplicationModule),
    typeof(AbpDomainTestModule)
    )]
public class AbpApplicationTestModule : AbpModule
{

}
