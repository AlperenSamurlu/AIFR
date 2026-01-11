using Volo.Abp.Modularity;

namespace AIFR;

public abstract class AIFRApplicationTestBase<TStartupModule> : AIFRTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
