using AIFR.Localization;
using Volo.Abp.Application.Services;

namespace AIFR;

/* Inherit your application services from this class.
 */
public abstract class AIFRAppService : ApplicationService
{
    protected AIFRAppService()
    {
        LocalizationResource = typeof(AIFRResource);
    }
}
