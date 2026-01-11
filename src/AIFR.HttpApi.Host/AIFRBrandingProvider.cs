using Microsoft.Extensions.Localization;
using AIFR.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AIFR;

[Dependency(ReplaceServices = true)]
public class AIFRBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AIFRResource> _localizer;

    public AIFRBrandingProvider(IStringLocalizer<AIFRResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
