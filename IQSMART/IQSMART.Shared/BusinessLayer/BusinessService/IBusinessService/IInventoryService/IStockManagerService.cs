using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService
{
    public interface IStockManagerService
    {
        Task AddOrUpdateStockAsync(
            int itemId,
            int storeId,
            decimal qty,
            decimal unitPrice,
            string? batchNo,
            int screenCode,
            int subItemRefId,
            string refNo,
            DateTime refDate);

        Task IssueStockAsync(int itemId, int storeId, decimal issueQty, decimal unitPrice,
                                 string? batchNo, int screenCode, int? subItemRefId,
                                 string? refNo, DateTime? refDate);

        Task DeleteStockAddAsync(int addId);
        Task DeleteStockIssueAsync(int issueId);

        Task<(decimal AddQty, decimal BalQty)> GetQtyBalQtyByStockAddAsync(
                            int screenCode,
                            int storeId,
                            int itemId,
                            int subItemRefId);

        Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId);
        Task<decimal> GetStockForItemAsync(int itemId, int? storeId);

    }
}
