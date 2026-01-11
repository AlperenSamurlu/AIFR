using AIFR.Samples;
using Xunit;

namespace AIFR.EntityFrameworkCore.Domains;

[Collection(AIFRTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AIFREntityFrameworkCoreTestModule>
{

}
