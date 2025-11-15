using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IItemRepository : IRepository<Item>
    {
        Task<List<Item>> GetItemsByCategoryCodeAsync(int categoryCode);
        Task<int> GetItemIdByCodeAsync(string itemCode);
        Task UpdateRateByItemIdAsync(int itemId, float rate);
        Task<List<ItemVM>> SearchItemsAsync(string keyword);
        Task<List<Item>> InstantSearchItemsAsync(ItemVM search);

        Task<List<ItemVM>> SearchItemsByCategoryAsync(int? categoryCode, string keyword);
    }
}
