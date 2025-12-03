using Volo.Abp.Modularity;

namespace TransportationAbp;

public abstract class TransportationAbpApplicationTestBase<TStartupModule> : TransportationAbpTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
