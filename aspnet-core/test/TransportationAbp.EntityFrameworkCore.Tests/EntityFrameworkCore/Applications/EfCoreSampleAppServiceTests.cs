using TransportationAbp.Samples;
using Xunit;

namespace TransportationAbp.EntityFrameworkCore.Applications;

[Collection(TransportationAbpTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TransportationAbpEntityFrameworkCoreTestModule>
{

}
