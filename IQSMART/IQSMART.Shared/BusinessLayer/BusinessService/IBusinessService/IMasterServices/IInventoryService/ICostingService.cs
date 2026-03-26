using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel;
using IQSMART.Shared.ViewModels.MasterViewModel.InventoryViewModel;
using IQSMART.Shared.ViewModels.ProductionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface ICostingService
    {
        
        Task<List<AssemblyDefVM>> GetAssemblyDefByAssemblyIdAsync(int assemblyId);
        Task UpdateBOMOnlyAsync(AssemblyDefVM parentAssyVM, List<AssemblyDefVM> bomRows,List<AssemblyChargeVM> chargeVMs);

        Task<List<AssemblyChargeVM>> GetAssemblyChargesByAssemblyIdAsync(int assemblyId);
        Task<List<AssemblyDefVM>> GetAssemblyModifyTrackByAssyId(int assyId);

        Task<bool> IsAdditionalChargesEnabledAsync();

        Task<bool> IsLabourChargesDisplayEnabledAsync();

        Task<bool> IsLabourMaterialValidateEnabledAsync();
        Task<Dictionary<int, decimal>> GetBulkLabourCostsAsync(List<int> itemIds);

    }
}
