using TransportationAbp.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TransportationAbp.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TransportationAbpEntityFrameworkCoreModule),
    typeof(TransportationAbpApplicationContractsModule)
    )]
public class TransportationAbpDbMigratorModule : AbpModule
{
}
