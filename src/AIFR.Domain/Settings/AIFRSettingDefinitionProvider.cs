using Volo.Abp.Settings;

namespace AIFR.Settings;

public class AIFRSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(AIFRSettings.MySetting1));
    }
}
