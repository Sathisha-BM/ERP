using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IRawFishGRNAllocationService
    {

        Task<List<VendorCategoryVM>> GetAllSupplierCategoriesAsync();

        Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(int vendorCategoryCode);

        Task<List<UnitAndTankLinkVM>> GetPlantCodesAsync();

        Task<List<RawFishGRNAllocation>> GetVerifyUsersAsync();

        Task<List<string>> GetVechicleAsync();

        Task<PurchaseRowFishInvoice?> GetLastInvAsync(int VendorCode);



        Task<List<RawFishGRNAllocation>> GetCheckUsersAsync();

        Task<RawFishGRNAllocationVM?> GetRawFishGRNAsync(int code);


        Task<string> GenerateRawFishGRNNoAsync();

        Task<List<RawFishGRNAllocationVM>> GetAllRawFishGRNAsync();

        Task<bool> DeleteRawFishGRN(
        int code);

        

        Task<List<RawFishGRNAllocationVM>> GetAllAsync();

        Task<List<UnitAndTankLinkVM>> GetTanksByPlantAsync(string plant);

        Task<RawFishGRNAllocationVM> CreateRawFishGRNAsync(
    RawFishGRNAllocationVM model);

        Task<RawFishGRNAllocationVM> UpdateRawFishGRNAsync(
            RawFishGRNAllocationVM model);


        //Task<string> GenerateRawFishLotNoAsync();


        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText, int? custId = null);


        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        Task<List<RawFishGRNVM>> GetVendorGrns(int supplierid);

        Task<RawFishGRNAllocationVM?> GetRawFishGRNByIdAsync(int grnCode);



        //list


        Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode);

        Task<bool> IsDocumentUploaded(int invId);


        Task<int> GetScreenCodeByScreenNameAsync(string screenName);


        Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode);


        Task<(List<RawFishGRNAllocationVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<List<RawFishGRNVM>> GetPendingGRNsAsync();

        
    }
}

