using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using IQSMART.Shared.Data.Production.ProductionComponent;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProuctionCompViewModel;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.BusinessLayer.BusinessService.ProductionService
{
    public class ProductionIssueCompService : IProductionIssueCompService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManagerService;
        public ProductionIssueCompService(
                 IUnitOfWork unitOfWork,
                 ICommonService commonService,
                 CurrentUserService userService,
                 IStockManagerService stockManagerService,
                 ILoggingService logs,
                 IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _stockManagerService = stockManagerService;
            _logs = logs;
            _mapper = mapper;

        }


        public async Task<Companydetails> GetCompanyDetailsAsync()
          => await _commonService.GetCompanyDetailsAsync();

        // 🔹 Vendors
        public async Task<CustomerVM?> GetCustomerByIdAsync(int CustId)
           => await _commonService.GetCustomerByIdAsync(CustId);

        public async Task<IEnumerable<CustomerVM>> SearchCustomers(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        // 🔹 Contacts
        public async Task<List<VendorContact>> GetContactPersonsVendorAsync(int Vendorcode)
            => await _commonService.GetContactPersonsVendorAsync(Vendorcode);

        public async Task<List<VendorInDirect>> GetConsigneeAddressesVendorAsync(int VendorCode)
           => await _commonService.GetConsigneeAddressesVendorAsync(VendorCode);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
           => await _commonService.GetItemByItemIdAsync(itemId);

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
           => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        // 🔹 Sores
        public async Task<List<Store>> GetAllAddStoresAsync()
            => (await _commonService.GetAllAddStoresAsync()).ToList();


        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
           => await _commonService.GetMappedStoreForFormAsync(formName);

        public async Task<decimal> GetAvailableStockByItemIdAsync(int itemId, int? storeId)
            => await _stockManagerService.GetStockForItemAsync(itemId, storeId);

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        //Stores
        public async Task<List<Store>> GetAllActiveStoresAsync()
        {
            var result = await _commonService.GetAllIssueStoresAsync();
            return result.ToList();
        }

        //Machines
        public Task<List<Machine>> GetAllActiveMachinesAsync()
            => _commonService.GetAllMachineAsync();

        //Stock
        public async Task<decimal> GetStockForItemsAsync(int itemId, int storeId)
        {
            return await _stockManagerService.GetStockForItemAsync(itemId, storeId);
        }


        //Material Issue Operations

        public async Task<decimal> GetRcItemBalQtyFromRcSubId(int rcSubId)
        {
            try
            {
                return await _unitOfWork.RouteCardSubs.GetQueryable()
                    .Where(e => e.RCSubId == rcSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for RcSubId: {rcSubId}");
                throw new InvalidOperationException("Failed to retrieve Route Card balance quantity.");
            }
        }

        public async Task<ProductionIssueCompSubVM?> GetProductionIssueSubItemDetailByIssueSubIdAsync(int issueSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(q => q.IssueSubId == issueSubId)
                    .Select(q => new ProductionIssueCompSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching production sub item detail for IssueSubId: {issueSubId}");
                throw new InvalidOperationException("Failed to retrieve production sub-item details.");
            }
        }

        public async Task<ProductionIssueCompVM?> GetProductionByIssueIdAsync(int issueId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                    .Include(q => q.StoreIssue)
                    .Include(q => q.Customer)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.Item)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.CostCenter)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.MfgPoSub)
                    .ThenInclude(s => s.MfgPo)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.ComponentRouteCardSub)
                    .ThenInclude(s => s.RouteCard)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.Process)
                    .Include(q => q.ProductionIssueCompSubs)
                    .ThenInclude(s => s.Machine)
                    .FirstOrDefaultAsync(q => q.IssueId == issueId);

                if (entity == null)
                    return null;

                var vm = _mapper.Map<ProductionIssueCompVM>(entity);

                var itemIds = vm.ProductionIssueCompSubVMs
                    .Where(s => s.ItemId.HasValue)
                    .Select(s => s.ItemId!.Value)
                    .Distinct()
                    .ToList();

                if (itemIds.Count > 0 && vm.StoreIssId.HasValue)
                {
                    var stockDict = await _stockManagerService.GetStockForItemsAsync(itemIds, vm.StoreIssId.Value);

                    foreach (var sub in vm.ProductionIssueCompSubVMs)
                    {
                        if (sub.ItemId.HasValue && stockDict.TryGetValue(sub.ItemId.Value, out var qty))
                            sub.StockQty = qty;
                        else
                            sub.StockQty = 0m;
                    }
                }
                return vm;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetProductionByIssueIdAsync({issueId})");
                return null;
            }
        }

        public async Task<int> GetPendingRcCountAsync()
        {
            return await _unitOfWork.RouteCards
                .GetQueryable()
                .Include(j => j.RouteCardSubs)
                .Where(j => j.RcStatus < 2)
                .CountAsync();
        }
        public async Task<string> GetMaterialIssueNumberAsync(string suffix)
        {
            try
            {
                var lastGrn = await _unitOfWork.ProductionIssueComps
                            .GetQueryable()
                            .Where(q => q.Suffix == suffix)
                            .OrderByDescending(q => q.IssueNo)
                            .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastGrn != null)
                {
                    var parts = lastGrn.IssueNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Material Issue number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Material Issue number.");
            }
        }

        public async Task<List<Dictionary<string, object>>> GetAllOpenRcAsync(int storeId)
        {
            try
            {
                var routeCards = await _unitOfWork.RouteCards.GetQueryable()
                    .Include(r => r.CostCenter)
                    .Include(r => r.RouteCardSubs)
                        .ThenInclude(s => s.IncomingItem)
                    .Include(r => r.RouteCardSubs)
                        .ThenInclude(s => s.OutgoingItem)
                    .Include(r => r.RouteCardSubs)
                        .ThenInclude(s => s.Machine)
                    .Include(r => r.RouteCardSubs)
                        .ThenInclude(s => s.Process)
                    .Where(r => r.RcStatus < 2)
                    .ToListAsync();

                var finalList = new List<Dictionary<string, object>>();

                var allItemIds = routeCards
                    .SelectMany(r => r.RouteCardSubs)
                    .Where(s => s.ItemIdOut.HasValue && s.BalQty > 0)
                    .Select(s => s.ItemIdOut!.Value)
                    .Distinct()
                    .ToList();

                var stockRateDict =
                    await _stockManagerService.GetStockRateForItemsAsync(allItemIds, storeId);

                foreach (var rc in routeCards)
                {
                    var subs = rc.RouteCardSubs
                        .Where(s => s.BalQty > 0 && s.ProcessStatus < 2)
                        .ToList();

                    var validSubs = GetCurrentHierarchySubs(subs);

                    foreach (var s in validSubs)
                    {
                        if (!s.ItemIdOut.HasValue)
                            continue;

                        decimal stockQty = 0m;

                        // ==========================================
                        // ✅ SEQ NO CHECK CORRECTLY ON SUB TABLE
                        // ==========================================
                        if (s.SeqNo == 1)
                        {
                            stockQty = await GetAvailableStockByItemIdAsync(
                                s.ItemIdOut.Value, storeId);
                        }
                        else
                        {
                            var sourceRcSubIds =
                                await GetIssueSourceRCSubIdsAsync(
                                    rc.RCId,
                                    s.SeqNo ?? 0,
                                    s.RCSubId);

                            foreach (var srcSubId in sourceRcSubIds)
                            {
                                stockQty += await GetAvailableStockByItemIdAndRcAndScreenAsync(
                                    s.ItemIdOut.Value,
                                    storeId,
                                    srcSubId,
                                    1);
                            }
                        }

                        var unitPrice = stockRateDict.TryGetValue(
                            s.ItemIdOut.Value, out var rate)
                            ? rate
                            : 0m;

                        var qtyIn = s.SeqNo == 1 ? rc.RcQty : s.BalQty;

                        finalList.Add(new Dictionary<string, object>
                        {
                            ["Selected"] = false,

                            ["RcId"] = rc.RCId,
                            ["RcSubId"] = s.RCSubId,
                            ["RefRCNo"] = $"{rc.RCNo}{rc.Suffix}",
                            ["RefRCDate"] = rc.RCDate,

                            ["ItemIdIn"] = s.ItemIdIn,
                            ["ItemCodeIn"] = s.IncomingItem?.ItemCode ?? "",
                            ["ItemNameIn"] = s.IncomingItem?.ItemName ?? "",
                            ["MeasureUnitIn"] = s.IncomingItem?.MeasureUnit ?? "",
                            ["QtyIn"] = Math.Round(qtyIn, 3),

                            ["ItemIdOut"] = s.ItemIdOut,
                            ["ItemCodeOut"] = s.OutgoingItem?.ItemCode ?? "",
                            ["ItemNameOut"] = s.OutgoingItem?.ItemName ?? "",
                            ["MeasureUnitOut"] = s.OutgoingItem?.MeasureUnit ?? "",

                            ["ProcessId"] = s.ProcessId,
                            ["ProcessName"] = s.Process?.ProcessName ?? "",

                            ["MachineId"] = s.MachineId,
                            ["MachineName"] = s.Machine?.MachineName ?? "",

                            ["QtyOut"] = Math.Round(s.BalQty, 3),
                            ["StockQty"] = Math.Round(stockQty, 3),
                            ["UnitPrice"] = Math.Round(unitPrice, 2),

                            ["ProcessCost"] = s.ProcessCost,

                            ["CostCenterId"] = rc.CostId,
                            ["CostCenter"] = rc.CostCenter?.ProjectNo ?? ""
                        });
                    }
                }

                return finalList;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching open Route Card");
                throw new InvalidOperationException(
                    "Failed to retrieve open Route Card. Please try again.", ex);
            }
        }

        public async Task<decimal> GetAvailableStockByItemIdAndRcAndScreenAsync(int itemId, int? storeId, int subItemRefId, int screenCode)
        {
            try
            {
                decimal availableStock = await _unitOfWork.StockAdds.GetQueryable()
                    .Where(x =>
                        x.ItemId == itemId &&
                        x.StoreId == storeId &&
                        x.SubItemRefID == subItemRefId &&
                        x.ScreenCode == screenCode)
                    .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                return availableStock;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetAvailableStockByItemIdAsync | ItemId={itemId}, StoreId={storeId}, RefId={subItemRefId}, ScreenCode={screenCode}");
                throw;
            }
        }

        private async Task<List<int>> GetIssueSourceRCSubIdsAsync(int rcId, int seqNo, int currentRcSubId)
        {
            var rcSubIds = new List<int>();

            // SAME SEQ (PARALLEL)
            var sameSeqIds = await GetRCSubIdsBySeqNoAsync(seqNo, rcId, currentRcSubId);
            if (sameSeqIds.Any())
                rcSubIds.AddRange(sameSeqIds);

            // PREVIOUS EFFECTIVE SEQ
            var prevSeqNo = await GetEffectivePreviousSeqNoAsync(rcId, seqNo);
            if (prevSeqNo.HasValue)
            {
                var prevIds = await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .Where(x => x.RCId == rcId &&
                        x.SeqNo == prevSeqNo.Value &&
                        !x.IsProcessSkip)
                    .Select(x => x.RCSubId)
                    .ToListAsync();

                rcSubIds.AddRange(prevIds);
            }

            return rcSubIds.Distinct().ToList();
        }

        private async Task<List<int>> GetRCSubIdsBySeqNoAsync(int seqNo, int rcId, int currentRcSubId)
        {
            return await _unitOfWork.RouteCardSubs
                .GetQueryable()
                .Where(x => x.RCId == rcId && x.SeqNo == seqNo && x.RCSubId != currentRcSubId)
                .Select(x => x.RCSubId)
                .ToListAsync();
        }

        private async Task<int?> GetEffectivePreviousSeqNoAsync(int rcId, int currentSeqNo)
        {
            try
            {
                var prevSeqNos = await _unitOfWork.RouteCardSubs.GetQueryable()
                    .Where(x => x.RCId == rcId && x.SeqNo < currentSeqNo)
                    .Select(x => x.SeqNo)
                    .Distinct()
                    .OrderByDescending(x => x)
                    .ToListAsync();

                foreach (var seq in prevSeqNos)
                {
                    bool allSkipped = await _unitOfWork.RouteCardSubs.GetQueryable()
                        .Where(x => x.RCId == rcId && x.SeqNo == seq)
                        .AllAsync(x => x.IsProcessSkip);

                    if (!allSkipped)
                        return seq;
                }

                return null;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error finding previous SeqNo for RCId={rcId}, currentSeqNo={currentSeqNo}");
                throw;
            }
        }



        private List<RouteCardSub> GetCurrentHierarchySubs(List<RouteCardSub> list)
        {
            if (!list.Any())
                return new List<RouteCardSub>();

            List<RouteCardSub> hierarchy = new();

            int? currentSeq =
                list.Where(x => x.ProcessStatus != 3)
                    .OrderBy(x => x.SeqNo)
                    .Select(x => x.SeqNo)
                    .FirstOrDefault()
                ??
                list.Where(x => x.BalQty > 0 && x.ProcessStatus != 3)
                    .OrderBy(x => x.SeqNo)
                    .Select(x => x.SeqNo)
                    .FirstOrDefault();

            if (currentSeq == null)
                return hierarchy;

            while (currentSeq != null)
            {
                var currentSeqProcesses = list
                    .Where(x => x.SeqNo == currentSeq && !x.IsProcessSkip)
                    .ToList();

                if (!currentSeqProcesses.Any())
                    break;

                hierarchy.AddRange(currentSeqProcesses);

                bool canMoveNext;

                if (currentSeqProcesses.Count == 1)
                {
                    canMoveNext = currentSeqProcesses[0].NextProcessQty > 0;
                }
                else
                {
                    var minNextQty = currentSeqProcesses.Min(x => x.NextProcessQty);
                    canMoveNext = minNextQty > 0;

                    if (canMoveNext)
                    {
                        hierarchy.RemoveAll(x => x.SeqNo == currentSeq);
                        hierarchy.AddRange(currentSeqProcesses.Where(x => x.NextProcessQty == minNextQty));
                    }
                }

                if (!canMoveNext)
                    break;

                var nextSeq = list
                    .Where(x => x.SeqNo > currentSeq)
                    .OrderBy(x => x.SeqNo)
                    .Select(x => x.SeqNo)
                    .FirstOrDefault();

                if (nextSeq == null)
                    break;

                bool allCompleted = list
                    .Where(x => x.SeqNo == nextSeq)
                    .All(x => x.ProcessStatus == 3);

                if (allCompleted)
                    break;

                currentSeq = nextSeq;
            }

            return hierarchy;
        }


        public async Task<ProductionIssueCompVM> UpsertProdIssueComp(ProductionIssueCompVM issueVM, int screenCode)
        {
            if (issueVM == null)
                throw new ArgumentNullException(nameof(issueVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionIssueComp entity;

                if (issueVM.IssueId == 0)
                {
                    entity = _mapper.Map<ProductionIssueComp>(issueVM);

                    var nextNumber = await _unitOfWork.ProductionIssueComps.GetLastIssueNoAsync(entity.Suffix);
                    entity.IssueNo = nextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.ProductionIssueCompSubs = issueVM.ProductionIssueCompSubVMs
                        .Select(s => _mapper.Map<ProductionIssueCompSub>(s))
                        .ToList();

                    await _unitOfWork.ProductionIssueComps.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.ProductionIssueCompSubs)
                    {
                        //if (sub.RefJobOrderSubId > 0)
                        //    await AdjustJobOrderBalanceAsync(sub.RefJobOrderSubId, 0, sub.IssueQty, "Production Issue Assembly create");

                        if(sub.TransType == "Out")
                        {
                            await _stockManagerService.IssueOrUpdateStockAsync(
                                sub.ItemId.Value,
                                entity.StoreIssId,
                                sub.Qty.GetValueOrDefault(),
                                sub.UnitPrice,
                                null,
                                screenCode,
                                sub.IssueSubId,
                                entity.IssueNo,
                                entity.IssueDate
                            );

                            if (sub.RcSubId > 0 && sub.TransType == "Out")
                            {
                                var routeCardProcess = await _unitOfWork.RouteCardSubs
                                                        .GetQueryable()
                                                        .Include(x => x.RouteCard)
                                                        .FirstOrDefaultAsync(x => x.RCSubId == sub.RcSubId)
                                                        ?? throw new Exception("Route Card Process not found");

                                routeCardProcess.IssuedQty += sub.Qty.GetValueOrDefault();
                                routeCardProcess.BalQty -= sub.Qty.GetValueOrDefault();

                                routeCardProcess.ProcessStatus = await GetProcessStatusAsync(routeCardProcess);

                                await _unitOfWork.RouteCardSubs.UpdateAsync(routeCardProcess);
                                await _unitOfWork.SaveAsync();
                            }
                        }
                    }

                    changes.AppendLine("Production Issue Assembly Created.");
                }

                else
                {
                    entity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                        .Include(q => q.ProductionIssueCompSubs)
                        .FirstOrDefaultAsync(q => q.IssueId == issueVM.IssueId)
                        ?? throw new InvalidOperationException("Production Issue Comp not found.");

                    var parentChanges = GetPropertyChanges(entity, issueVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(issueVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, issueVM.ProductionIssueCompSubVMs, changes, screenCode);

                    changes.AppendLine("Production Issue Component Updated.");
                }

                await _unitOfWork.SaveAsync();

                //await UpdatePoductionIssueAssyTallyStatusAsync(issueVM.IssueId);

                await LogChangesAsync(changes, issueVM.IssueId == 0 ? "Prouction Issue Component Created" : "Production Issue Component Updated");

                await transaction.CommitAsync();

                var savedEntity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                    .Include(q => q.StoreIssue)
                    .Include(q => q.ProductionIssueCompSubs)
                        .ThenInclude(s => s.Item)
                    .FirstOrDefaultAsync(q => q.IssueId == entity.IssueId);

                return _mapper.Map<ProductionIssueCompVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert production Issue Component: {issueVM.IssueNo}");
                throw new InvalidOperationException("Failed to save production Issue Component. All changes have been reverted.");
            }
        }

        private async Task<byte> GetProcessStatusAsync(RouteCardSub routeCardProcess)
        {
            try
            {
                if (routeCardProcess == null)
                    throw new ArgumentNullException(nameof(routeCardProcess));

                decimal balQty = routeCardProcess.BalQty;

                decimal accQty = routeCardProcess.AccQty;
                decimal rejQty = routeCardProcess.RejQty;
                decimal rewQty = routeCardProcess.RewQty;

                decimal issuedQty = routeCardProcess.IssuedQty;

                decimal usedQty = accQty + rejQty + rewQty;
                decimal compareQty = 0;

                // =========================
                // DETERMINE COMPARISON QTY
                // =========================
                if (routeCardProcess.SeqNo == 1)
                {
                    compareQty = routeCardProcess.RouteCard.RcQty;
                }
                else
                {
                    int? prevSeqNo = await GetEffectivePreviousSeqNoAsync(routeCardProcess.RCId, routeCardProcess.SeqNo.Value);

                    if (prevSeqNo == null)
                        return 0;

                    compareQty = await GetPrevSeqMinNextQtyAsync(routeCardProcess.RCId, prevSeqNo.Value);
                }

                // =========================
                // STATUS DECISION
                // =========================

                // Completed
                if (usedQty == compareQty && compareQty > 0 && balQty == 0)
                    return 3;

                // Partially Completed
                if ((rejQty > 0 || rewQty > 0) && balQty > 0)
                    return 2;

                // In Progress
                if ((usedQty > 0 || issuedQty > 0) && balQty > 0)
                    return 1;

                // Not Started
                return 0;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Failed to calculate Process Status | RCId: {routeCardProcess?.RCId}, " +
                    $"SeqNo: {routeCardProcess?.SeqNo}, " +
                    $"IssuedQty: {routeCardProcess?.IssuedQty}, " +
                    $"AccQty: {routeCardProcess?.AccQty}, " +
                    $"RejQty: {routeCardProcess?.RejQty}, " +
                    $"RewQty: {routeCardProcess?.RewQty}"
                );

                throw new InvalidOperationException("Failed to calculate process status. Please try again.", ex);
            }
        }

       

        // Get the MIN NextProcessQty of all non-skipped processes in previous SeqNo
        private async Task<decimal> GetPrevSeqMinNextQtyAsync(int rcId, int prevSeqNo)
        {
            try
            {
                var query = _unitOfWork.RouteCardSubs.GetQueryable()
                    .Where(x => x.RCId == rcId && x.SeqNo == prevSeqNo && !x.IsProcessSkip);

                if (!await query.AnyAsync())
                    return 0;

                return await query.MinAsync(x => x.NextProcessQty);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error calculating Min NextProcessQty for RCId={rcId}, prevSeqNo={prevSeqNo}");
                throw;
            }
        }


        public async Task<(List<ProductionIssueCompVM> issueCompVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
                    Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.ProductionIssueComps.GetQueryable()
                .Include(j => j.StoreIssue)
                .Include(j => j.ProductionIssueCompSubs)
                    .ThenInclude(s => s.Item)
                .Include(j => j.ProductionIssueCompSubs)
                    .ThenInclude(s => s.ComponentRouteCardSub)
                .Include(j => j.ProductionIssueCompSubs)
                    .ThenInclude(s => s.CostCenter)
                .AsQueryable();

            // Apply Dynamic Filters
            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = MaterialIssueFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.IssueId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Use AutoMapper
            var vmList = _mapper.Map<List<ProductionIssueCompVM>>(list);

            return (vmList, total);
        }

        public static class MaterialIssueFilterBuilder
        {
            public static IQueryable<ProductionIssueComp> ApplyFilter(
                IQueryable<ProductionIssueComp> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "IssueNo":
                        {
                            string input = val;
                            if (string.IsNullOrEmpty(input))
                                return query;

                            string part1 = input;
                            string part2 = "";

                            int slashIndex = input.IndexOf('/');

                            if (slashIndex > -1)
                            {
                                part1 = input.Substring(0, slashIndex).Trim();
                                part2 = input.Substring(slashIndex + 1).Trim(); // FIXED
                            }

                            return query.Where(x =>
                                (string.IsNullOrEmpty(part1) || x.IssueNo.StartsWith(part1)) &&
                                (string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }

                    case "RCNo":
                        {
                            string input = val;
                            if (string.IsNullOrEmpty(input))
                                return query;

                            string part1 = input;
                            string part2 = "";

                            int slashIndex = input.IndexOf('/');

                            if (slashIndex > -1)
                            {
                                part1 = input.Substring(0, slashIndex).Trim();
                                part2 = input.Substring(slashIndex + 1).Trim(); // FIXED
                            }

                            return query.Where(x =>
                                x.ProductionIssueCompSubs.Any(s =>
                                    (string.IsNullOrEmpty(part1) || s.ComponentRouteCardSub.RouteCard.RCNo.StartsWith(part1)) &&
                                    (string.IsNullOrEmpty(part2) || s.ComponentRouteCardSub.RouteCard.Suffix.Contains(part2))
                                )
                            );
                        }


                    case "ItemCode":
                        return query.Where(x => x.ProductionIssueCompSubs
                            .Any(s => s.Item.ItemCode.Contains(val)));

                    case "ItemName":
                        return query.Where(x => x.ProductionIssueCompSubs
                            .Any(s => s.Item.ItemName.Contains(val)));

                    case "Status":
                        return ApplyStatusFilter(query, val);

                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(val));

                    case "FromDate":
                        if (DateTime.TryParse(val, out var fromDate))
                            return query.Where(x => x.IssueDateNow >= fromDate);
                        break;

                    case "ToDate":
                        if (DateTime.TryParse(val, out var toDate))
                            return query.Where(x => x.IssueDateNow <= toDate);
                        break;
                }

                return query;
            }

            private static IQueryable<ProductionIssueComp> ApplyStatusFilter(
                IQueryable<ProductionIssueComp> query, string status)
            {
                return status switch
                {
                    "Completed" => query.Where(x => x.IssueTally == true),
                    "Pending" => query.Where(x => x.IssueTally == false),
                    _ => query
                };
            }
        }


        public async Task<bool> DeleteProdCompIssueByIssueIdAsync(int issueId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var productionIssueAssy = await _unitOfWork.ProductionIssueComps
                    .GetQueryable()
                    .Include(e => e.ProductionIssueCompSubs)
                    .FirstOrDefaultAsync(e => e.IssueId == issueId);

                if (productionIssueAssy == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in productionIssueAssy.ProductionIssueCompSubs)
                {
                    //if (sub.RefJobOrderSubId > 0)
                    //{
                    //    await AdjustJobOrderBalanceAsync(sub.RefJobOrderSubId, sub.IssueQty, 0, "Production Issue Assembly Deletion");
                    //}
                    //await DeleteStockIssueAndTrackAsync(sub.IssueSubId, sub.ItemId, screenCode);
                }

                var ProductionIssueComp = await _unitOfWork.ProductionIssueComps.GetAsync(issueId);
                await _unitOfWork.ProductionIssueComps.DeleteAsync(ProductionIssueComp);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Production Issue Component",
                    action: $"Deleted Issue no: {ProductionIssueComp.IssueNo}",
                    additionalInfo: $"Issue Id: {ProductionIssueComp.IssueId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Production Issue Component: {issueId}");
                throw;
            }
        }














        public async Task<ProductionIssueCompVM?> GetDcSubConByIdAsync(int issueId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                            .AsNoTracking()
                            .AsSplitQuery()
                            .Include(q => q.ProductionIssueCompSubs)
                            .FirstOrDefaultAsync(q => q.IssueId == issueId);

                return _mapper.Map<ProductionIssueCompVM?>(entity);

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetDcSubConByIdAsync({issueId})");
                return null;
            }
        }

        public async Task<int> GetPendingPoCountAsync(int CustId)
        {
            //return await _unitOfWork.MfgPos
            //             .GetQueryable()
            //             .Where(p =>
            //                 p.CustId == CustId &&
            //                 p.PoTally == false &&
            //                 (p.PoCancl == false || p.PoCancl == null) &&
            //                 p.Authorized == true &&
            //                 p.PurchORSubCon == false &&
            //                 p.IsOpenPO == false && p.PurchPoShortClose == false &&
            //                 p.PurchPoSubs.Any(ps =>
            //                     (ps.ItemCancel == false || ps.ItemCancel == null) &&
            //                     ps.BalQty > 0
            //                 )
            //             )
            //             .CountAsync();
            return 0;

        }

        public async Task<decimal> GetPoItemBalQtyFromPoSubId(int poSubId)
        {
            try
            {
                //return await _unitOfWork.PurchPoSubs.GetQueryable()
                //    .Where(e => e.PoSubId == poSubId)
                //    .Select(e => e.BalQty)
                //    .FirstOrDefaultAsync();

                return 0;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for MfgPoSubId: {poSubId}");
                throw new InvalidOperationException("Failed to retrieve PO balance quantity.");
            }
        }

        public async Task<ProductionIssueCompSubVM?> GetSubItemDetailByIssueIdAsync(int issueSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Where(q => q.IssueSubId == issueSubId)
                    .Select(q => new ProductionIssueCompSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Dc sub item detail for IssueSubId: {issueSubId}");
                throw new InvalidOperationException("Failed to retrieve DC sub-item details.");
            }
        }

        public async Task<List<ProductionIssueCompSubVM>> GetDcSubConByDcidAsync(int issueId)
        {
            try
            {
                var subs = await _unitOfWork.ProductionIssueCompSubs
                                .GetQueryable()
                                .Where(s => s.IssueId == issueId)
                                .OrderBy(s => s.SlNo)
                                .ProjectTo<ProductionIssueCompSubVM>(_mapper.ConfigurationProvider)
                                .AsNoTracking()
                                .ToListAsync();
                return subs;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Purchase GRN items for IssueId: {issueId}");
                throw new InvalidOperationException("Failed to retrieve Purchase GRN sub-items. Please try again.");
            }
        }


        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int? custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                var distinctItemIds = itemIds.Distinct().ToList();

                foreach (var itemId in distinctItemIds)
                {
                    decimal rate = 0;

                    // 1️⃣ Last Issue price (Customer specific IF custId exists)
                    var issueQuery =
                        from qs in _unitOfWork.ProductionIssueCompSubs.GetQueryable()
                        join q in _unitOfWork.ProductionIssueComps.GetQueryable()
                            on qs.IssueId equals q.IssueId
                        where qs.ItemId == itemId
                        select new { qs.UnitPrice, q.CustId, q.IssueId };

                    if (custId.HasValue)
                        issueQuery = issueQuery.Where(x => x.CustId == custId);

                    rate = await issueQuery
                        .OrderByDescending(x => x.IssueId)
                        .Select(x => x.UnitPrice)
                        .FirstOrDefaultAsync();

                    // 2️⃣ Last Issue price (ANY customer)
                    if (rate == 0)
                    {
                        rate = await _unitOfWork.ProductionIssueCompSubs.GetQueryable()
                            .Where(x => x.ItemId == itemId)
                            .OrderByDescending(x => x.IssueSubId)
                            .Select(x => x.UnitPrice)
                            .FirstOrDefaultAsync();
                    }

                    // 3️⃣ Customer Item Master rate
                    if (rate == 0 && custId.HasValue)
                    {
                        rate = await _unitOfWork.ItemSubs.GetQueryable()
                            .Where(x => x.ItemId == itemId && x.CustomerId == custId)
                            .Select(x => x.Rate)
                            .FirstOrDefaultAsync();
                    }

                    // 4️⃣ Item Master default rate
                    if (rate == 0)
                    {
                        rate = await _unitOfWork.ItemRepositories.GetQueryable()
                            .Where(x => x.ItemId == itemId)
                            .Select(x => x.Rate)
                            .FirstOrDefaultAsync();
                    }

                    result[itemId] = rate;
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Error fetching bulk last unit prices. CustId: {custId?.ToString() ?? "NULL"}"
                );

                throw new InvalidOperationException(
                    "Failed to fetch last unit prices. Please try again."
                );
            }
        }



        public async Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId, int? storeId)
        {
            try
            {
                // 1️⃣ Fetch PO data
                var poData = await (
                    from p in _unitOfWork.MfgPos.GetQueryable()
                    join ps in _unitOfWork.MfgPoSubs.GetQueryable()
                        on p.PoId equals ps.PoId
                    where p.CustId == custId
                          && !p.PoTally
                          && !p.PoCancl
                          && !ps.ItemCancel
                          && ps.ProdCompBalQty > 0
                    select new
                    {
                        ps.PoSubId,
                        p.PoId,
                        p.IsOpenPO,
                        p.PONo,
                        p.Suffix,
                        p.PODate,

                        ps.ItemId,
                        ps.Item.ItemCode,
                        ps.Item.ItemName,
                        ps.Item.MeasureUnit,

                        ps.ProdCompBalQty,
                        ps.UnitPrice,
                        ps.DueDate,

                        CostCenterId = ps.CostId == 0 ? (int?)null : ps.CostId,
                        ProjectNo = ps.CostCenter != null ? ps.CostCenter.ProjectNo : null,
                        p.MainRemark
                    }
                ).ToListAsync();

                if (!poData.Any())
                    return new List<Dictionary<string, object>>();

                // 2️⃣ Fetch stock for all PO items (single call)
                var itemIds = poData
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

                var stockMap = await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);

                // 3️⃣ Merge PO + Stock
                var result = poData.Select(r =>
                {
                    stockMap.TryGetValue(r.ItemId, out var stockQty);

                    return new Dictionary<string, object>
                    {
                        ["Selected"] = false,
                        ["PoSubId"] = r.PoSubId,
                        ["PoId"] = r.PoId,
                        ["IsOpenPo"] = r.IsOpenPO ? "Yes" : "No",
                        ["TransType"] = "In",

                        ["PoNo"] = $"{r.PONo}{r.Suffix}",
                        ["PoDate"] = r.PODate,

                        ["ItemId"] = r.ItemId,
                        ["ItemCode"] = r.ItemCode ?? string.Empty,
                        ["ItemName"] = r.ItemName ?? string.Empty,
                        ["UOM"] = r.MeasureUnit ?? string.Empty,

                        ["Qty"] = r.ProdCompBalQty,
                        ["BalQty"] = r.ProdCompBalQty,
                        ["UnitPrice"] = r.UnitPrice,
                        ["PoDuedate"] = r.DueDate,

                        ["StockQty"] = stockQty, // 🔥 HERE
                        ["CostCenterId"] = r.CostCenterId,
                        ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                        ["Remark"] = r.MainRemark ?? string.Empty
                    };
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Error fetching PO details for CustId: {custId}, StoreId: {storeId}"
                );

                throw new InvalidOperationException(
                    "Failed to retrieve PO details. Please try again.", ex);
            }
        }



        public async Task<bool> IsOpenPoAsync(int poSubId)
        {
            //return await _unitOfWork.PurchPoSubs
            //    .GetQueryable()
            //    .Where(s => s.PoSubId == poSubId)
            //    .Join(_unitOfWork.PurchPos.GetQueryable(),
            //          sub => sub.PoId,
            //          po => po.PoId,
            //          (sub, po) => po.IsOpenPO)
            //    .FirstOrDefaultAsync();
            return false;
        }


        public async Task<ProductionIssueCompVM> UpsertDcSubConAsync(ProductionIssueCompVM compVM, int screenCode)
        {
            if (compVM == null)
                throw new ArgumentNullException(nameof(compVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionIssueComp entity;

                if (compVM.IssueId == 0)
                {

                    // Map from VM to Entity
                    entity = _mapper.Map<ProductionIssueComp>(compVM);
                    // ========== CREATE NEW ==========
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.ProductionIssueCompSubs = compVM.ProductionIssueCompSubVMs.Select(s => _mapper.Map<ProductionIssueCompSub>(s)).ToList();

                    await _unitOfWork.ProductionIssueComps.CreateAsync(entity);

                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.ProductionIssueCompSubs)
                    {
                    //    if (sub.RefPoSubId > 0)
                    //    {
                    //        await AdjustPoSubBalanceAsync(sub.RefPoSubId, 0, sub.Qty ?? 0, "DcSubConOutgoing Creation");
                    //    }
                    //    await _stockManagerService.IssueStockAsync(sub.ItemIdOut.Value, entity.StoreIssId ?? 0, (sub.QtyOut ?? 0), sub.UnitPrice.Value,
                    //                                                      sub.BatchNumber, screenCode, sub.DcSubConId, entity.DcNo, entity.DCDate, true);
                    }
                    changes.AppendLine("Purchase GRN Created.");
                }
                else
                {
                    // ========== UPDATE EXISTING ==========
                    entity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                           .Include(q => q.ProductionIssueCompSubs)
                           .FirstOrDefaultAsync(q => q.IssueId == compVM.IssueId)
                           ?? throw new InvalidOperationException("DcSubConOutgoing found.");

                    var parentChanges = GetPropertyChanges(entity, compVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(compVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;
                    entity.NoOfItems = entity.ProductionIssueCompSubs.Count();
                    await HandleChildUpdatesAsync(entity, compVM.ProductionIssueCompSubVMs, changes, screenCode);

                    changes.AppendLine("DcSubConOutgoing  Updated."); ;
                }
                await _unitOfWork.SaveAsync();
                await UpdateDcTallyStatusAsync(compVM.IssueId);
                await transaction.CommitAsync();

                await LogChangesAsync(changes, compVM.IssueId == 0 ? "DcSubConOutgoing  Created" : "DcSubConOutgoing  Updated");

                var savedEntity = await _unitOfWork.ProductionIssueComps.GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(q => q.ProductionIssueCompSubs)
                    .Include(q => q.StoreIssue)
                    .FirstOrDefaultAsync(q => q.IssueId == entity.IssueId);

                return _mapper.Map<ProductionIssueCompVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert DcSubConOutgoing Issue No: {compVM.IssueNo}");
                throw new InvalidOperationException($"Failed to save DcSubConOutgoing. Error: {ex.Message}");
            }
        }


        private async Task HandleChildUpdatesAsync(ProductionIssueComp existingComp, List<ProductionIssueCompSubVM> incomingSubVMs, StringBuilder changes, int screenCode)
        {
            //var existingSubIds = existingGRN.DcSubConOutgoingSubs.Select(s => s.DcSubConId).ToHashSet();
            //var incomingSubIds = incomingSubVMs.Select(s => s.DcSubConId).ToHashSet();

            //// DELETE removed children
            //foreach (var sub in existingGRN.DcSubConOutgoingSubs.Where(s => !incomingSubIds.Contains(s.DcSubConId)).ToList())
            //{

            //    await DeleteStockAddAsync(sub.DcSubConId, sub.ItemId ?? 0, screenCode, existingGRN.DcNo);

            //    changes.AppendLine($"Child Deleted - GRNSubId: {sub.DcSubConId}, Item: {sub.Item}");
            //    await _unitOfWork.DcSubConOutgoingSubs.DeleteAsync(sub.DcSubConId);
            //    await _unitOfWork.SaveAsync();

            //    if (sub.RefPoSubId > 0)
            //    {
            //        await AdjustPoSubBalanceAsync(sub.RefPoSubId, sub.Qty ?? 0, 0, "GRN Deletion");
            //    }

            //}

            //// ADD or UPDATE children
            //foreach (var subVM in incomingSubVMs)
            //{
            //    decimal.TryParse((subVM.Qty).ToString(), out decimal qty);
            //    if (subVM.DcSubConId == 0)
            //    {
            //        var newSub = _mapper.Map<DcSubConOutgoingSub>(subVM);
            //        newSub.DcId = existingGRN.DcId;
            //        await _unitOfWork.DcSubConOutgoingSubs.CreateAsync(newSub);
            //        await _unitOfWork.SaveAsync();

            //        changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
            //        if (subVM.RefPoSubId > 0)
            //        {
            //            await AdjustPoSubBalanceAsync(subVM.RefPoSubId, 0, subVM.Qty ?? 0, "GRN Creation");
            //        }

            //        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId ?? 0, existingGRN.StoreIssId.Value, qty,
            //               subVM.UnitPrice ?? 0, $"GRN-{subVM.DcId}", screenCode, newSub.DcSubConId, existingGRN.DcNo, existingGRN.DCDate, null);
            //    }
            //    else
            //    {
            //        var existingSub = existingGRN.DcSubConOutgoingSubs.FirstOrDefault(s => s.DcSubConId == subVM.DcSubConId);
            //        if (existingSub != null)
            //        {
            //            //if ((existingSub.CostId != subVM.CostId) && (existingSub.RefPoSubId == null || existingSub.RefPoSubId == 0))
            //            //    await UpdateCostCenterAsync(existingSub.CostId, false, changes);
            //            await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId ?? 0, existingGRN.StoreIssId.Value, qty,
            //               subVM.UnitPrice ?? 0, $"GRN-{subVM.DcId}", screenCode, subVM.DcSubConId, existingGRN.DcNo, existingGRN.DCDate, null);

            //            if (subVM.RefPoSubId > 0)
            //                await AdjustPoSubBalanceAsync(subVM.RefPoSubId, existingSub.Qty ?? 0, subVM.Qty ?? 0, "GRN Update");

            //            //if ((subVM.CostId > 0) && (subVM.RefPoSubId == null || subVM.RefPoSubId == 0))
            //            //    await UpdateCostCenterAsync(subVM.CostId, true, changes);

            //            var subChanges = GetPropertyChanges(existingSub, subVM);
            //            if (!string.IsNullOrEmpty(subChanges))
            //                changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

            //            _mapper.Map(subVM, existingSub);
            //        }
            //    }
            //}
        }

        public async Task UpdateDcTallyStatusAsync(int grnId)
        {
            //try
            //{
            //    decimal totalBalQty = await _unitOfWork.DcSubConOutgoingSubs
            //        .GetQueryable()
            //        .Where(x => x.DcId == grnId && !x.ItemCancel)
            //        .SumAsync(x => (decimal?)x.BalQty) ?? 0;

            //    var quotation = await _unitOfWork.DcSubConOutgoings.GetAsync(grnId);
            //    if (quotation == null)
            //        return;

            //    quotation.DcTally = (totalBalQty == 0);

            //    await _unitOfWork.DcSubConOutgoings.UpdateAsync(quotation);
            //    await _unitOfWork.SaveAsync();
            //}
            //catch (Exception ex)
            //{
            //    await _logs.LogDeveloperError(ex, $"[UpdateGRNTallyStatusAsync] Error updating GRN:- {grnId}");
            //    throw new InvalidOperationException("Failed to update Purchase GRN Tally status. Please contact support.");
            //}
        }

        private async Task AdjustPoSubBalanceAsync(int? refPoSubId, decimal oldQty, decimal newQty, string context)
        {
            //try
            //{
            //    if (!refPoSubId.HasValue || refPoSubId == 0) return;

            //    var isOpenPo = await _unitOfWork.PurchPoSubs
            //                    .GetQueryable()
            //                    .Where(s => s.PoSubId == refPoSubId)
            //                    .Join(_unitOfWork.PurchPos.GetQueryable(),
            //                            sub => sub.PoId,
            //                            po => po.PoId,
            //                            (sub, po) => po.IsOpenPO)
            //                    .FirstOrDefaultAsync();

            //    if (!isOpenPo)
            //    {
            //        var poSub = await _unitOfWork.PurchPoSubs.GetAsync(refPoSubId.Value);
            //        if (poSub == null) return;

            //        if (oldQty > 0)
            //            poSub.BalQty += oldQty;

            //        if (newQty > poSub.BalQty)
            //            throw new InvalidOperationException($"{context}: Qty cannot exceed Quote BalQty.");

            //        if (newQty > 0)
            //            poSub.BalQty -= newQty;

            //        await _unitOfWork.PurchPoSubs.UpdateAsync(poSub);
            //        await _unitOfWork.SaveAsync();

            //        // ✅ Calculate total BalQty for the parent PO
            //        var totalBalQty = await _unitOfWork.PurchPoSubs
            //            .GetQueryable()
            //            .Where(e => e.PoId == poSub.PoId)
            //            .SumAsync(e => e.BalQty);

            //        var po = await _unitOfWork.PurchPos.GetAsync(poSub.PoId);
            //        if (po != null)
            //        {
            //            po.PoTally = (totalBalQty == 0); // Tally only if all BalQty consumed
            //            await _unitOfWork.PurchPos.UpdateAsync(po);
            //            await _unitOfWork.SaveAsync();
            //        }
            //    }

            //}
            //catch (InvalidOperationException ex)
            //{
            //    await _logs.LogDeveloperError(ex, $"[AdjustPOBalance] Validation failed in {context}");
            //    throw; // rethrow so UI/business logic can show proper error
            //}
            //catch (Exception ex)
            //{
            //    await _logs.LogDeveloperError(ex, $"[AdjustPoBalance] Unexpected error in {context}");
            //    throw new InvalidOperationException("Failed to adjust Po balance. Please contact support.");
            //}
        }
        // Get property changes for logging
        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
        {
            try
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
            catch (Exception ex)
            {

                _logs.LogDeveloperError(ex, $"Failed to GetPropertyChanges in Purchase GRN");
                return null;
            }
        }
        // Logging
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            try
            {
                if (changes.Length == 0) return;

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Purchase GRN",
                    action: action,
                    additionalInfo: changes.ToString()
                );

            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, $"Failed to LogChangesAsync in Purchase GRN");
            }
        }

        private async Task DeleteStockAddAsync(int GRNSubId, int itemId, int screenCode, string refNo)
        {
            var addIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == GRNSubId && s.ItemId == itemId && s.ScreenCode == screenCode && s.RefNo == refNo)
                .Select(s => s.AddId)
                .ToListAsync();

            foreach (var addId in addIds)
            {
                if (addId > 0)
                    await _stockManagerService.DeleteStockAddAsync(addId);
            }
            //await _unitOfWork.SaveAsync();
        }

        public async Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                //var grn = await _unitOfWork.PurchaseGRNs
                //    .GetQueryable()
                //    .Include(e => e.PurchaseGRNSubs)
                //    .FirstOrDefaultAsync(e => e.GRNId == GRNId);

                //if (grn == null)
                //    return false;

                //var changes = new StringBuilder();

                //foreach (var sub in grn.PurchaseGRNSubs)
                //{
                //    if (sub.RefPoSubId > 0)
                //    {
                //        await AdjustPoSubBalanceAsync(sub.RefPoSubId, sub.Qty, 0, "GRN Deletion");
                //    }
                //    await DeleteStockAddAsync(sub.GRNSubId, sub.ItemId, screenCode, grn.GRNNo);

                //}

                //var deleted = await _unitOfWork.PurchaseGRNs.DeleteAsync(GRNId);
                //if (!deleted) return false;

                //await _unitOfWork.SaveAsync();
                //await transaction.CommitAsync();

                //await _logs.LogUserAction(
                //    UserName: await _currentUserService.GetUsernameAsync(),
                //    Machine: _currentUserService.MachineName,
                //    IP_Address: _currentUserService.IpAddress,
                //    screen: "Purchase GRN",
                //    action: $"Deleted GRN: {grn.GRNNo}",
                //    additionalInfo: $"GRN Id: {grn.GRNId}\n{changes}"
                //);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete GRN: {GRNId}");
                throw;
            }
        }

        public async Task<(bool CanDelete, string Message)> ToCheck_Stock_Qty_Issued(int GRNId, int screenCode, string refNo)
        {
            try
            {
                //var GRNSubIds = await _unitOfWork.PurchaseGRNSubs
                //    .GetQueryable()
                //    .Where(s => s.GRNId == GRNId)
                //    .Select(s => s.GRNSubId)
                //    .ToListAsync();

                //var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                //    .Where(sa =>
                //        GRNSubIds.Contains(sa.SubItemRefID) &&
                //        sa.ScreenCode == screenCode && sa.RefNo == refNo &&
                //        sa.BalQty < sa.AddQty)
                //    .AnyAsync();

                //if (usedStock)
                //    return (false, "Cannot delete Purchase GRN. Some sub-items have already been transacted/issued.");

                return (true, "Purchase GRN can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in ToCheck_Stock_Qty_Issued for GRNId: {GRNId}");
                throw new Exception("Error checking PurchaseGRN delete eligibility", ex);
            }
        }

       

        private async Task ValidatePurchasePoBalanceBeforeRevertAsync(ProductionIssueCompSub sub)
        {
            //if (sub.RefPoSubId.GetValueOrDefault() <= 0)
            //    return;

            //var entity = await _unitOfWork.PurchPoSubs.GetAsync(sub.RefPoSubId.Value);



            //if (entity == null)
            //    throw new InvalidOperationException($"enquiry not found for RefEnqSubId: {sub.RefPoSubId}");

            //decimal balQty = entity.BalQty;   // ✅ handle nullable
            //decimal qty = (decimal)sub.Qty;

            //if (balQty < qty)
            //{
            //    throw new InvalidOperationException(
            //        $"Cannot revert because PO balance ({entity.BalQty}) is less than required quantity ({sub.Qty})."
            //    );
            //}
        }

        public async Task DeleteAndResequenceAsync(ProductionIssueCompSubVM subitem, ProductionIssueCompVM compIssueVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.IssueSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.ProductionIssueCompSubs.GetAsync(subitem.IssueSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    //if (entity.RefPoSubId > 0)
                    //{
                    //    await AdjustPoSubBalanceAsync(subitem.RefPoSubId, entity.Qty ?? 0, 0, "GRN Deletion");
                    //}
                    //else
                    //{
                    //    await UpdateCostCenterAsync(subitem.CostId, false, changes);
                    //}

                    // Delete from DB
                    await _unitOfWork.ProductionIssueCompSubs.DeleteAsync(entity.IssueSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "DcSubConOut",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"DcNo No: {compIssueVM?.IssueNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    compIssueVM.ProductionIssueCompSubVMs.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.IssueId == compIssueVM.IssueId)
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

       
        //Auot Generated Purchase SCN


        public async Task<(List<ProductionIssueCompVM> dcout, int totalCount)> GetPagedDcSubConOutAsync(int pageNumber, int pageSize, string search)
        {

            var query = _unitOfWork.ProductionIssueComps
                        .GetQueryable()
                        .AsNoTracking()
                        .AsSplitQuery()
                        .Include(q => q.ProductionIssueCompSubs)
                        //.Include(q => q.Vendor)
                        .Include(q => q.StoreIssue);

            // ✅ Get total count (fast, SQL COUNT(*))
            int totalCount = await query.CountAsync();

            // ✅ Fetch only required records with pagination
            var entities = await query
                .OrderByDescending(i => i.IssueId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ✅ Map in-memory (fast, avoids huge SQL)
            var data = _mapper.Map<List<ProductionIssueCompVM>>(entities);

            return (data, totalCount);
        }

       

        public async Task<List<AssemblyDefVM>> GetAssemblyItemsAsync(int assemblyId)
        {
            return await (from i in _unitOfWork.ItemRepositories.GetQueryable().AsNoTracking()
                join a in _unitOfWork.AssmblyDefs.GetQueryable().AsNoTracking()
                on i.ItemId equals a.ItemId
                where a.AssmblyID == assemblyId
                select new AssemblyDefVM
                {
                    ItemId = i.ItemId,
                    PartItemCode = i.ItemCode,
                    PartItemName = i.ItemName,
                    UtilQty = a.UtilQty
                }
            ).ToListAsync();
        }


       
    }
}
