using FastReport.Barcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Data.Master.Accounts;
using V.SMART.Shared.Data.Master.Company_Module;
using V.SMART.Shared.Data.Master.General_Module;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.OutSourcingViewModel.PurchaseInvoiceVM;
using V.SMART.Shared.ViewModels.ReportViewModel.PurchaseStatusVM;
using Currency = V.SMART.Shared.Data.Master.Accounts.Currency;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IPurchaseRowFishInvoiceService
    {

        //🔹 Screen
        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        //🔹 Vendor
        Task<VendorVM?> GetVendorByIdAsync(int VendorCode);

        Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText);

        Task<List<VendorContact>> GetContactPersonsVendorAsync(int Vendorcode);

        Task<List<VendorInDirect>> GetConsigneeAddressesAsync(int VendorCode);

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        // 🔹 Correspond 
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);

        Task<List<Currency>> GetCurrenciesAsync();

        // 🔹 Decimal places
        Task<int> GetDecimalPlacesAsync();

        Task<Currency?> GetCurrencyByIdAsync(int currId);

        Task<decimal?> GetLatestCurrencyValueAsync(int currId);

        Task<Companydetails?> GetCompanyDetailsAsync();

       


        Task<List<VendorCategoryVM>> GetAllSupplierCategoriesAsync();

        Task<List<PurchaseRowFishInvoice>> GetCheckUsersAsync();


        Task<List<PurchaseRowFishInvoice>> GetVerifyUsersAsync();




        #region Invoice Operation

        Task<RawFishGRNAllocationSubVM> GetSCNQtyDetailsFromSCNSubId(int SCNSubId);
        Task<List<Dictionary<string, object>>> GetSCNDetailsByVendorCode(int VendorCode);
        Task<(bool CanDelete, string Message)> CanDeletePurchaseInvAsync(int invId);
        Task<bool> IsInvTransactionsMatchedAsync(int invId, PurchaseRowFishInvoiceVM invoiceVMs);
        Task<List<PurchaseRowFishInvoiceSub>> GetInvSubByInvIdAsync(int InvId);
        Task ValidatePurchaseSCNBalanceBeforeRevertAsync(PurchaseRowFishInvoiceSub sub);
        Task LoadPOHeaderToInvoiceAsync(PurchaseRowFishInvoiceVM vm, int poId);
        Task<List<int>> GetPOIdsByPOSubIdsAsync(List<int> poSubIds);
        Task<bool> IsInvoiceExistsForVendorAsync(int vendorCode);
        Task LoadPreviousInvoiceHeaderAsync(PurchaseRowFishInvoiceVM vm);
        Task<(List<PurchaseRowFishInvoiceVM> invs, int totalCount)> GetPagedInvoiceAsync(int pageNumber, int pageSize, string search);

        Task<PurchaseRowFishInvoice?> GetLastInvAsync(int VendorCode);

        Task UpsertPurchaseInvShortCloseAsync(PurchaseRowFishInvoiceVM purchaseInvoiceVM);
        Task<PurchaseRowFishInvoiceVM> GetPurchaseInvoiceByIdAsync(int InvId);
        Task<bool> DeletePurchaseInvoiceByIdAsync(int InvId);
        Task DeleteAndResequenceAsync(PurchaseRowFishInvoiceSubVM subitem, PurchaseRowFishInvoiceVM InvVM);
        Task<int> GetPendingSCNCountAsync(int VendorCode);
        Task<List<PurchaseRowFishInvoiceSubVM>> GetInvoiceSubByInvIdAsync(int InvId);
        Task<bool> HasAnyItemOrPurchaseInvoiceCancelAsync(int InvId);
        Task<bool> GetPurchaseInvoiceByIdIsCancelAsync(int InvId);
        Task<decimal> GetExistingPurchInvoiceQtyByInvSubId(int InvSubId);
        Task<decimal> GetSCNItemInvoiceBalQtyFromSCNSubId(int SCNSubId);
        Task<PurchaseRowFishInvoiceSubVM?> GetInvSubItemDetailByInvSubIdAsync(int InvSubId);

        
        Task UpdatedCancelStatusAndAddOrRevertQty(PurchaseRowFishInvoiceVM InvVM, int screenCode);
        Task<bool> IsDuplicateInvoiceAsync(string InvNo, string suffix, int? currentInvId = null, int? VendorCode = null);
        Task<PurchaseRowFishInvoiceVM> UpsertPurchaseInvoice(PurchaseRowFishInvoiceVM purchgInvoiceVM, int screenCode);

        #endregion


        #region TDS Deducts
        //----TDS------------------
        Task<bool> UpdateTDSAmountAsync(PurchaseRowFishInvoiceVM purchgInvoiceVM);
        #endregion

        Task<(List<PurchaseRowFishInvoiceVM> invVms, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<bool> HasAnyItemOrInvoiceDebitNoteAsync(int RefSubInvId);

        Task<List<PurchaseInvoiceStatusVM>> GetPurchaseInvoicePendingListAsync(string status);

        Task<bool> IsDocumentUploaded(int invId);

        Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(int vendorCategoryCode);


        Task<decimal> GetGRNQtyByGRNSubCode(int grnSubCode);


        Task<string?> GetVehicleNoByInvoiceIdAsync(int invId);


    }
}
