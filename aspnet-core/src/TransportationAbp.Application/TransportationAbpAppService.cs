using System;
using System.Collections.Generic;
using System.Text;
using TransportationAbp.Localization;
using Volo.Abp.Application.Services;

namespace TransportationAbp;

/* Inherit your application services from this class.
 */
public abstract class TransportationAbpAppService : ApplicationService
{
    protected TransportationAbpAppService()
    {
        LocalizationResource = typeof(TransportationAbpResource);
    }
}
