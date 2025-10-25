using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface IAssemblyDefService
    {
        // 🔹 Item Search Related
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchAssyAndSubAssyItemsAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchSubAssyAndItemsAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchOnlyComponentItems(string searchText);
        Task<IEnumerable<ItemVM>> SearchBOMAssinedComponentItems(string searchText);

        // 🔹 Item Fetch (the missing interface member)
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);


        // 🔹 BOM (Bill of Material) Related

        Task<List<AssmblyDef>> GetAllAsyItemsByAssyId(int assemblyId);
        Task<List<AssemblyDefVM>> GetAllAssembliesAsync();
        Task<List<AssemblyModify>> GetAllAssyModifyTrakByAssyId(int assemblyId);
        Task<AssemblyDefVM> GetAssyByAssemblyIdAsync(int assemblyId);
        Task<IEnumerable<Process>> LoadSelectedProcessAsync(int assyId);
        Task<(decimal UtilQty, decimal BalQty)> GetUtiliyQtyById(int id);
        Task<bool> IsAssyExistsInAssyDefAsync(int assyId);
        Task<List<AssemblyDefVM>> GetAssemblyDefByAssemblyIdAsync(int assemblyId);
        Task DeleteAndResequenceAsync(AssemblyDefVM assemblyDef);
        Task UpdateItemCancelAsync(AssemblyDefVM subItem);
        Task UpsertBOMAsync(bool isNew, AssemblyDefVM parentAssyVM, List<AssemblyDefVM> bomRows);
        Task<bool> IsNewBOMAsync(int assemblyId);
        Task DeleteAssemblyRelatedDataAsync(int assyId, List<AssmblyDef> allAssemblyRows);
        Task DeleteAssemblyModifyTrackRelatedDataAsync(List<AssemblyModify> assyModifyTrack);
        Task<bool> HasAnyBOMTransactionMadeAsync(int AssyId);
        Task<List<AssemblyModifyTrackVM>> GetAssemblyModifyTrackByAssyId(int assyId);
        // 🔹 Logging (optional - only if you need to call manually)
        // Task LogChangesAsync(StringBuilder changes, string action);

        // 🔹 Stock Addition from BOM (commented out in service, add only if used later)
        // Task<SCNGenVM> AddStockFromBOM(int assemblyId, List<AssemblyDefVM> bomRows);

    }
}
