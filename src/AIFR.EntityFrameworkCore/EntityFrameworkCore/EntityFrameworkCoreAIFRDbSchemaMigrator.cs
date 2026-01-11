using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AIFR.Data;
using Volo.Abp.DependencyInjection;

namespace AIFR.EntityFrameworkCore;

public class EntityFrameworkCoreAIFRDbSchemaMigrator
    : IAIFRDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreAIFRDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the AIFRDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<AIFRDbContext>()
            .Database
            .MigrateAsync();
    }
}
