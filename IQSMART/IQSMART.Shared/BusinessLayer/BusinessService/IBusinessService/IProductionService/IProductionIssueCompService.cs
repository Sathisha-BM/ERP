using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProuctionCompViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService
{
    public interface IProductionIssueCompService
    {
        Task<CustomerVM?> GetCustomerByIdAsync(int CustId);
        Task<List<Store>> GetAllActiveStoresAsync();
        Task<List<VendorContact>> GetContactPersonsVendorAsync(int Vendorcode);
        Task<List<VendorInDirect>> GetConsigneeAddressesVendorAsync(int VendorCode);
        Task<IEnumerable<CustomerVM>> SearchCustomers(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetDecimalPlacesAsync();
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<int> GetScreenCodeByScreenNameAsync(string screenName);
        Task<Companydetails> GetCompanyDetailsAsync();
        Task<List<Store>> GetAllAddStoresAsync();
        Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName);
        Task<(List<ProductionIssueCompVM> dcout, int totalCount)> GetPagedDcSubConOutAsync(int pageNumber, int pageSize, string search);
        Task<ProductionIssueCompVM> GetDcSubConByIdAsync(int DcId);
        Task<List<ProductionIssueCompSubVM>> GetDcSubConByDcidAsync(int Dcid);
        Task<ProductionIssueCompVM> UpsertDcSubConAsync(ProductionIssueCompVM purchgrn, int screenCode);
        Task DeleteAndResequenceAsync(ProductionIssueCompSubVM subitem, ProductionIssueCompVM dcVM);
        Task<decimal> GetStockForItemsAsync(int itemId, int storeId);

        Task<List<Machine>> GetAllActiveMachinesAsync();

        /////////////

        Task<ProductionIssueCompSubVM?> GetProductionIssueSubItemDetailByIssueSubIdAsync(int issueSubId);
        Task<decimal> GetRcItemBalQtyFromRcSubId(int rcSubId);
        Task<ProductionIssueCompSubVM?> GetSubItemDetailByIssueIdAsync(int issueSubId);
        Task<ProductionIssueCompVM?> GetProductionByIssueIdAsync(int issueId);
        Task<bool> DeleteProdCompIssueByIssueIdAsync(int issueId, int screenCode);
        Task<(List<ProductionIssueCompVM> issueCompVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
                    Dictionary<string, object>? filters);
        Task<ProductionIssueCompVM> UpsertProdIssueComp(ProductionIssueCompVM issueVM, int screenCode);
        Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId, int? storeId);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int? custId);
        Task<List<AssemblyDefVM>> GetAssemblyItemsAsync(int assemblyId);
        Task<int> GetPendingRcCountAsync();
        Task<string> GetMaterialIssueNumberAsync(string suffix);
        Task<List<Dictionary<string, object>>> GetAllOpenRcAsync(int storeId);
        Task<int> GetPendingPoCountAsync(int VendorCode);
        Task<decimal> GetPoItemBalQtyFromPoSubId(int poSubId);
        Task<bool> IsOpenPoAsync(int poSubId);
        Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode);
        Task<(bool CanDelete, string Message)> ToCheck_Stock_Qty_Issued(int GRNId, int screenCode, string refNo);

    }
}
