using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        //private readonly TenantDbContextFactory _dbFactory;

        public ItemRepository(
               ApplicationDbContext db,
               ILoggingService loggingService,
               CurrentUserService currentUserService)
               //TenantDbContextFactory dbFactory)
       : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            //_dbFactory = dbFactory;
        }

        public async Task<List<Item>> GetItemsByCategoryCodeAsync(int categoryCode)
        {
            try
            {
                return await _db.Item
                    .AsNoTracking()
                    .Where(i => i.CategoryCode == categoryCode)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.GetItemsByCategoryCodeAsync method");
                return new List<Item>(); // Or return null based on your use case
            }
        }

        public async Task UpdateRateByItemIdAsync(int itemId, float rate)
        {
            try
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "UPDATE Item SET Rate = {0} WHERE ItemId = {1}", rate, itemId);

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Item Rate Updation",
                    action: "Item Rate modified",
                    additionalInfo: $"ItemId:{itemId} and Rate:{rate}"
                );
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.UpdateRateByItemIdAsync method");
            }
        }


        public async Task<int> GetItemIdByCodeAsync(string itemCode)
        {
            return await _db.Item
                .Where(x => x.ItemCode == itemCode)
                .Select(x => x.ItemId)
                .FirstOrDefaultAsync();
        }

        public override async Task<Item?> GetAsync(int id)
        {
            return await _db.Item
                .Include(i => i.Category)
                .Include(i => i.RawMaterial)
                .Include(i => i.UOM)
                .FirstOrDefaultAsync(i => i.ItemId == id);
        }

        public override async Task<Item> UpdateAsync(Item obj)
        {
            try
            {
                var tracked = await _db.Item.FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
                if (tracked == null)
                    return new Item();

                var originalValues = _db.Entry(tracked).OriginalValues.Clone();

                _db.Entry(tracked).CurrentValues.SetValues(obj);

                var changes = new StringBuilder();
                foreach (var prop in _db.Entry(tracked).Properties)
                {
                    var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                    var newVal = prop.CurrentValue?.ToString() ?? "null";

                    if (oldVal != newVal)
                    {
                        changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (changes.Length == 0)
                    return tracked;

                tracked.ModifiedDate = DateTime.Now;
                tracked.ModifiedBy = obj.ModifiedBy;

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Item Master",
                    action: "Item data modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.UpdateAsync");
                return new Item();
            }
        }
        public async Task<List<ItemVM>> SearchItemsAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<ItemVM>();

            keyword = keyword.Trim();

            return await _db.Item
                .AsNoTracking()
                .Where(i => i.ItemCode.Contains(keyword) || i.ItemName.Contains(keyword))
                .OrderBy(i => i.ItemName)
                .Select(i => new ItemVM
                {
                    ItemId = i.ItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    measureUnit = i.MeasureUnit,
                    HsnCode = i.HSNCode,
                    Rate = i.Rate,
                    SACCode = i.SACCode,
                })
                .Take(50) 
                .ToListAsync();
        }

        public async Task<List<Item>> InstantSearchItemsAsync(ItemVM search)
        {
            try
            {
                _db.Database.SetCommandTimeout(60);

                IQueryable<Item> query = _db.Item
                    .AsNoTracking()
                    .Include(i => i.Category);

                if (!string.IsNullOrWhiteSpace(search.ItemCode))
                {
                    var words = search.ItemCode.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var w in words)
                        query = query.Where(i => EF.Functions.Like(i.ItemCode, $"%{w}%"));
                }

                if (!string.IsNullOrWhiteSpace(search.ItemName))
                {
                    var words = search.ItemName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var w in words)
                        query = query.Where(i => EF.Functions.Like(i.ItemName, $"%{w}%"));
                }

                if (!string.IsNullOrWhiteSpace(search.Specification))
                    query = query.Where(i => EF.Functions.Like(i.Specification, $"%{search.Specification}%"));

                if (!string.IsNullOrWhiteSpace(search.Category))
                    query = query.Where(i => EF.Functions.Like(i.Category.CategoryName, $"%{search.Category}%"));

                if (!string.IsNullOrWhiteSpace(search.measureUnit))
                    query = query.Where(i => EF.Functions.Like(i.MeasureUnit, $"%{search.measureUnit}%"));

                if (!string.IsNullOrWhiteSpace(search.HsnCode))
                    query = query.Where(i => EF.Functions.Like(i.HSNCode, $"%{search.HsnCode}%"));

                if (!string.IsNullOrWhiteSpace(search.SACCode))
                    query = query.Where(i => EF.Functions.Like(i.SACCode, $"%{search.SACCode}%"));

                if (!string.IsNullOrWhiteSpace(search.TypeOfItem))
                    query = query.Where(i => EF.Functions.Like(i.BtOtorMfg, $"%{search.TypeOfItem}%"));

                if (search.FromDate.HasValue)
                    query = query.Where(i => i.CreatedDate >= search.FromDate.Value);

                if (search.ToDate.HasValue)
                    query = query.Where(i => i.CreatedDate <= search.ToDate.Value);

                if (search.IsActive)
                    query = query.Where(i => !i.Hide);
                else
                    query = query.Where(i => i.Hide);


                return await query
                    .OrderBy(i => i.ItemName)
                    .Take(100)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.SearchItemsAsync");
                return new List<Item>();
            }
        }



        public async Task<List<ItemVM>> SearchItemsByCategoryAsync(int? categoryCode, string keyword)
        {
            if (categoryCode == null || categoryCode == 0)
                return new List<ItemVM>();

            return await _db.Item
                .Where(i => i.CategoryCode == categoryCode &&
                            (i.ItemCode.Contains(keyword) || i.ItemName.Contains(keyword)))
                .Select(i => new ItemVM
                {
                    ItemId = i.ItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    HsnCode = i.HSNCode,
                    measureUnit = i.MeasureUnit
                })
                .Take(50)
                .ToListAsync();
        }


    }
}
