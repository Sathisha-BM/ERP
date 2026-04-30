using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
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

        Task<VendorVM?> GetVenderByVendorCodeAsync(int? vendorCode);
        Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText);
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

        Task ValidateBeforeRevertAsync(int mreqSubId);
        Task ValidateBOMBalanceBeforeRevertAsync(MaterialReqSub sub);
        Task ValidatePoBalanceBeforeRevertAsync(MaterialReqSub sub);
        Task<List<MaterialReqSub>> GetMaterialReqSubByMreqIdAsync(int mreqId);

        Task<(bool CanItemCancel, string Message)> CanPRItemCancelCheckAsync(MaterialReqSubVM subItem);
        Task UpsertPRShortCloseAsync(MaterialReqVM materialReqVM);
        Task<bool> IsMreqTransactionsMatchedAsync(int mreqId, MaterialReqVM materialReqVM);
        Task<List<Dictionary<string, object>>> GetPoDetailsAsync();
        Task<(List<MaterialReqVM> mreqVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<string> GetMReqNumberAsync(string suffix);
        Task<List<string>> GetAllDepartment();
        Task<IEnumerable<MaterialReqVM>> GetAllMreqDetailsAsync();
        Task<(bool CanDelete, string Message)> CanDeleteMaterialReqAsync(int mreqId);
        Task<bool> DeleteMreqByMreqIdAsync(int mreqId);
        Task<MaterialReqVM?> GetMreqByMreqIdAsync(int mreqId);
        Task<decimal> GetPOItemIndentBalQtyFromPoSubId(int poSubId);
        Task<MaterialReqSubVM?> GetMaterialReqSubItemDetailByMreqSubIdAsync(int mreqSubId);
        Task UpdateItemCancelAndAddorRevertAsync(MaterialReqSubVM subItem);
        Task DeleteAndResequenceAsync(MaterialReqSubVM subitem, MaterialReqVM mreqVM);
        Task<MaterialReqVM> UpsertMaterialReqAsync(MaterialReqVM mreqVM);
        Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int? custId);
        Task UpdatedCancelStatusAndAddOrRevertQty(MaterialReqVM materialReqVM);
        Task<decimal> GetROLByItemIdAsync(int itemId);

    }
}
