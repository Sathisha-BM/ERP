using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.JobOrderViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.PlanningService
{
    public class JobOrderService : IJobOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly IStockManagerService _stockManagerService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public JobOrderService(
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


        // 🔹 Customers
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

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<IEnumerable<ItemVM>> SaerchAssyOrSubAssy(string searchText)
            => await _commonService.SearchAssyAndSubAssyItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        // 🔹 Terms
        public async Task<List<TermsAndConditions>> GetTermsAsync()
            => await _commonService.GetAllActiveTermsAsync();

        // 🔹 Currency
        public async Task<List<Currency>> GetCurrenciesAsync()
            => (await _commonService.GetCurrenciesAsync()).ToList();

        public async Task<Currency?> GetCurrencyByIdAsync(int currId)
            => (await _commonService.GetCurrencyByIdAsync(currId));

        // 🔹 Get latest currency rate (from CurrencyToday Service)
        public async Task<decimal?> GetLatestCurrencyValueAsync(int currId)
            => await _commonService.GetLatestCurrencyValueAsync(currId);

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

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

        public async Task<decimal> GetAvailableStockByItemIdAsync(int itemId, int? storeId)
            => await _stockManagerService.GetStockForItemAsync(itemId, storeId);


        // 🔹 Job-Order operations

        public async Task<JobOrderVM?> GetJobOrderByJobIdAsync(int jobId)
        {
            try
            {
                var entity = await _unitOfWork.JobOrders.GetQueryable()
                    .Include(q => q.JobOrderSubs)
                    .Include(q => q.JobOrderSubs).ThenInclude(s => s.Item)
                    .Include(q => q.JobOrderSubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.Customer)
                    .Include(q => q.AssyItem)
                    .Include(q => q.MfgPo)
                    .FirstOrDefaultAsync(q => q.JobId == jobId);

                return _mapper.Map<JobOrderVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetJobOrderByJobIdAsync({jobId})");
                return null;
            }
        }

        public async Task UpdateItemCancelAsync(JobOrderSubVM subItem)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var subEntity = await _unitOfWork.JobOrderSubs.GetQueryable().Where
                                (x => x.JobSubId == subItem.JobSubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with JobSubId {subItem.JobSubId} not found.");

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.ItemCancelReason = subItem.ItemCancelReason;
                await _unitOfWork.JobOrderSubs.UpdateAsync(subEntity);

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdateItemCancelAsync] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAsync for ItemCode {subItem.ItemCode}");
                throw new InvalidOperationException("Failed to update Item cancel/revert status. Please contact support.");
            }
        }

        public async Task<List<JobOrderSubVM>> GetJobOrderSubByJobIdAsync(int jobId)
        {
            try
            {
                var subs = await _unitOfWork.JobOrderSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.CostCenter)
                    .Where(s => s.JobId == jobId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<JobOrderSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Job Order items for JobId: {jobId}");
                throw new InvalidOperationException("Failed to retrieve Job Order sub-items. Please try again.");
            }
        }

        public async Task UpdatedCancelStatusAndAddOrRevertQty(JobOrderVM jobVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var existingJobOrder = await _unitOfWork.JobOrders.GetAsync(jobVM.JobId);
                if (existingJobOrder == null)
                    throw new InvalidOperationException("Job Order not found.");

                existingJobOrder.Cancel = jobVM.Cancel;
                existingJobOrder.CancelReason = jobVM.CancelReason;
                await _unitOfWork.JobOrders.UpdateAsync(existingJobOrder);
                await _unitOfWork.SaveAsync();


                if (existingJobOrder.Cancel)
                {
                    if (existingJobOrder.RefPoSubId.GetValueOrDefault() > 0)
                    {
                        await AdjustPoWorkOrderBalanceAsync(
                            existingJobOrder.RefPoSubId.Value,
                            existingJobOrder.JobOrderQty,
                            0,
                            $"Job Order Cancelled - {existingJobOrder.JobNo}"
                        );
                    }
                }
                else
                {
                    if (existingJobOrder.RefPoSubId.GetValueOrDefault() > 0)
                    {
                        await AdjustPoWorkOrderBalanceAsync(
                            existingJobOrder.RefPoSubId.Value,
                            0,
                            existingJobOrder.JobOrderQty,
                            $"Job Order Reverted - {existingJobOrder.JobNo}"
                        );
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

        private async Task AdjustPoWorkOrderBalanceAsync(int? refPoSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refPoSubId.HasValue || refPoSubId == 0) return;

                var poSub = await _unitOfWork.MfgPoSubs.GetAsync(refPoSubId.Value);
                if (poSub == null) return;

                if (oldQty > 0)
                    poSub.WOBalQty += oldQty;

                if (newQty > poSub.WOBalQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Quote WOBalQty.");

                if (newQty > 0)
                    poSub.WOBalQty -= newQty;

                await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                await _unitOfWork.SaveAsync();
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustQuoteBalance] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustQuoteBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to adjust Quote balance. Please contact support.");
            }
        }

        public async Task<JobOrderVM> UpsertJobOrderAsync(JobOrderVM jobOrderVM)
        {
            if (jobOrderVM == null)
                throw new ArgumentNullException(nameof(jobOrderVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                JobOrder entity;

                if (jobOrderVM.JobId == 0)
                {
                    entity = _mapper.Map<JobOrder>(jobOrderVM);

                    // 🔹 Get last number with locking from repository
                    var NextNumber = await _unitOfWork.JobOrders.GetLastJobNoAsync(entity.Suffix);
                    entity.JobNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.JobOrderSubs = jobOrderVM.JobOrderSubVMs.Select(s => _mapper.Map<JobOrderSub>(s)).ToList();

                    await _unitOfWork.JobOrders.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine("Job Order Created.");
                }
                else
                {
                    entity = await _unitOfWork.JobOrders.GetQueryable()
                        .Include(q => q.JobOrderSubs)
                        .FirstOrDefaultAsync(q => q.JobId == jobOrderVM.JobId)
                        ?? throw new InvalidOperationException("Job Order not found.");

                    var parentChanges = GetPropertyChanges(entity, jobOrderVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(jobOrderVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, jobOrderVM.JobOrderSubVMs, changes);

                    changes.AppendLine("Job Order Updated.");
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();

                await LogChangesAsync(changes, jobOrderVM.JobId == 0 ? "Job Order Created" : "Job Order Updated");

                var savedEntity = await _unitOfWork.JobOrders.GetQueryable()
                    .Include(q => q.JobOrderSubs).ThenInclude(s => s.Item)
                    .Include(q => q.Customer)
                    .Include(q => q.JobOrderSubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.JobId == entity.JobId);

                return _mapper.Map<JobOrderVM>(savedEntity!);
                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Job Order : {jobOrderVM.JobNo}");
                throw new InvalidOperationException("Failed to save Job Order. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(JobOrder existingJO, List<JobOrderSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingJO.JobOrderSubs.Select(s => s.JobSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.JobSubId).ToHashSet();

            foreach (var sub in existingJO.JobOrderSubs.Where(s => !incomingSubIds.Contains(s.JobSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - JobSubId: {sub.JobSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.JobOrderSubs.DeleteAsync(sub.JobSubId);
                await _unitOfWork.SaveAsync();
            }

            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.JobSubId == 0)
                {
                    var newSub = _mapper.Map<JobOrderSub>(subVM);
                    newSub.JobId = existingJO.JobId;
                    await _unitOfWork.JobOrderSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}");
                }
                else
                {
                    var existingSub = existingJO.JobOrderSubs.FirstOrDefault(s => s.JobSubId == subVM.JobSubId);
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

        public async Task<List<MfgPoVM>> GetPendingPOsByCustomerAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgPos.GetQueryable()
                   .Include(p => p.MfgPoSubs)
                   .Where(p => p.CustId == custId && !p.PoTally && !p.PoCancl 
                            && p.MfgPoSubs.Any(ps => ps.WOBalQty > 0 && !ps.ItemCancel))
                   .Select(p => new MfgPoVM
                   {
                       PoId = p.PoId,
                       PONo = p.PONo,
                   })
                   .ToListAsync();
            }
            catch(Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to GetPendingPOsByCustomerAsync");
                throw;
            }
        }

        public async Task<List<JobOrderAssyPoItemVM>> GetAssemblyItemsByPoIdAsync(int poId)
        {
            try
            {
                // 1. Get PO Assembly Items
                var poItems = await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(ps => ps.PoId == poId
                             && ps.WOBalQty > 0
                             && !ps.ItemCancel
                             && !ps.MfgPo.PoTally
                             && !ps.MfgPo.PoCancl)
                    .Join(_unitOfWork.ItemRepositories.GetQueryable(),
                        ps => ps.ItemId,
                        i => i.ItemId,
                        (ps, i) => new { ps, i })
                    .Where(x => x.i.CategoryCode == 3)
                    .Select(x => new JobOrderAssyPoItemVM
                    {
                        RefPoSubId = x.ps.PoSubId,
                        RefPoNo = x.ps.MfgPo.PONo,
                        RefPoDate = x.ps.MfgPo.PODate,
                        AssyItemId = x.ps.ItemId,
                        AssyItemCode = x.i.ItemCode,
                        PoQty = x.ps.Qty,
                        WoBalQty = x.ps.WOBalQty,
                        ReqQty = x.ps.WOBalQty,
                        StockQty = 0m, // to fill after
                        CostId = x.ps.CostId,
                        ProjectNo = x.ps.CostCenter != null ? x.ps.CostCenter.ProjectNo : null
                    })
                    .ToListAsync();

                if (!poItems.Any())
                    return poItems;

                var itemIds = poItems
                    .Select(x => x.AssyItemId.Value)
                    .Distinct()
                    .ToList();

                var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, null);

                foreach (var item in poItems)
                {
                    if (item.AssyItemId.HasValue && stockDict.TryGetValue(item.AssyItemId.Value, out var stock))
                        item.StockQty = stock;
                    else
                        item.StockQty = 0;
                }

                return poItems;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed: GetAssemblyItemsByPoIdAsync");
                throw;
            }
        }

        public async Task<List<JobOrderPreviewVM>> GetBOMHierarchyAsync(List<int> assyIds, List<JobOrderAssyPoItemVM> selectedAssys)
        {
            var result = new List<BOMItem>();

            try
            {
                async Task AddChildrenAsync(int assyId, decimal reqParentQty, int refPoSubId, string refPoNo, decimal poQty, int? CostId, string? ProjectNo)
                {
                    var children = await _unitOfWork.AssmblyDefs.GetQueryable()
                        .Include(a => a.PartItem)
                        .Where(a => a.AssmblyID == assyId && a.PartItem != null)
                        .Select(a => new BOMItem
                        {
                            Id = a.Id,
                            AssmblyID = a.AssmblyID,
                            ItemID = a.ItemId,
                            UtilQty = a.UtilQty,
                            ItemCode = a.PartItem.ItemCode,
                            ItemName = a.PartItem.ItemName,
                            categoryCode = a.PartItem.CategoryCode,
                            MeasureUnit = a.PartItem.MeasureUnit,
                            ReqQty = a.UtilQty * reqParentQty,

                            RefPoSubId = refPoSubId,
                            RefPoNo = refPoNo,
                            PoQty = poQty,
                            JobOrderQty = reqParentQty,
                            CostId = CostId,
                            ProjectNo =ProjectNo 
                        })
                        .ToListAsync();

                    foreach (var child in children)
                    {
                        result.Add(child);
                        await AddChildrenAsync(child.ItemID, reqParentQty, refPoSubId, refPoNo, poQty, CostId, ProjectNo);
                    }
                }

                foreach (var assy in selectedAssys)
                {
                    await AddChildrenAsync(
                        assy.AssyItemId!.Value,
                        assy.ReqQty,
                        assy.RefPoSubId.GetValueOrDefault(),
                        assy.RefPoNo,
                        assy.PoQty,
                        assy.CostId,
                        assy.ProjectNo
                    );
                }

                var filtered = result.Where(r => r.categoryCode == 3 || r.categoryCode == 7).ToList();

                string fySuffix = FinancialYearHelper.GetFinancialYearSuffix(DateTime.Now);
                int nextNo = await GetPreviewJobNoAsync(fySuffix);

                var itemIds = filtered.Select(x => x.ItemID).Distinct().ToList();
                var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, null);

                var final = filtered.Select((x, index) => new JobOrderPreviewVM
                {
                    TempJobNo = $"{(nextNo + index).ToString("D3")}{fySuffix}",
                    SubAssyId = x.ItemID,
                    SubAssyCode = $"{x.ItemCode} - {x.ItemName}",
                    MeasureUnit = x.MeasureUnit ?? "",
                    UtilQty = x.UtilQty,
                    ReqQty = x.ReqQty,
                    StockQty = stockDict.ContainsKey(x.ItemID) ? stockDict[x.ItemID] : 0,
                    IsSelected = true,

                    RefPoSubId = x.RefPoSubId,
                    RefPoNo = x.RefPoNo,
                    PoQty = x.PoQty,
                    JobOrderQty= x.JobOrderQty,

                    CostId = x.CostId,
                    ProjectNo = x.ProjectNo
                    
                }).ToList();

                return final;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error while loading BOM for Job Order Preview");
                return new List<JobOrderPreviewVM>();
            }
        }

        public async Task<List<BOMItem>> GetBOMSubAssyByAssyIdAsync(int assyId)
        {
            var result = new List<BOMItem>();

            try
            {
                async Task AddChildrenAsync(int parentAssyId)
                {
                    var children = await _unitOfWork.AssmblyDefs.GetQueryable()
                        .Include(a => a.PartItem)
                        .Where(a => a.AssmblyID == parentAssyId && a.PartItem != null)
                        .Select(a => new BOMItem
                        {
                            Id = a.Id,
                            AssmblyID = a.AssmblyID,
                            ItemID = a.ItemId,
                            UtilQty = a.UtilQty,
                            ItemCode = a.PartItem.ItemCode,
                            ItemName = a.PartItem.ItemName,
                            MeasureUnit = a.PartItem.MeasureUnit
                        })
                        .ToListAsync();

                    foreach (var child in children)
                    {
                        if (result.Any(r => r.ItemID == child.ItemID))
                            continue;

                        result.Add(child);

                        await AddChildrenAsync(child.ItemID);
                    }
                }

                await AddChildrenAsync(assyId);

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error while loading BOM hierarchy for AssyId: {assyId}");
                return new List<BOMItem>();
            }
        }

        public async Task<List<int>> GetBomItemIdsWithCategory7Async(List<int> itemIds)
        {
            try
            {
                if (itemIds == null || !itemIds.Any())
                    return new List<int>();

                var result = await _unitOfWork.ItemRepositories.GetQueryable()
                    .Where(i => itemIds.Contains(i.ItemId) &&
                                i.CategoryCode == 7)
                    .Select(i => i.ItemId)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error while filtering BOM ItemIds with CategoryCode = 7");
                return new List<int>();
            }
        }


        public async Task<int?> GetJobIdByMfgPoAndItemIdAsync(int poId, int poSubId, int itemId)
        {
            try
            {
                var jobOrder = await _unitOfWork.JobOrders
                    .GetQueryable()
                    .Where(j =>
                        j.RefPoId == poId &&
                        j.RefPoSubId == poSubId &&
                        j.AssyId == itemId)
                    .Select(j => new { j.JobId })
                    .FirstOrDefaultAsync();

                return jobOrder?.JobId;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Error in GetJobIdByMfgPoAndItemIdAsync(poId: {poId}, poSubId: {poSubId}, itemId: {itemId})"
                );

                return null; // safe fallback
            }
        }


        public async Task<bool> HasProductionIssueForJobAsync(int itemId, int jobId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueAssySubs
                    .GetQueryable()
                    .AnyAsync(s => s.AssyId == itemId &&
                                   s.RefJobId == jobId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex,$"Error in HasProductionIssueForJobAsync (itemId: {itemId}, jobId: {jobId})");
                return false;
            }
        }



        public async Task<bool> IsItemAndRefPoExistsAsync(int assyItemId, int refPoId)
        {
            try
            {
                var exists = await _unitOfWork.JobOrders.GetQueryable()
                    .AnyAsync(x => x.AssyId == assyItemId && x.RefPoId == refPoId);

                return exists;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error checking ItemId and RefPoId for AssyItemId: {assyItemId}, RefPoId: {refPoId}");
                return false;
            }
        }

        public async Task<List<BOMItem>> GetBOMItemsByAssyIdAsync(int assyId)
        {
            return await _unitOfWork.AssmblyDefs.GetQueryable()
                .Where(x => x.AssmblyID == assyId && !x.Cancel)
                .OrderBy(x => x.SlNo)
                .Select(x => new BOMItem
                {
                    ItemID = x.ItemId,
                    UtilQty = x.UtilQty
                })
                .ToListAsync();
        }

        public async Task<int> GetPreviewJobNoAsync(string suffix)
        {
            var lastNo = await _unitOfWork.JobOrders.GetQueryable()
                .Where(x => x.Suffix == suffix)
                .OrderByDescending(x => x.JobId)
                .Select(x => x.JobNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastNo))
            {
                var parts = lastNo.Split("/");
                nextNumber = int.Parse(parts.Last()) + 1;
            }
            return nextNumber;
        }

        public async Task<(List<JobOrderVM> JobOrderVMs, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize)
        {
            var query = _unitOfWork.JobOrders.GetQueryable()
                .Include(x => x.Customer)
                .Include(x => x.JobOrderSubs)
                .AsNoTracking();

            int TotalCount = await query.CountAsync();

            var JobOrderVMs = await query
                .OrderByDescending(x => x.JobId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<JobOrderVM>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return (JobOrderVMs, TotalCount);
        }

        public async Task<List<JobOrderSubVM>> GetItemDetailsByAssySubAssyIdAsync(int assyId, decimal joQty)
        {
            var bomItems = await _unitOfWork.AssmblyDefs.GetQueryable()
                .Where(x => x.AssmblyID == assyId)
                .Include(x => x.PartItem)
                .ToListAsync();

            var itemIds = bomItems.Select(x => x.ItemId).Distinct().ToList();

            var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, null);

            var result = bomItems.Select((x, index) => new JobOrderSubVM
            {
                SlNo = index + 1,
                ItemId = x.ItemId,
                ItemCode = x.PartItem?.ItemCode,
                ItemName = x.PartItem?.ItemName,
                Measureunit = x.PartItem?.MeasureUnit,

                UtilQty = x.UtilQty,
                ReqQty = x.UtilQty * joQty,
                BalQty = x.UtilQty * joQty,

                stockQty = stockDict.TryGetValue(x.ItemId, out var stock) ? stock : 0,

                ItemCancel = false
            }).ToList();

            return result;
        }

        public async Task UpdateWoQtyToPO(int refPoSubId, decimal jobOrderQty)
        {
            try
            {
                var poItem = await _unitOfWork.MfgPoSubs.GetQueryable()
                                .FirstOrDefaultAsync(p => p.PoSubId == refPoSubId);

                if (poItem == null)
                    throw new Exception($"PO Sub Item not found for Id: {refPoSubId}");

                if (jobOrderQty <= 0)
                    return;

                poItem.WOBalQty -= jobOrderQty;

                if (poItem.WOBalQty < 0)
                    poItem.WOBalQty = 0;

                await _unitOfWork.MfgPoSubs.UpdateAsync(poItem);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex,
                    $"UpdateWoQtyToPO Failed - RefPoSubId:{refPoSubId}, Qty:{jobOrderQty}");
                throw;
            }
        }

        public async Task<bool> DeleteJobOrdersRecursiveAsync(List<int> jobIds)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                foreach (var jobId in jobIds)
                {
                    var jobOrder = await _unitOfWork.JobOrders
                        .GetQueryable()
                        .Include(e => e.JobOrderSubs)
                        .FirstOrDefaultAsync(e => e.JobId == jobId);

                    if (jobOrder == null)
                        continue;

                    await _unitOfWork.JobOrders.DeleteAsync(jobOrder);
                }

                

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "Failed recursive job order delete");
                return false;
            }
        }


        public async Task<bool> DeleteJobOrderByJobIdAsync(int jobId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var jobOrder = await _unitOfWork.JobOrders
                    .GetQueryable()
                    .Include(e => e.JobOrderSubs)
                    .FirstOrDefaultAsync(e => e.JobId == jobId);

                if (jobOrder == null)
                    return false;

                var changes = new StringBuilder();

                var isPOAssyItem = await _unitOfWork.MfgPoSubs.GetQueryable()
                                    .AnyAsync(p => p.PoId == jobOrder.RefPoId && p.ItemId == jobOrder.AssyId);

                if(isPOAssyItem)
                {
                    await UpdatePOWOBalQtyAsync(jobOrder.RefPoId, jobOrder.RefPoSubId, jobOrder.AssyId,jobOrder.JobOrderQty);
                }

                await _unitOfWork.JobOrders.DeleteAsync(jobOrder);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Job Order List",
                    action: $"Deleted Job Order: {jobOrder.JobNo}",
                    additionalInfo: $"Job Id: {jobOrder.JobId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Job Order. JobId: {jobId}");
                throw;
            }
        }

        public async Task UpdatePOWOBalQtyAsync(int? refPoId, int? refPoSubId, int? assyId, decimal jobQty)
        {
            if (!refPoId.HasValue || !assyId.HasValue)
                return;

            try
            {
                var poSub = await _unitOfWork.MfgPoSubs.GetQueryable()
                    .FirstOrDefaultAsync(p =>
                        p.PoId == refPoId.Value &&
                        (p.PoSubId == refPoSubId || p.ItemId == assyId.Value));

                if (poSub == null)
                {
                    await _logs.LogDeveloperInfo($"No matching PO Sub found for PoId={refPoId}, RefPoSubId={refPoSubId}, AssyId={assyId}");
                    return;
                }

                poSub.WOBalQty += jobQty;

                if (poSub.WOBalQty < 0)
                    poSub.WOBalQty = 0;

                await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                await _unitOfWork.SaveAsync();

                await _logs.LogDeveloperInfo($"Updated WO Balance Qty for PO ID: {refPoId}, Item ID: {assyId}, New BalQty: {poSub.WOBalQty}");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error updating WO Balance Qty for PoId={refPoId}, RefPoSubId={refPoSubId}, AssyId={assyId}");
                throw;
            }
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

        // Logging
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

        public async Task<IEnumerable<MfgPoVM>> GetAllPODetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.MfgPos.GetAllWithIncludeAsync(q => true,
                    q => q.Customer,
                    q => q.Currency,
                    q => q.PoType,
                    q => q.Consinee,
                    q => q.MfgPoSubs);
                return _mapper.Map<IEnumerable<MfgPoVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllPODetailsAsync");
                return Enumerable.Empty<MfgPoVM>();
            }
        }

        public async Task<bool> IsPoExists(int poId, int? assyId)
        {
            if (assyId == null)
                return false;

            try
            {
                var exists = await _unitOfWork.MfgPoSubs.GetQueryable()
                    .AnyAsync(j => j.PoId == poId && j.ItemId == assyId);

                return exists;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error checking PO existence for RefPoId: {poId}, AssyId: {assyId}");
                return false;
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteJobOrderAsync(int jobId)
        {
            try
            {
                var jobOrder = await _unitOfWork.JobOrders.GetQueryable().Where(j => j.JobId == jobId).FirstOrDefaultAsync();

                if (jobOrder == null)
                    return (true, "Job Order can be safely deleted.");

                bool hapProductionIssueAssyExists = await _unitOfWork.ProductionIssueAssySubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefJobId==jobOrder.JobId && qs.AssyId == jobOrder.AssyId);

                if (hapProductionIssueAssyExists)
                    return (false, "Cannot delete this Job Order as a Production Assembly Issue transaction exists.");

                return (true, "Job Order can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteJobOrderAsync for JobId: {jobId}");
                throw new Exception("Error checking Job Order delete eligibility", ex);
            }
        }

        public async Task<bool> HasAnyItemOrPoCancelAsync(int poId)
        {
            try
            {
                var isPoCancelled = await _unitOfWork.MfgPos
                    .AnyAsync(q => q.PoId == poId && q.PoCancl == true);

                var isItemCancelled = await _unitOfWork.MfgPoSubs
                    .AnyAsync(i => i.PoId == poId && i.ItemCancel == true);

                return isPoCancelled || isItemCancelled;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyItemOrPoCancelAsync for PoId: {poId}");
                throw;
            }
        }

        public async Task<bool> DeletePOByPOIdAsync(int poId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var po = await _unitOfWork.MfgPos
                    .GetQueryable()
                    .Include(e => e.MfgPoSubs)
                    .FirstOrDefaultAsync(e => e.PoId == poId);

                if (po == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in po.MfgPoSubs)
                {
                    if (sub.RefQuoteSubId > 0)
                    {
                        await AdjustPoWorkOrderBalanceAsync(sub.RefQuoteSubId, sub.Qty, 0, "PO Deletion");
                    }
                    else
                    {
                        await UpdateCostCenterAsync(sub.CostId, false, changes);
                    }
                }

                var deleted = await _unitOfWork.MfgPos.DeleteAsync(poId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Sales-Order List",
                    action: $"Deleted Po: {po.PONo}",
                    additionalInfo: $"Po Id: {po.PoId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete PO: {poId}");
                throw;
            }
        }

        public async Task<MfgPoVM?> GetPoByPoIdAsync(int poId)
        {
            try
            {
                var entity = await _unitOfWork.MfgPos.GetQueryable()
                    .Include(q => q.MfgPoSubs)
                    .Include(q => q.MfgPoSubs).ThenInclude(s => s.Item)
                    .Include(q => q.MfgPoSubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.Customer).ThenInclude(c => c.CustomerIndirects)
                    .Include(q => q.Currency)
                    .FirstOrDefaultAsync(q => q.PoId == poId);

                return _mapper.Map<MfgPoVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetPoByPoIdAsync({poId})");
                return null;
            }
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

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                  join q in _unitOfWork.MfgPos.GetQueryable() on qs.PoId equals q.PoId
                                  where qs.ItemId == itemId && q.CustId == custId
                                  orderby q.PoId descending
                                  select qs.UnitPrice)
                                    .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.PoSubId descending
                                      select qs.UnitPrice)
                                        .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.CustomerId == custId
                                      select isub.Rate)
                                        .FirstOrDefaultAsync();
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

        private async Task UpdateCostCenterAsync(int? costCenterId, bool assign, StringBuilder changes)
        {
            if (!costCenterId.HasValue || costCenterId == 0) return;

            var cost = await _unitOfWork.CostCenters.GetAsync(costCenterId.Value);
            if (cost != null && cost.AssToMfgPO != assign)
            {
                cost.AssToMfgPO = assign;
                await _unitOfWork.CostCenters.UpdateAsync(cost);
                await _unitOfWork.SaveAsync();
                changes.AppendLine($"CostCenter Updated - ProjectNo {cost.ProjectNo}: AssToMfgPo set to '{assign}'");
            }
        }
    }
}
