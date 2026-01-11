using Volo.Abp.Modularity;

namespace AIFR;

/* Inherit from this class for your domain layer tests. */
public abstract class AIFRDomainTestBase<TStartupModule> : AIFRTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
