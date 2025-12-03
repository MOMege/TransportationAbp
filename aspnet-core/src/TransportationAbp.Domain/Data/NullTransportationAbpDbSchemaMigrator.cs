using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TransportationAbp.Data;

/* This is used if database provider does't define
 * ITransportationAbpDbSchemaMigrator implementation.
 */
public class NullTransportationAbpDbSchemaMigrator : ITransportationAbpDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
