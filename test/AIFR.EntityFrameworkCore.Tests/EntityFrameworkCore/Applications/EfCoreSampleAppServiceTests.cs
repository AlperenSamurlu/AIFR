using AIFR.Samples;
using Xunit;

namespace AIFR.EntityFrameworkCore.Applications;

[Collection(AIFRTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AIFREntityFrameworkCoreTestModule>
{

}
