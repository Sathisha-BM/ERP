using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IMaterialRequisitionService
{
    public interface IMaterialReqService
    {
        // 🔹 Customer + Item data reused from Common Service
        Task<List<string>> GetAllActiveUserNamesAsync();
        Task<int> GetDecimalPlacesAsync();
        Task<bool> GetLineIdByCustomerAsync(int custId);
        Task<List<CustomerVM>> GetCustomersAsync(int? custId = null);
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<List<(int StoreId, string StoreName)>> GetAllStoreNameAndIdAsync();

        Task<Currency?> GetCurrencyByIdAsync(int currId);
        Task<decimal?> GetLatestCurrencyValueAsync(int currId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<Companydetails?> GetCompanyDetailsAsync();
        Task<bool> CheckAssemblyExistsAsync(int itemId);
        Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId);


        // 🔹 Material-Requisition specific logic
        Task<string> GetMReqNumberAsync(string suffix);
        Task<List<string>> GetAllDepartment();
        Task<IEnumerable<MaterialReqVM>> GetAllMreqDetailsAsync();
        Task<(bool CanDelete, string Message)> CanDeleteMaterialReqAsync(int mreqId);
        Task<bool> DeleteMreqByMreqIdAsync(int mreqId);
        Task<MaterialReqVM?> GetMreqByMreqIdAsync(int mreqId);
        Task<decimal> GetPOItemIndentBalQtyFromPoSubId(int poSubId);
        Task<MaterialReqSubVM?> GetMaterialReqSubItemDetailByMreqSubIdAsync(int mreqSubId);
        Task UpdateItemCancelAndAddorRevertAsync(MaterialReqSubVM subItem);
        Task<List<MaterialReqSubVM>> GetMaterialReqSubByMreqIdAsync(int mreqId);
        Task DeleteAndResequenceAsync(MaterialReqSubVM subitem, MaterialReqVM mreqVM);
        Task<MaterialReqVM> UpsertMaterialReqAsync(MaterialReqVM mreqVM);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int? custId);
        Task UpdatedCancelStatusAndAddOrRevertQty(MaterialReqVM materialReqVM);






        Task<int> GetPendingQuoteCountAsync(int custId);
        Task<bool> IsDuplicatePoAsync(string poNo, string suffix, int? currentPoId = null, int? custId = null);
        Task<string> GenerateNextWoNoAsync(IEnumerable<MfgPoSubVM> existingSubItems);
        Task<MfgPo?> GetLastPoAsync(int custId);
        Task<decimal> GetQuoteItemBalQtyFromQuoteSubId(int quoteSubId);
        Task<MfgPoSubVM?> GetPoSubItemDetailByPoSubIdAsync(int PoSubId);
        Task<List<Dictionary<string, object>>> GetQuoteDetailsByCustId(int custId);
        Task<List<MfgQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId);
        Task<string> GetNextSaleOrderNoAsync(int poTypeId);
        Task<string> GetNextOANumberAsync(string suffix);
        Task<string> GetLastOATermsAsync();
        Task<List<MfgPoSubVM>> GetDistinctRefQuoteByPoIdAsync(int poId);
    }
}
