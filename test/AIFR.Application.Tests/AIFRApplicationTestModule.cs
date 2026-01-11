using Volo.Abp.Modularity;

namespace AIFR;

[DependsOn(
    typeof(AIFRApplicationModule),
    typeof(AIFRDomainTestModule)
)]
public class AIFRApplicationTestModule : AbpModule
{

}
