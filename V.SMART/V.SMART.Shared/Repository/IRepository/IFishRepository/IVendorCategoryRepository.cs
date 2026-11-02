using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;

namespace V.SMART.Shared.Repository.IRepository.IFishRepository
{
    public interface IVendorCategoryRepository : IRepository<VendorCategory>
    {
        Task<List<VendorCategory>> GetByNameFilterAsync(string name);
        Task<List<VendorCategory>> GetUsedCategoriesAsync();
    }
    
}
