using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchOrSubConEnquiryService
{
    public interface IEnquiryPurchaseService
    {
        #region Company & Master Data
        Task<Companydetails> GetCompanyDetailsAsync();
        Task<int> GetDecimalPlacesAsync();
        Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<VendorVM?> GetVendorByIdAsync(int VendorCode);
        Task<List<VendorContact>> GetContactPersonsVendorAsync(int VendorCode);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int VendorCode, HashSet<int> usedCostCenterIds);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        #endregion


        #region Enquiry Operations
        Task<EnquiryPurchaseVM?> GetEnquiryDetailsByEnqIdAsync(int enquiryId);
        Task<string> GetPrefixFromDbAsync();
        Task<EnquiryPurchaseVM> UpsertEnquiryPurchaseAsync(EnquiryPurchaseVM enquiryPurchaseVM);
        Task<bool> IsDuplicateEnquiryNoAsync(string enquiryNo, int? enquiryId = null, int? VendorCode = null);
        Task<IEnumerable<EnquiryPurchaseVM>> GetAllEnquirySalesAsync();
        Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId);
        Task<bool> DeleteEnquiryAsync(int enquiryId);
        Task<string> GenerateEnquiryNumberAsync();


        #endregion


        #region Enquiry Subitem Operations
        Task DeleteEnqSubItemAndResequenceAsync(EnquiryPurchaseSubVM subitem, EnquiryPurchaseVM enquiry);
        Task<List<EnquiryPurchaseSubVM>> GetEnqSubByEnquiryIdAsync(int enqId);
        Task<EnquiryPurchaseSub?> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId);
        Task RestoreOldMaterialReqSubBalQty(int enquiryId);
        Task<List<Dictionary<string, object>>> GetEnquiryDetailsByVendorCode(int VendorCode);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int VendorCode);
        Task<bool> DeleteEnquiryIdAsync(int EnquirySubId, int EnquiryId, int MatReqId);

        #endregion
    }

}
