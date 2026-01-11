using Volo.Abp.Modularity;

namespace AIFR;

[DependsOn(
    typeof(AIFRDomainModule),
    typeof(AIFRTestBaseModule)
)]
public class AIFRDomainTestModule : AbpModule
{

}
