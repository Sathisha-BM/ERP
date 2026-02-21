using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.InventoryViewModel;
using IQSMART.Shared.ViewModels.PlanningViewModel.AssyReqAnalysisVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService
{
    public interface IAssemblyRequirementService
    {
        Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId);
        Task<List<ItemVM>> GetAllItemsByCategoryCode(int Id);

        Task<List<AssemblyDefVM>> GetAllAssemblyItemsAsync();

        Task<List<AssemblyDefVM>> GetAssemblyByItemIdAsync(int itemID);

        List<TreeNode> BuildBomTree(int parentAssemblyId, List<AssemblyDefVM> rows, int level = 1);

        Task<Dictionary<int, decimal>> GetItemRatesByItemIdsAsync(List<int> itemIds);
    }
}
