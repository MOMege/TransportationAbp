using Microsoft.Extensions.Localization;
using TransportationAbp.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace TransportationAbp;

[Dependency(ReplaceServices = true)]
public class TransportationAbpBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TransportationAbpResource> _localizer;

    public TransportationAbpBrandingProvider(IStringLocalizer<TransportationAbpResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
