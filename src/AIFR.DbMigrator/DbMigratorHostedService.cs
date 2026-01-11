using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AIFR.Data;
using Serilog;
using Volo.Abp;
using Volo.Abp.Data;

namespace AIFR.DbMigrator;

public class DbMigratorHostedService : IHostedService
{
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly IConfiguration _configuration;

    public DbMigratorHostedService(IHostApplicationLifetime hostApplicationLifetime, IConfiguration configuration)
    {
        _hostApplicationLifetime = hostApplicationLifetime;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using (var application = await AbpApplicationFactory.CreateAsync<AIFRDbMigratorModule>(options =>
        {
            options.Services.ReplaceConfiguration(_configuration);
            options.UseAutofac();
            options.Services.AddLogging(c => c.AddSerilog());
            options.AddDataMigrationEnvironment();
        }))
        {
            await application.InitializeAsync();

            // 1. Adım: Veritabanı migrasyonu
           /* await application
                .ServiceProvider
                .GetRequiredService<AIFRDbMigrationService>()
                .MigrateAsync();

            // 2. Adım: Bozuk görselleri temizle
            var cleaner = application.ServiceProvider.GetRequiredService<BrokenImageCleaner>();
            await cleaner.CleanAsync();

            await application.ShutdownAsync();

            _hostApplicationLifetime.StopApplication();*/
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
