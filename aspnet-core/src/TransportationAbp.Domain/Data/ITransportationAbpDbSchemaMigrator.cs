using System.Threading.Tasks;

namespace TransportationAbp.Data;

public interface ITransportationAbpDbSchemaMigrator
{
    Task MigrateAsync();
}
