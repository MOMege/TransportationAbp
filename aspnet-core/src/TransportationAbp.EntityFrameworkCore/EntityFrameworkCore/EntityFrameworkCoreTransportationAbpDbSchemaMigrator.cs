using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TransportationAbp.Data;
using Volo.Abp.DependencyInjection;

namespace TransportationAbp.EntityFrameworkCore;

public class EntityFrameworkCoreTransportationAbpDbSchemaMigrator
    : ITransportationAbpDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreTransportationAbpDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the TransportationAbpDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<TransportationAbpDbContext>()
            .Database
            .MigrateAsync();
    }
}
