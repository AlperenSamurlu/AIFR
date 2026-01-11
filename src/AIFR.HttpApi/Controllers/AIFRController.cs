using AIFR.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AIFR.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AIFRController : AbpControllerBase
{
    protected AIFRController()
    {
        LocalizationResource = typeof(AIFRResource);
    }
}
