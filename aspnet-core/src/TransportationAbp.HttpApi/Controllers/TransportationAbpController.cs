using TransportationAbp.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TransportationAbp.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TransportationAbpController : AbpControllerBase
{
    protected TransportationAbpController()
    {
        LocalizationResource = typeof(TransportationAbpResource);
    }
}
