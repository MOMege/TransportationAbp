using Volo.Abp.Settings;

namespace TransportationAbp.Settings;

public class TransportationAbpSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TransportationAbpSettings.MySetting1));
    }
}
