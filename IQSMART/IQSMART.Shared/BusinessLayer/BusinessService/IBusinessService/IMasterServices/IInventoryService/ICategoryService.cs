using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface ICategoryService
    {
        Task<(List<Category> Categories, int TotalCount)>
            SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
            Dictionary<string, object>? filters);
        Task<Category?> GetCategoryAsync(int categoryCode);
        Task<bool> IsDuplicateCategoryNameAsync(string categoryName, int? categoryCode = null);
        Task<Category> CreateCategoryAsync(Category category);
        Task<Category> UpdateCategoryAsync(Category category);
        Task<IEnumerable<Category>> GetAllCategoriesAsync(string? keyword = null);
        Task<bool> DeleteCategoryAsync(int categoryCode);
    }
}
