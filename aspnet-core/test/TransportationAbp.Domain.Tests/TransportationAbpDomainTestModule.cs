using Volo.Abp.Modularity;

namespace TransportationAbp;

[DependsOn(
    typeof(TransportationAbpDomainModule),
    typeof(TransportationAbpTestBaseModule)
)]
public class TransportationAbpDomainTestModule : AbpModule
{

}
