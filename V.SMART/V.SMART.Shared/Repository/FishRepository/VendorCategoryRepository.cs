using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using Microsoft.EntityFrameworkCore;
using V.SMART.Shared.Services;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Repository.IRepository.IFishRepository;

namespace V.SMART.Shared.Repository.FishRepository
{
    public class VendorCategoryRepository : Repository<VendorCategory>, IVendorCategoryRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public VendorCategoryRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<List<VendorCategory>> GetByNameFilterAsync(string name)
        {
            return await _db.VendorCategory
                .Where(c => c.VendorCategoryName.Contains(name))
                .ToListAsync();
        }

        public async Task<List<VendorCategory>> GetUsedCategoriesAsync()
        {
            try
            {
                var result = await (from i in _db.Vendor
                                    join c in _db.VendorCategory on i.VendorCategoryCode equals c.VendorCategoryCode
                                    select new VendorCategory
                                    {
                                        VendorCategoryCode = c.VendorCategoryCode,
                                        VendorCategoryName = c.VendorCategoryName
                                    }).Distinct().ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository GetUsedCategoriesAsync()");
                return new List<VendorCategory>();
            }
        }

    }
}
