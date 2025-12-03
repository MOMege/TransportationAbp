using Volo.Abp.Modularity;

namespace TransportationAbp;

[DependsOn(
    typeof(TransportationAbpApplicationModule),
    typeof(TransportationAbpDomainTestModule)
)]
public class TransportationAbpApplicationTestModule : AbpModule
{

}
