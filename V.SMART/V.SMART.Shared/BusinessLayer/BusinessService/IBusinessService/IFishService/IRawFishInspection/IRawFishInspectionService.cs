using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService.IRawFishInspection
{
    public interface IRawFishInspectionService
    {
        Task<VendorVM?> GetVendorByIdAsync(int VendorCode);

        Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText);

        Task<List<RawFishGRNAllocationVM>> GetGrnsBySupplier(int SupplierId);

        Task<string> GetInspectionNumberAsync(string suffix);

        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);

        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(int vendorCategoryCode);

        Task<List<VendorCategoryVM>> GetAllSupplierCategoriesAsync();

        Task<RawFishInspectioVm> UpsertINspectionAsync(RawFishInspectioVm fishscnVM, int screenCode);

        Task<RawFishInspectioVm> GetInspectionByIdAsync(int inspectionId);

        Task<(List<RawFishInspectioVm> Inspections, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<bool> DeleteFishInspectionByIdAsync(int InspectionId, int screenCode);

        Task<List<RawFishInspection>> GetCheckUsersAsync();

        Task<List<RawFishInspection>> GetVerifyUsersAsync();
    }
}
