using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.JobOrderViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService
{
    public interface IJobOrderService
    {
        Task<int> GetDecimalPlacesAsync();
        Task<bool> GetLineIdByCustomerAsync(int custId);
        Task<List<CustomerVM>> GetCustomersAsync(int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<List<TermsAndConditions>> GetTermsAsync();
        Task<List<Currency>> GetCurrenciesAsync();
        Task<Currency?> GetCurrencyByIdAsync(int currId);
        Task<IEnumerable<ItemVM>> SaerchAssyOrSubAssy(string searchText);
        Task<decimal?> GetLatestCurrencyValueAsync(int currId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<Companydetails?> GetCompanyDetailsAsync();
        Task<bool> CheckAssemblyExistsAsync(int itemId);
        Task<decimal> GetAvailableStockByItemIdAsync(int itemId, int? storeId);



        // 🔹 PO-specific logic

        Task UpdatePOWOBalQtyAsync(int? refPoId, int? refPoSubId, int? assyId, decimal jobQty);
        Task<bool> DeleteJobOrdersRecursiveAsync(List<int> jobIds);
        Task<List<int>> GetBomItemIdsWithCategory7Async(List<int> itemIds);
        Task<int?> GetJobIdByMfgPoAndItemIdAsync(int poId, int poSubId, int itemId);
        Task<bool> HasProductionIssueForJobAsync(int itemId, int jobId);
        Task<JobOrderVM?> GetJobOrderByJobIdAsync(int jobId);
        Task UpdateItemCancelAsync(JobOrderSubVM subItem);
        Task<List<JobOrderSubVM>> GetJobOrderSubByJobIdAsync(int jobId);
        Task UpdatedCancelStatusAndAddOrRevertQty(JobOrderVM jobVM);
        Task<JobOrderVM> UpsertJobOrderAsync(JobOrderVM jobOrderVM);
        Task<List<MfgPoVM>> GetPendingPOsByCustomerAsync(int custId);
        Task<List<JobOrderAssyPoItemVM>> GetAssemblyItemsByPoIdAsync(int poId);
        Task<List<JobOrderPreviewVM>> GetBOMHierarchyAsync(List<int> assyIds, List<JobOrderAssyPoItemVM> selectedAssys);
        Task<List<BOMItem>> GetBOMItemsByAssyIdAsync(int assyId);
        Task<int> GetPreviewJobNoAsync(string suffix);
        Task<(List<JobOrderVM> JobOrderVMs, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize);
        Task<List<JobOrderSubVM>> GetItemDetailsByAssySubAssyIdAsync(int assyId, decimal joQty);
        Task UpdateWoQtyToPO(int refPoSubId, decimal jobOrderQty);
        Task<bool> DeleteJobOrderByJobIdAsync(int jobId);
        Task<bool> IsPoExists(int jobId, int? assyId);
        Task<(bool CanDelete, string Message)> CanDeleteJobOrderAsync(int jobId);
        Task<List<BOMItem>> GetBOMSubAssyByAssyIdAsync(int assyId);
        Task<bool> IsItemAndRefPoExistsAsync(int assyItemId, int refPoId);

        Task<bool> HasAnyItemOrPoCancelAsync(int poId);
        Task<IEnumerable<MfgPoVM>> GetAllPODetailsAsync();
        Task<bool> DeletePOByPOIdAsync(int poId);
        Task<MfgPoVM?> GetPoByPoIdAsync(int poId);
        Task<MfgPo?> GetLastPoAsync(int custId);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId);
        Task<decimal> GetQuoteItemBalQtyFromQuoteSubId(int quoteSubId);
        Task<MfgPoSubVM?> GetPoSubItemDetailByPoSubIdAsync(int PoSubId);
    }
}
