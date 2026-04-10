using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.MaterialReqAnalysisVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService
{
    public interface IMaterialReqAnalysisService
    {
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId);
        Task<List<MfgPo>> GetPendingPOsByCustomersAsync(List<int> custIds);
        Task<List<MRAPoItems>> GetPOItemsAsync(List<int> poIds, int? storeId = null);
        Task<List<BOMItem>> GetBOMHierarchyAsync(int assyId);
        Task<List<CompMasterVM>> GetRawMaterialsForComponentAsync(int componentItemId);
        Task<MaterialReq> AutoGenerateMaterialReqAsync(
                    string selectedFilter,
                    List<MRAPoItems> poItems,
                    List<MRAPoSubItemsVM> mraPOSubItems);
      Task<bool> IsItemROlDisplayEnabledAsync();
    }
}
