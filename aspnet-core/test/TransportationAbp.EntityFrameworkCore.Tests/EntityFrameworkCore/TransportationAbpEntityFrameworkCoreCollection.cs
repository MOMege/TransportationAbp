using Xunit;

namespace TransportationAbp.EntityFrameworkCore;

[CollectionDefinition(TransportationAbpTestConsts.CollectionDefinitionName)]
public class TransportationAbpEntityFrameworkCoreCollection : ICollectionFixture<TransportationAbpEntityFrameworkCoreFixture>
{

}
