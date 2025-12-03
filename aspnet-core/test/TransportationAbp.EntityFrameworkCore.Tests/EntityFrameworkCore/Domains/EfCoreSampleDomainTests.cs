using TransportationAbp.Samples;
using Xunit;

namespace TransportationAbp.EntityFrameworkCore.Domains;

[Collection(TransportationAbpTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TransportationAbpEntityFrameworkCoreTestModule>
{

}
