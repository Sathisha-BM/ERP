using AutoMapper;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IMaterialRequisitionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.MaterialRequisitionService
{
    public class MaterialReqService : IMaterialReqService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly IStockManagerService _stockManagerService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public MaterialReqService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            IStockManagerService stockManagerService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _stockManagerService = stockManagerService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
        }

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        // 🔹 Users
        public async Task<List<string>> GetAllActiveUserNamesAsync()
            => await _commonService.GetAllActiveUserNamesAsync();


        // 🔹 Customers
        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);
        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
                => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);
        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        // Stores

        public async Task<List<(int StoreId, string StoreName)>> GetAllStoreNameAndIdAsync()
        {
            return await _commonService.GetAllStoreNameAndIdAsync();
        }



        public async Task<bool> GetLineIdByCustomerAsync(int custId)
        {
            return await _commonService.GetLineIdByCustomerAsync(custId);
        }
        public async Task<List<CustomerVM>> GetCustomersAsync(int? custId = null)
        {
            if (custId.HasValue && custId.Value > 0)
            {
                var customer = await _commonService.GetCustomerByIdAsync(custId.Value);
                return customer != null ? new List<CustomerVM> { customer } : new List<CustomerVM>();
            }
            return await _commonService.GetAllActiveCustomersAsync();
        }

        public async Task<Currency?> GetCurrencyByIdAsync(int currId)
            => (await _commonService.GetCurrencyByIdAsync(currId));
        // 🔹 Get latest currency rate (from CurrencyToday Service)
        public async Task<decimal?> GetLatestCurrencyValueAsync(int currId)
            => await _commonService.GetLatestCurrencyValueAsync(currId);


        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();
        public async Task<bool> CheckAssemblyExistsAsync(int itemId)
        {
            try
            {
                if (itemId <= 0)
                    throw new ArgumentException("Invalid ItemId. Must be greater than zero.", nameof(itemId));

                return await _unitOfWork.AssmblyDefs
                    .AnyAsync(a => a.AssmblyID == itemId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error checking Assembly existence for ItemId: {itemId}");
                throw;
            }
        }

        //Stock
        public async Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId)
        {
            return await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);
        }




        // 🔹 Material Requisition operations

        public async Task<string> GetMReqNumberAsync(string suffix)
        {
            try
            {
                var lastSCN = await _unitOfWork.MaterialReqs
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.MReqNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastSCN != null)
                {
                    var parts = lastSCN.MReqNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Material Requisition number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Material Requisition number.");
            }
        }

        public async Task<List<string>> GetAllDepartment()
        {
            var result = await _unitOfWork.MaterialReqs.GetQueryable()
                         .Select(m => m.Department)
                         .Distinct()
                         .ToListAsync();
            return result;
        }

        public async Task<IEnumerable<MaterialReqVM>> GetAllMreqDetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.MaterialReqs.GetAllWithIncludeAsync(q => true,
                    q => q.Customer,
                    q => q.MaterialReqSubs);

                return _mapper.Map<IEnumerable<MaterialReqVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllMreqDetailsAsync");
                return Enumerable.Empty<MaterialReqVM>();
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteMaterialReqAsync(int mreqId)
        {
            try
            {
                var mreqSubIds = await _unitOfWork.MaterialReqSubs
                    .GetQueryable()
                    .Where(s => s.MreqId == mreqId)
                    .Select(s => s.MreqSubId)
                    .ToListAsync();

                if (!mreqSubIds.Any())
                    return (true, "Material Requisition can be safely deleted.");

                bool hasPurchEnq = await _unitOfWork.EnquiryPurchaseSubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefMReqSubId.HasValue && mreqSubIds.Contains(qs.RefMReqSubId.Value));
                if (hasPurchEnq)
                    return (false, "Cannot delete this Material Requisition/ Indent as a Purchase Enquiry transaction exists.");


                //// Check Sales DC
                //bool hasDcTrans = await _unitOfWork.MfgDcSubs
                //    .GetQueryable()
                //    .AnyAsync(qs => qs.RefPoSubId.HasValue && poSubIds.Contains(qs.RefPoSubId.Value));
                //if (hasDcTrans)
                //    return (false, "Cannot delete this Purchase Order as a Sales DC transaction exists.");


                return (true, "Material Requisition  can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteMaterialReqAsync for MreqId: {mreqId}");
                throw new Exception("Error checking Material Requisition delete eligibility", ex);
            }
        }

        public async Task<bool> DeleteMreqByMreqIdAsync(int mreqId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var mreq = await _unitOfWork.MaterialReqs
                    .GetQueryable()
                    .Include(e => e.MaterialReqSubs)
                    .FirstOrDefaultAsync(e => e.MreqId == mreqId);

                if (mreq == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in mreq.MaterialReqSubs)
                {
                    if (sub.RefBomId.GetValueOrDefault() > 0)
                    {
                        await AdjustBOMBalanceAsync(sub.RefBomId.GetValueOrDefault(), sub.PurchQty, 0, "PR Deletion");
                    }
                }

                await RevertIndentBalanceGroupedAsync(mreq);

                var deleted = await _unitOfWork.MaterialReqs.DeleteAsync(mreqId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Material-Requisition List",
                    action: $"Deleted Material Requisition: {mreq.MReqNo}",
                    additionalInfo: $"Mreq Id: {mreq.MreqId}\n{changes}"
                );


                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Material Requisition: {mreqId}");
                throw;
            }
        }

        public async Task<MaterialReqVM?> GetMreqByMreqIdAsync(int mreqId)
        {
            try
            {
                var entity = await _unitOfWork.MaterialReqs.GetQueryable()
                             .Include(q => q.MaterialReqSubs)
                                 .ThenInclude(s => s.Item)
                                     .ThenInclude(i => i.Category)
                             .Include(q => q.MaterialReqSubs)
                                 .ThenInclude(s => s.Vendor)
                             .Include(q => q.MaterialReqSubs)
                                 .ThenInclude(s => s.CostCenter)
                             .FirstOrDefaultAsync(q => q.MreqId == mreqId);

                if (entity == null)
                    return null;

                var existingMreq = _mapper.Map<MaterialReqVM>(entity);

                var itemIds = existingMreq.MaterialReqSubVMs
                    .Where(s => s.ItemId.HasValue)
                    .Select(s => s.ItemId!.Value)
                    .Distinct()
                    .ToList();

                if (itemIds.Count == 0)
                    return existingMreq;

                var stockDict = await _stockManagerService.GetStockForItemsAsync(
                    itemIds,
                    existingMreq.StoreId.GetValueOrDefault()
                );

                foreach (var sub in existingMreq.MaterialReqSubVMs)
                {
                    if (sub.ItemId.HasValue && stockDict.TryGetValue(sub.ItemId.Value, out var qty))
                        sub.StockQty = qty;
                    else
                        sub.StockQty = 0m;
                }

                return existingMreq;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetMreqByMreqIdAsync({mreqId})");
                return null;
            }
        }


        public async Task DeleteAndResequenceAsync(MaterialReqSubVM subitem, MaterialReqVM mreqVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.MreqSubId > 0)
                {
                    var entity = await _unitOfWork.MaterialReqSubs.GetAsync(subitem.MreqSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    if(entity.RefBomId.GetValueOrDefault() >0)
                    {
                        await AdjustBOMBalanceAsync(entity.RefBomId, entity.PurchQty, 0, "PR Line Deletion");
                    }

                    await _unitOfWork.MaterialReqSubs.DeleteAsync(entity.MreqSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Material Requisition",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Mreq No: {mreqVM?.MReqNo}"
                    );
                }
                else
                {
                    mreqVM.MaterialReqSubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.MaterialReqSubs
                    .GetQueryable()
                    .Where(x => x.MreqId == mreqVM.MreqId)
                    .OrderBy(x => x.SlNo)
                    .ToListAsync();

                int slno = 1;
                foreach (var item in remaining)
                {
                    item.SlNo = slno++;
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task AdjustBOMBalanceAsync(int? refBOMId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refBOMId.HasValue || refBOMId == 0)
                    return;

                var bomEntity = await _unitOfWork.AssmblyDefs.GetAsync(refBOMId.Value);
                if (bomEntity == null)
                    return;

                if (oldQty > 0)
                {
                    bomEntity.BalQty += oldQty;
                    bomEntity.PRConvertedQty -= oldQty;
                }

                if (newQty > 0)
                {
                    if (newQty > bomEntity.BalQty)
                        newQty = bomEntity.BalQty;

                    bomEntity.BalQty -= newQty;
                    bomEntity.PRConvertedQty += newQty;
                }

                if (bomEntity.BalQty < 0)
                    bomEntity.BalQty = 0;

                if (bomEntity.PRConvertedQty < 0)
                    bomEntity.PRConvertedQty = 0;

                await _unitOfWork.AssmblyDefs.UpdateAsync(bomEntity);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustBOMBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to adjust BOM balance. Please contact support.");
            }
        }


        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int? custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    var query1 = from qs in _unitOfWork.MaterialReqSubs.GetQueryable()
                                 join q in _unitOfWork.MaterialReqs.GetQueryable() on qs.MreqId equals q.MreqId
                                 where qs.ItemId == itemId
                                 && (custId == null || q.CustId == custId) 
                                 orderby q.MreqId descending
                                 select qs.UnitPrice;

                    rate = await query1.FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MaterialReqSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.MreqSubId descending
                                      select qs.UnitPrice)
                                      .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        var query3 = from isub in _unitOfWork.ItemSubs.GetQueryable()
                                     where isub.ItemId == itemId
                                     && (custId == null || isub.CustomerId == custId)
                                     orderby isub.Id descending
                                     select isub.Rate;

                        rate = await query3.FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from i in _unitOfWork.ItemRepositories.GetQueryable()
                                      where i.ItemId == itemId
                                      select i.Rate)
                                      .FirstOrDefaultAsync();
                    }

                    result[itemId] = rate;
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for CustId: {custId}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }


        public async Task<decimal> GetPOItemIndentBalQtyFromPoSubId(int poSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(e => e.PoSubId == poSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for PoSubId: {poSubId}");
                throw new InvalidOperationException("Failed to retrieve PO balance quantity.");
            }
        }

        public async Task<MaterialReqSubVM?> GetMaterialReqSubItemDetailByMreqSubIdAsync(int mreqSubId)
        {
            try
            {
                return await _unitOfWork.MaterialReqSubs
                    .GetQueryable()
                    .Where(q => q.MreqSubId == mreqSubId)
                    .Select(q => new MaterialReqSubVM
                    {
                        PurchQty = q.PurchQty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Material Req sub item detail for MreqSubId: {mreqSubId}");
                throw new InvalidOperationException("Failed to retrieve Material Req sub-item details.");
            }
        }

        public async Task UpdateItemCancelAndAddorRevertAsync(MaterialReqSubVM subItem)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var subEntity = await _unitOfWork.MaterialReqSubs.GetQueryable().Where
                                (x => x.MreqSubId == subItem.MreqSubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with MreqSubId {subItem.MreqSubId} not found.");

                if (!subItem.ItemCancel)
                {
                    await ValidateBOMBalanceBeforeRevertAsync(subEntity);
                }

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.ItemCancelReason = subItem.ItemCancelReason;
                await _unitOfWork.MaterialReqSubs.UpdateAsync(subEntity);
                await _unitOfWork.SaveAsync();

                if (subItem.ItemCancel)
                {
                    await AdjustBOMBalanceAsync(
                        subEntity.RefBomId,
                        subEntity.PurchQty,
                        0,
                        $"PR Item Cancel - {subItem.ItemCode}"
                    );
                }
                else
                {
                    await AdjustBOMBalanceAsync(
                        subEntity.RefBomId,
                        0,
                        subEntity.PurchQty,
                        $"PR Item Revert Cancel - {subItem.ItemCode}"
                    );
                }

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdateItemCancelAndAddorRevertAsync] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAndAddorRevertAsync for ItemCode {subItem.ItemCode}");
                throw new InvalidOperationException("Failed to update Item cancel/revert status. Please contact support.");
            }
        }
       
        public async Task<List<MaterialReqSubVM>> GetMaterialReqSubByMreqIdAsync(int mreqId)
        {
            try
            {
                var subs = await _unitOfWork.MaterialReqSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.MreqId == mreqId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<MaterialReqSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Material Requisition items for MreqId: {mreqId}");
                throw new InvalidOperationException("Failed to retrieve Material Requisition sub-items. Please try again.");
            }
        }

        public async Task<MaterialReqVM> UpsertMaterialReqAsync(MaterialReqVM mreqVM)
        {
            if (mreqVM == null)
                throw new ArgumentNullException(nameof(mreqVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                MaterialReq entity;

                if (mreqVM.MreqId == 0)
                {
                    entity = _mapper.Map<MaterialReq>(mreqVM);

                    var NextNumber = await _unitOfWork.MaterialReqs.GetLastMReqNoAsync(entity.Suffix);
                    entity.MReqNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.MaterialReqSubs = mreqVM.MaterialReqSubVMs.Select(s => _mapper.Map<MaterialReqSub>(s)).ToList();

                    await SetPRAuthorizationStatusAsync(entity, currentUser);

                    await _unitOfWork.MaterialReqs.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine("Material Requisition Created.");
                }
                else
                {
                    entity = await _unitOfWork.MaterialReqs.GetQueryable()
                        .Include(q => q.MaterialReqSubs)
                        .FirstOrDefaultAsync(q => q.MreqId == mreqVM.MreqId)
                        ?? throw new InvalidOperationException("Material Requisition not found.");

                    var parentChanges = GetPropertyChanges(entity, mreqVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(mreqVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await SetPRAuthorizationStatusAsync(entity, currentUser);

                    await HandleChildUpdatesAsync(entity, mreqVM.MaterialReqSubVMs, changes);

                    changes.AppendLine("Material Requisition Updated.");
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, mreqVM.MreqId == 0 ? "Material Requisition Created" : "Material Requisition Updated");

                var savedEntity = await _unitOfWork.MaterialReqs.GetQueryable()
                    .Include(q => q.MaterialReqSubs).ThenInclude(s => s.Item)
                    .Include(q => q.Customer)
                    .Include(q => q.MaterialReqSubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.MreqId == entity.MreqId);

                return _mapper.Map<MaterialReqVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Material Requisition: {mreqVM.MReqNo}");
                throw new InvalidOperationException("Failed to save Material Requisition. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(MaterialReq existingMreq, List<MaterialReqSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingMreq.MaterialReqSubs.Select(s => s.MreqSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.MreqSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingMreq.MaterialReqSubs.Where(s => !incomingSubIds.Contains(s.MreqSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - MreqSubId: {sub.MreqSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.MaterialReqSubs.DeleteAsync(sub.MreqSubId);
                await _unitOfWork.SaveAsync();

                if (sub.RefBomId.GetValueOrDefault() > 0)
                    await AdjustBOMBalanceAsync(sub.RefBomId.GetValueOrDefault(), sub.PurchQty, 0, "PR Item Deletion");
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.MreqSubId == 0)
                {
                    var newSub = _mapper.Map<MaterialReqSub>(subVM);
                    newSub.MreqId = existingMreq.MreqId;
                    await _unitOfWork.MaterialReqSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, PurchQty: {subVM.PurchQty}");
                }
                else
                {
                    var existingSub = existingMreq.MaterialReqSubs.FirstOrDefault(s => s.MreqSubId == subVM.MreqSubId);
                    if (existingSub != null)
                    {
                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        private async Task SetPRAuthorizationStatusAsync(MaterialReq entity, string currentUser)
        {
            var prAuthorityExists = await _unitOfWork.UserAuthorities
                .AnyAsync(x => x.IsPR == true);

            if (!prAuthorityExists)
            {
                entity.IsAuthorized = true;
                entity.LastApproved = currentUser;
                entity.ApprovedDate = DateTime.Now;
            }
            else
            {
                entity.IsAuthorized = false;
                entity.LastApproved = null;
                entity.ApprovedDate = null;

                entity.IsLevel1 = false;
                entity.IsLevel2 = false;
                entity.IsLevel3 = false;

                entity.Level1Sign = null;
                entity.Level2Sign = null;
                entity.Level3Sign = null;
            }

            entity.IsRejected = false;
            entity.RejectReason = string.Empty;
        }

        private async Task RevertIndentBalanceGroupedAsync(MaterialReq mreq)
        {
            var groupedSubs = mreq.MaterialReqSubs
                .Where(s => s.RefPoSubId > 0)
                .GroupBy(s => new { s.RefPoId, s.RefPoSubId, s.MainAssyId, s.MfgPoIndentQty })
                .Select(g => new
                {
                    g.Key.RefPoId,
                    g.Key.RefPoSubId,
                    g.Key.MainAssyId,
                    g.Key.MfgPoIndentQty
                })
                .ToList();

            foreach (var group in groupedSubs)
            {
                var poSub = await _unitOfWork.MfgPoSubs.FirstOrDefaultAsync(p => p.PoSubId == group.RefPoSubId);

                if (poSub != null)
                {
                    poSub.IndentBalQty += group.MfgPoIndentQty;

                    if (poSub.IndentBalQty > poSub.Qty)
                        poSub.IndentBalQty = poSub.Qty;

                    await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                }
            }

            await _unitOfWork.SaveAsync();
        }

        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
        {
            var sb = new StringBuilder();
            foreach (var prop in typeof(TSource).GetProperties())
            {
                var vmProp = typeof(TTarget).GetProperty(prop.Name);
                if (vmProp == null) continue;

                var oldVal = prop.GetValue(entity)?.ToString() ?? "null";
                var newVal = vmProp.GetValue(vm)?.ToString() ?? "null";

                if (oldVal != newVal)
                    sb.AppendLine($"{prop.Name}: '{oldVal}' → '{newVal}'");
            }
            return sb.ToString();
        }

        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Enquiry Sales",
                action: action,
                additionalInfo: changes.ToString()
            );
        }

        public async Task UpdatedCancelStatusAndAddOrRevertQty(MaterialReqVM materialReqVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingMreq = await _unitOfWork.MaterialReqs.GetAsync(materialReqVM.MreqId);
                if (existingMreq == null)
                    throw new InvalidOperationException("Material Requisition not found.");

                var subs = await _unitOfWork.MaterialReqSubs
                    .GetQueryable()
                    .Where(s => s.MreqId == materialReqVM.MreqId)
                    .ToListAsync();

                if (!materialReqVM.MreqCancel)
                {
                    foreach (var sub in subs)
                    {
                        await ValidateBOMBalanceBeforeRevertAsync(sub);
                    }
                }

                existingMreq.MreqCancel = materialReqVM.MreqCancel;
                existingMreq.CancelReason = materialReqVM.CancelReason;
                await _unitOfWork.MaterialReqs.UpdateAsync(existingMreq);
                await _unitOfWork.SaveAsync();

                foreach (var sub in subs)
                {
                    if (existingMreq.MreqCancel)
                    {
                        if (sub.RefBomId.GetValueOrDefault() > 0)
                        {
                            await AdjustBOMBalanceAsync(
                                sub.RefBomId.Value,
                                sub.PurchQty,
                                0,
                                $"Material Req Cancelled - {existingMreq.MReqNo}"
                            );
                        }
                    }
                    else
                    {
                        if (sub.RefBomId.GetValueOrDefault() > 0)
                        {
                            await AdjustBOMBalanceAsync(
                                sub.RefBomId.Value,
                                0,
                                sub.PurchQty,
                                $"Material Req Reverted - {existingMreq.MReqNo}"
                            );
                        }
                    }
                }

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Unexpected error");
                throw new InvalidOperationException("Failed to update cancel/revert status. Please contact support.");
            }
        }

        private async Task ValidateBOMBalanceBeforeRevertAsync(MaterialReqSub sub)
        {
            if (sub.RefBomId.GetValueOrDefault() <= 0)
                return;

            var bomEntity = await _unitOfWork.AssmblyDefs.GetAsync(sub.RefBomId.Value);
            if (bomEntity == null)
                throw new InvalidOperationException($"BOM not found for RefBomId: {sub.RefBomId}");

            if (bomEntity.BalQty < sub.PurchQty)
            {
                throw new InvalidOperationException(
                    $"Cannot revert because BOM balance ({bomEntity.BalQty}) is less than required quantity ({sub.PurchQty})."
                );
            }
        }


















        public async Task<int> GetPendingQuoteCountAsync(int custId)
        {
            return await _unitOfWork.MfgQuotes
                .GetQueryable()
                .Where(e => e.CustId == custId && e.QuotationTally == false)
                .CountAsync();
        }

        public async Task<string> GenerateNextWoNoAsync(IEnumerable<MfgPoSubVM> existingSubItems)
        {
            var previousItem = existingSubItems.LastOrDefault();
            if (previousItem != null && !string.IsNullOrEmpty(previousItem.WoNO))
            {
                return GenerateNextWoNo(previousItem.WoNO);
            }

            var lastWoNoFromDb = await GetLastWoNoAsync();
            if (!string.IsNullOrEmpty(lastWoNoFromDb))
            {
                return GenerateNextWoNo(lastWoNoFromDb);
            }

            return "";
        }

        public async Task<string?> GetLastWoNoAsync()
        {
            return await _unitOfWork.MfgPoSubs.GetQueryable()
                .Where(s => !string.IsNullOrEmpty(s.WoNO))
                .OrderByDescending(s => s.PoSubId)
                .Select(s => s.WoNO)
                .FirstOrDefaultAsync();
        }

        public string GenerateNextWoNo(string lastWoNo)
        {
            if (!string.IsNullOrEmpty(lastWoNo))
            {
                int i = lastWoNo.Length - 1;
                while (i >= 0 && char.IsDigit(lastWoNo[i]))
                    i--;

                string prefix = lastWoNo.Substring(0, i + 1);
                string numericPart = lastWoNo.Substring(i + 1);

                if (int.TryParse(numericPart, out int number))
                {
                    int length = numericPart.Length;
                    return prefix + (number + 1).ToString("D" + length);
                }
            }

            return "";
        }

        public async Task<MfgPo?> GetLastPoAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgPos.GetLatestAsync(
                    q => q.CustId == custId,
                    q => q.PoId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastPoAsync for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve last MfgPo. Please try again.");
            }
        }
        
        public async Task<decimal> GetQuoteItemBalQtyFromQuoteSubId(int quoteSubId)
        {
            try
            {
                return await _unitOfWork.MfgQuoteSubs.GetQueryable()
                    .Where(e => e.QuoteSubId == quoteSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for MfgQuoteSubId: {quoteSubId}");
                throw new InvalidOperationException("Failed to retrieve Quotation balance quantity.");
            }
        }
        public async Task<MfgPoSubVM?> GetPoSubItemDetailByPoSubIdAsync(int PoSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .Where(q => q.PoSubId == PoSubId)
                    .Select(q => new MfgPoSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Po sub item detail for PoSubId: {PoSubId}");
                throw new InvalidOperationException("Failed to retrieve Po sub-item details.");
            }
        }

        public async Task<bool> IsDuplicatePoAsync(string poNo, string suffix, int? currentPoId = null, int? custId = null)
        {
            if (string.IsNullOrWhiteSpace(poNo))
                return false;

            try
            {
                return await _unitOfWork.MfgPos
                    .GetQueryable()
                    .AnyAsync(x => x.PONo == poNo
                                && x.Suffix == suffix
                                && x.CustId == custId
                                && (currentPoId == null || x.PoId != currentPoId));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in IsDuplicatePoAsync for PoNO: {poNo}");
                throw new InvalidOperationException("Failed to check duplicate PO.");
            }
        }

        
        
        
        public async Task<List<Dictionary<string, object>>> GetQuoteDetailsByCustId(int custId)
        {
            try
            {
                var result = await (from q in _unitOfWork.MfgQuotes.GetQueryable()
                                    join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                        on q.QuoteId equals qs.QuoteId
                                    where q.CustId == custId && !q.QuotationTally && !q.IsCancel && qs.BalQty > 0
                                    select new
                                    {
                                        qs.QuoteSubId,
                                        q.QuoteNo,
                                        q.Suffix,
                                        q.QuoteDate,
                                        qs.ItemId,
                                        qs.Item.ItemCode,
                                        qs.Item.ItemName,
                                        qs.Item.MeasureUnit,
                                        qs.Item.HSNCode,
                                        qs.Qty,
                                        qs.BalQty,
                                        qs.UnitPrice,
                                        CostCenterId = qs.CostId == 0 ? (int?)null : qs.CostId,
                                        qs.CostCenter.ProjectNo
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["QuoteSubId"] = r.QuoteSubId,
                    ["QuoteNo"] = r.QuoteNo,
                    ["Suffix"] = r.Suffix,
                    ["QuoteDate"] = r.QuoteDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["HSNCode"] = r.HSNCode ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,
                    ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Quotation details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve Quotation details. Please try again.");
            }
        }
        public async Task<List<MfgQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId)
        {
            return await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .Where(s => s.QuoteId == quoteId)
                .GroupBy(s => new { s.RefEnqNo, s.RefEnqDate })
                .Select(g => new MfgQuoteSubVM
                {
                    RefEnqNo = g.Key.RefEnqNo,
                    RefEnqDate = g.Key.RefEnqDate
                })
                .ToListAsync();
        }
        public async Task<string> GetNextSaleOrderNoAsync(int poTypeId)
        {
            try
            {
                var query = _unitOfWork.MfgPos.GetQueryable().Where(x => x.PoTypeId == poTypeId);

                if (await query.AnyAsync())
                {
                    var lastOrderNo = await query
                        .OrderByDescending(x => x.PoId)
                        .Select(x => x.SaleOrderNo)
                        .FirstOrDefaultAsync();

                    if (!string.IsNullOrEmpty(lastOrderNo))
                    {
                        var match = System.Text.RegularExpressions.Regex.Match(lastOrderNo, @"(\d+)$");
                        if (match.Success)
                        {
                            int lastNumber = int.Parse(match.Value);
                            int nextNumber = lastNumber + 1;

                            string prefix = lastOrderNo.Substring(0, match.Index);
                            return $"{prefix}{nextNumber.ToString(new string('0', match.Value.Length))}";
                        }
                    }

                    return await GetSeriesNoAsync(poTypeId) ?? "SO-0001";
                }
                else
                {
                    return await GetSeriesNoAsync(poTypeId) ?? "SO-0001";
                }
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating SaleOrderNo for PoTypeId {poTypeId}");
                return "SO-0001";
            }
        }

        private async Task<string?> GetSeriesNoAsync(int poTypeId)
        {
            return await _unitOfWork.PoTypes
                .GetQueryable()
                .Where(p => p.Id == poTypeId)
                .Select(p => p.SeriesNo)
                .FirstOrDefaultAsync();
        }

        
        public async Task<string> GetNextOANumberAsync(string suffix)
        {
            try
            {
                var lastPo = await _unitOfWork.MfgPos
                    .GetQueryable()
                    .Where(q => !string.IsNullOrEmpty(q.OANo) && q.Suffix == suffix)
                    .OrderByDescending(q => q.PoId)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;

                if (lastPo != null)
                {
                    var parts = lastPo.OANo.Split('/');
                    if (parts.Length > 0 && int.TryParse(parts[0], out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                return $"{nextNumber}{suffix}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating OA number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Order Acceptance number.");
            }
        }
        public async Task<string> GetLastOATermsAsync()
        {
            try
            {
                var lastTerms = await _unitOfWork.MfgPos
                    .GetQueryable()
                    .Where(p => !string.IsNullOrEmpty(p.OATerms))
                    .OrderByDescending(p => p.PoId)
                    .Select(p => p.OATerms)
                    .FirstOrDefaultAsync();

                return lastTerms ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching last OA Terms");
                return string.Empty;
            }
        }



        public async Task<List<MfgPoSubVM>> GetDistinctRefQuoteByPoIdAsync(int poId)
        {
            return await _unitOfWork.MfgPoSubs
                .GetQueryable()
                .Where(s => s.PoId == poId)
                .GroupBy(s => new { s.RefQuoteNo, s.RefQuoteDate })
                .Select(g => new MfgPoSubVM
                {
                    RefQuoteNo = g.Key.RefQuoteNo,
                    RefQuoteDate = g.Key.RefQuoteDate
                })
                .ToListAsync();
        }

    }

}
