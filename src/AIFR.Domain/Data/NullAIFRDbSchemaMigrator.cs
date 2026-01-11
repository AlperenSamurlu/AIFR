using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AIFR.Data;

/* This is used if database provider does't define
 * IAIFRDbSchemaMigrator implementation.
 */
public class NullAIFRDbSchemaMigrator : IAIFRDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
