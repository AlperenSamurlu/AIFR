using Xunit;

namespace AIFR.EntityFrameworkCore;

[CollectionDefinition(AIFRTestConsts.CollectionDefinitionName)]
public class AIFREntityFrameworkCoreCollection : ICollectionFixture<AIFREntityFrameworkCoreFixture>
{

}
