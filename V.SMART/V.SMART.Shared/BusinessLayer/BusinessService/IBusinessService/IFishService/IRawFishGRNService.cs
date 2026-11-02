using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IRawFishGRNService
    {
        Task<RawFishGRNVM?> GetRawFishGRNAsync(int code);

        Task<List<RawFishGRNVM>> GetAllRawFishGRNAsync();

        Task<RawFishGRNVM> CreateRawFishGRNAsync(
            RawFishGRNVM model);

        Task<RawFishGRNVM> UpdateRawFishGRNAsync(
            RawFishGRNVM model);

        Task<bool> DeleteRawFishGRNAsync(
            int code);

        Task<bool> IsDuplicateBillNoAsync(
            string billNo,
            int? excludeCode = null);

       // Task<string> GenerateGRNNoAsync();


        Task<List<VendorCategoryVM>> GetAllSupplierCategoriesAsync();
       
        Task<List<RawFishGRN>> GetCheckUsersAsync();

        Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(int vendorCategoryCode);


        Task<List<UnitAndTankLinkVM>> GetPlantCodesAsync();

        Task<string> GenerateRawFishGRNNoAsync();

        
        Task<List<RawFishGRN>> GetVerifyUsersAsync();

        Task<List<RawFishGRN>> GetVechicleAsync();

        

        Task<List<RawFishGRNVM>> GetAllAsync();


        //list


        Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode);

        Task<bool> IsDocumentUploaded(int invId);


        Task<int> GetScreenCodeByScreenNameAsync(string screenName);


        Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode);


        Task<(List<RawFishGRNVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);




    }
}
