using IQSMART.Shared.Data.Inventory_Stock_.ToolCrib;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.ToolCribViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService
{
    public interface IToolCribReturnService
    {

        Task<(decimal AddQty, decimal BalQty)> GetQtyBalQtyByStockAddAsync(
                        int screenCode,
                        int storeId,
                        int itemId,
                        int subItemRefId);

        Task<(bool CanDelete, string Message)> CanDeleteToolCribReturnAsync(int tcReturnId, int screenCode);
        Task<(List<ToolCribReturnVM> toolCribReturnVMs, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize);
        Task<bool> DeleteToolCribReturnByDcIdAsync(int tcReturnId, int screenCode);
        Task<decimal> GetTCIssueItemBalQtyFromTCIssueSubId(int tcIssueSubId);
        Task<int> GetPendingIssueCountAsync();
        Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName);
        Task<int> GetScreenCodeByScreenNameAsync(string screenName);
        Task<int> GetPendingToolCribIssueCountAsync(int tcId);
        Task<ToolCribReturnVM?> GetToolCribReturnByDcIdAsync(int dcId);
        Task<IEnumerable<ToolCribReturnVM>> GetAllToolCribReturnAsync();
        Task<ToolCribReturn?> GetLastToolCribReturnAsync(int dcId);
        Task<ToolCribReturnVM> UpsertToolCribReturnAsync(ToolCribReturnVM tcReturnVM, int screenCode);
        Task DeleteAndResequenceAsync(ToolCribReturnSubVM subitem, ToolCribReturnVM tcrVM, int screenCode);
        Task<List<ToolCribReturnSubVM>> GetToolCribReturnSubByDcIdAsync(int dcId);
        Task<List<Dictionary<string, object>>> GetToolCribIssueDetailsByTCId(int tcId);

        Task<string> GetToolCribReturnNumberAsync(string suffix);
        Task<decimal> GetToolCribIssueItemBalQtyFromTCSubId(int dcSubId);
        Task<List<ToolCribReturnSubVM>> GetDistinctRefToolCribIssuesByDcIdAsync(int dcId);

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<bool> IsDuplicateToolCribReturnAsync(string dcNo, string suffix, int? currentDcId = null);
        Task<bool> GetAutoGenerateToolCribReturnFlagAsync();
        Task<IEnumerable<ToolCribReturnVM>> GetAllToolCribReturnDetailsAsync();

        Task<ToolCribReturnSubVM?> GetTCReturnSubItemDetailByTCReturnSubIdAsync(int tcReturnSubId);

        //Task<ToolCribReturn?> GetLastToolCribReturnAsync(int userId);
        //Task<ToolCribReturnSubVM?> GetToolCribReturnSubItemDetailByDcSubIdAsync(int DcSubId);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<Companydetails?> GetCompanyDetailsAsync();
        Task<IEnumerable<Store>> GetAllReturnStoresAsync();
        // Task<string> GetDcNumberAsync(string suffix);
        Task<IEnumerable<ToolCribIssue>> GetAllToolCribIssueNosAsync();

        Task<List<Dictionary<string, object>>> GetAllOpenToolCribIssuesAsync();
        Task<List<ToolCribIssueSub>> GetToolCribIssueSubByTCIdAsync(int tcId);
    }

}
