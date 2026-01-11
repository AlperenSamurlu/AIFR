using System.Threading.Tasks;

namespace AIFR.Data;

public interface IAIFRDbSchemaMigrator
{
    Task MigrateAsync();
}
