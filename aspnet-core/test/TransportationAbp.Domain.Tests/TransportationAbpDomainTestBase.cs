using Volo.Abp.Modularity;

namespace TransportationAbp;

/* Inherit from this class for your domain layer tests. */
public abstract class TransportationAbpDomainTestBase<TStartupModule> : TransportationAbpTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
