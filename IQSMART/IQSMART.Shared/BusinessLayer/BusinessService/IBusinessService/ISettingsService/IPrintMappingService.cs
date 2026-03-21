using IQSMART.Shared.Data.GeneralSettingsMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISettingsService
{
    public interface IPrintMappingService
    {
        Task<List<PrintingMap>> GetAllScreenPrintMapAsync();
        Task SavePrintingMapsAsync(IEnumerable<PrintingMap> PrintingMaps);

    }
}
