using Xunit;

namespace BioTrace.KingDee.Abp.Fixtures;

[CollectionDefinition(Name)]
public class IntegrationTestCollection : ICollectionFixture<KingDeeAbpWebApplicationFactory>
{
    public const string Name = "HostIntegration";
}
