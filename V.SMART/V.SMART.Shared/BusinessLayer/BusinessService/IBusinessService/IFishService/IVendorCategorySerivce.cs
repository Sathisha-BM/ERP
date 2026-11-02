using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IVendorCategorySerivce
    {

        Task<(List<VendorCategoryVM> vendorCategories, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<VendorCategoryVM?> GetCategoryAsync(int categoryCode);
        Task<bool> IsDuplicateCategoryNameAsync(string categoryName, int? categoryCode = null);
        Task<VendorCategoryVM> CreateCategoryAsync(VendorCategoryVM category);
        Task<VendorCategoryVM> UpdateCategoryAsync(VendorCategoryVM category);
        //Task<IQueryable<Category>> GetAllCategoriesAsync(string? keyword = null);
        Task<bool> DeleteCategoryAsync(int categoryCode);
        Task<(bool CanDelete, string Message)> CanDeleteCategoryAsync(int categoryId);
    }
}
