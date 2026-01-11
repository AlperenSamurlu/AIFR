using AIFR.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AIFR.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AIFREntityFrameworkCoreModule),
    typeof(AIFRApplicationContractsModule)
)]
public class AIFRDbMigratorModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClient();
        context.Services.AddTransient<BrokenImageCleaner>();


    }
}
