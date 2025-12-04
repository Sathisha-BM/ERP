using IQSMART.Shared.Data.GeneralSettingsMaster;
using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISettingsService
{
    public interface IStoreMappingService
    {
        Task<IEnumerable<Store>> GetAllStoreIssueAsync();
        Task<IEnumerable<Store>> GetAllActiveStoresAsync();
        Task<List<StoreMap>> GetAllScreenStoreMapAsync();
        Task SaveScreenStoreMapsAsync(IEnumerable<StoreMap> storeMaps);
    }
}
