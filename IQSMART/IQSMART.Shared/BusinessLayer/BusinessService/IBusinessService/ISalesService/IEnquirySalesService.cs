using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.FeasibilityVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IEnquirySalesService
    {
        #region Company & Master Data
        Task<Companydetails> GetCompanyDetailsAsync();
        Task<int> GetDecimalPlacesAsync();
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText, int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        #endregion

        Task<byte[]> CreateTemplateAsync(string uploadtype);

        #region Enquiry Operations

        Task<bool> IsEnquiryTransactionsMatchedAsync(int enquiryId, EnquirySalesVM enqVMs);
        Task<(List<EnquirySalesVM> enquirySalesVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<(bool CanDelete, string Message)> CanDeleteSalesEnquiryAsync(int enqId);
        Task UpsertSalesEnquiryShortCloseAsync(EnquirySalesVM enquirySalesVM);
        Task<List<EnquiryFeasibilityVM>> GetFeasibilityDetailsByEnqIdAsync(string enquiryNo);
        Task<EnquirySalesVM?> GetEnquiryDetailsByEnqIdAsync(int enquiryId);
        Task<string> GetPrefixFromDbAsync();
        Task<EnquirySalesVM> UpsertEnquirySalesAsync(EnquirySalesVM enquirySalesVM);
        Task<IEnumerable<EnquirySalesVM>> GetAllEnquirySalesAsync();
        Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId);
        Task<bool> HasAnyEnqFesibilityTransactionMadeAsync(int enquiryId);
        Task<bool> DeleteEnquiryAsync(int enquiryId);
        #endregion

        #region Enquiry Subitem Operations

        Task<(bool CanItemCancel, string Message)> CanEnquiryItemCancelCheckAsync(EnquirySalesSubVM subItem);
        Task UpdatedCancelStatusAndAddOrRevertQty(EnquirySalesVM enquirySalesVM);
        Task UpdateItemCancelAndAddorRevertAsync(EnquirySalesSubVM subItem, int enqId);
        Task<bool> IsDuplicateEnquiryAsync(string enquiryNo, string suffix, int? enquiryId = null, int? custId = null);
        Task DeleteEnqSubItemAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry);
        Task<List<EnquirySalesSubVM>> GetEnqSubByEnquiryIdAsync(int enqId);
        Task<EnquirySalesSub?> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId);
        #endregion
    }

}
