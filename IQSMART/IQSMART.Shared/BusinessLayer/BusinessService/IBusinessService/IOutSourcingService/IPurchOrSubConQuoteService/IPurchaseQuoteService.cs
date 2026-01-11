using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.PurchaseAndSubcontract.Purchase_Quote;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.PurchAndSubConViewModel.Purch_QuotationVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPurchaseService
{
    public interface IPurchaseQuoteService
    {

        // 🔹 Vendor + Item data reused from Common Service
        Task<List<VendorVM>> GetVendorAsync(int? VendorCode = null);
        Task<VendorVM?> GetVendorByIdAsync(int vendorCode);
        Task<IEnumerable<VendorVM>> SearchVendorAsync(string searchText);

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<List<TermsAndConditions>> GetTermsAsync();
        Task<List<Currency>> GetCurrenciesAsync();
        Task<Currency?> GetCurrencyByIdAsync(int currId);

        Task<decimal?> GetLatestCurrencyValueAsync(int currId);
        Task<int> GetDecimalPlacesAsync();

        Task<List<VendorContact>> GetVenorContactPersonsAsync(int VenoderCode);
        Task<List<VendorInDirect>> GetConsigneeAddressesAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<Companydetails?> GetCompanyDetailsAsync();

        // 🔹 Quotation-specific logic
        Task<int> GetPendingEnquiryCountAsync(int vendorCode);
        Task<PurchaseQuoteVM> GetQuotationByQuoteIdAsync(int quoteId);
        Task<IEnumerable<PurchaseQuoteVM>> GetAllQuoteAsync();
        Task<PurchaseQuote?> GetLastQuoteAsync(int VendorCode);
        Task<bool> IsDuplicateQuoteAsync(string quoteNo, string suffix, int VendorCode, int? quotId = null);
        Task<PurchaseQuoteVM> UpsertQuoteAsync(PurchaseQuoteVM quoteVM, string topic);
        Task DeleteAndResequenceAsync(PurchaseQuoteSubVM subitem, PurchaseQuoteVM quote);
        Task<List<PurchaseQuoteSubVM>> GetQuoteSubByQuoteIdAsync(int quoteId);

        Task<List<Dictionary<string, object>>> GetEnquiryDetailsByVendorCode(int VendorCode);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int VendorCode);
        Task<string> GetQuotationNumberAsync(string suffix);
        Task<bool> DeleteQuotationByQuoteIdAsync(int QuoteId);
        Task<decimal> GetEnquiryItemBalQtyFromEnqSubId(int enqSubId,int vendorCode);
        Task<PurchaseQuoteSubVM?> GetQuoteSubItemDetailByQuoteSubIdAsync(int quoteSubId);
        Task<List<PurchaseQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId);
        Task UpdatedCancelStatusAndAddOrRevertQty(PurchaseQuoteVM quoteVM, string topic);
        Task UpdateItemCancelAndAddorRevertAsync(PurchaseQuoteSubVM subItem, int QuoteId, int VendorCode);
        Task<(bool CanDelete, string Message)> CanDeletePurchaseQuote(int QuoteId);
        Task<(bool CanDelete, string Message)> CanRemoveQuoteAsync(int QuoteId, int QuoteSubId);
        Task<PurchaseQuote> UpsertPurchaseQuoteShortCloseAsync(PurchaseQuoteVM PurchQuote);

        Task<(List<PurchaseQuoteVM> purchaseQuotes, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
    }
}
