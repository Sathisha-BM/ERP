using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface IItemService
    {
        Task<(bool CanDelete, string Message)> CanDeleteItemAsync(int itemId);
        Task<List<Item>> InstantSearchItemsAsync(ItemVM search);
        Task DeleteItemAsync(int itemId);
        Task<(List<Item> Items, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize, string searchTerm);

    }

}
