using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using IQSMART.Shared.Data.Production.ProductionComponent;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProuctionCompViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        //Stores
        public async Task<List<Store>> GetAllActiveStoresAsync()
        {
            var result = await _commonService.GetAllIssueStoresAsync();
            return result.ToList();
        }



        //Material Issue Operations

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
                    .Include(r => r.RouteCardSubs).ThenInclude(s => s.IncomingItem)
                    .Include(r => r.RouteCardSubs).ThenInclude(s => s.OutgoingItem)
                    .Include(r => r.RouteCardSubs).ThenInclude(s => s.Machine)
                    .Include(r => r.RouteCardSubs).ThenInclude(s => s.Process)
                    .Where(r => r.RcStatus < 2)
                    .ToListAsync();

                var finalList = new List<Dictionary<string, object>>();

                var allItemIds = routeCards
                    .SelectMany(r => r.RouteCardSubs)
                    .Where(s => s.ItemIdIn != null && s.BalQty > 0)
                    .Select(s => s.ItemIdIn!.Value)
                    .Distinct()
                    .ToList();

                var stockDict = await _stockManagerService
                    .GetStockForItemsAsync(allItemIds, storeId);

                foreach (var rc in routeCards)
                {
                    var subs = rc.RouteCardSubs
                        .Where(s => s.BalQty > 0 && s.ProcessStatus < 2)
                        .ToList();

                    var validSubs = GetCurrentHierarchySubs(subs);

                    foreach (var s in validSubs)
                    {
                        var stockQty = stockDict.TryGetValue(s.ItemIdIn!.Value, out var qty)
                            ? qty
                            : 0m;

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

                            ["ItemIdOut"] = s.ItemIdOut,
                            ["ItemCodeOut"] = s.OutgoingItem?.ItemCode ?? "",
                            ["ItemNameOut"] = s.OutgoingItem?.ItemName ?? "",
                            ["MeasureUnitOut"] = s.OutgoingItem?.MeasureUnit ?? "",

                            ["ProcessId"] = s.ProcessId,
                            ["ProcessName"] = s.Process?.ProcessName ?? "",

                            ["MachineId"] = s.MachineId,
                            ["MachineName"] = s.Machine?.MachineName ?? "",

                            ["Qty"] = Math.Round(s.BalQty, 3),
                            ["StockQty"] = Math.Round(stockQty, 3),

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
                throw new InvalidOperationException("Failed to retrieve open Route Card. Please try again.", ex);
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


        private void DetermineSavedMode(ProductionIssueCompVM vm)
        {
            if (vm.ProductionIssueCompSubVMs == null || !vm.ProductionIssueCompSubVMs.Any())
            {
                //vm.Mode = "Multiple";
                vm.IsMultipleMode = true;
                vm.IsSingleOutMode = false;
                vm.IsSingleInMode = false;
                return;
            }

            // Group by BaseSlNo
            var groups = vm.ProductionIssueCompSubVMs
                .GroupBy(x => x.BaseSlNo)
                .ToList();

            bool hasSingleOutPattern = false;
            bool hasSingleInPattern = false;

            foreach (var group in groups)
            {
                var outItems = group.Where(x => x.TranType == "OUT").ToList();
                var inItems = group.Where(x => x.TranType == "IN").ToList();

                if (outItems.Count == 1 && inItems.Count >= 1)
                {
                    hasSingleOutPattern = true;
                }
                else if (inItems.Count == 1 && outItems.Count >= 1)
                {
                    hasSingleInPattern = true;
                }
            }

            // Set mode
            if (hasSingleOutPattern && !hasSingleInPattern)
            {
                //vm.Mode = "SingleOut";
                vm.IsSingleOutMode = true;
                vm.IsSingleInMode = false;
                vm.IsMultipleMode = false;
            }
            else if (hasSingleInPattern && !hasSingleOutPattern)
            {
                //vm.Mode = "SingleIn";
                vm.IsSingleOutMode = false;
                vm.IsSingleInMode = true;
                vm.IsMultipleMode = false;
            }
            else
            {
                //vm.Mode = "Multiple";
                vm.IsSingleOutMode = false;
                vm.IsSingleInMode = false;
                vm.IsMultipleMode = true;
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

        public async Task<ProductionIssueCompSubVM?> GetSubItemDetailBysubConDCSubIdAsync(int issueSubId)
        {
            try
            {
                //return await _unitOfWork.ProductionIssueCompSubs
                //    .GetQueryable()
                //    .AsNoTracking()
                //    .AsSplitQuery()
                //    .Where(q => q.IssueSubId == issueSubId)
                //    .Select(q => new ProductionIssueCompSubVM
                //    {
                //        Qty = q.Qty,
                //        BalQty = q.BalQty
                //    })
                //    .FirstOrDefaultAsync();
                return null;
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


        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int VendorCode)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                //foreach (var itemId in itemIds.Distinct())
                //{
                //    decimal rate = 0;

                //    rate = await (from qs in _unitOfWork.PurchPoSubs.GetQueryable()
                //                  join q in _unitOfWork.PurchPos.GetQueryable() on qs.PoId equals q.PoId
                //                  where qs.ItemId == itemId && q.VendorCode == VendorCode
                //                  orderby q.PoId descending
                //                  select qs.UnitPrice)
                //                    .FirstOrDefaultAsync();

                //    if (rate == 0)
                //    {
                //        rate = await (from qs in _unitOfWork.PurchPoSubs.GetQueryable()
                //                      where qs.ItemId == itemId
                //                      orderby qs.PoSubId descending
                //                      select qs.UnitPrice)
                //                        .FirstOrDefaultAsync();
                //    }

                //    if (rate == 0)
                //    {
                //        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                //                      where isub.ItemId == itemId && isub.VendorId == VendorCode
                //                      select isub.Rate)
                //                        .FirstOrDefaultAsync();
                //    }

                //    if (rate == 0)
                //    {
                //        rate = await (from i in _unitOfWork.ItemRepositories.GetQueryable()
                //                      where i.ItemId == itemId
                //                      select i.Rate)
                //                        .FirstOrDefaultAsync();
                //    }

                //    result[itemId] = rate;
                //}

                //return result;
                return null;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for CustId: {VendorCode}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }


        public async Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId)
        {
            try
            {
                var result = await (
                    from p in _unitOfWork.MfgPos.GetQueryable()
                    join ps in _unitOfWork.MfgPoSubs.GetQueryable()
                        on p.PoId equals ps.PoId
                    where p.CustId == custId
                          && !p.PoTally
                          && !p.PoCancl
                          && !ps.ItemCancel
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
                        ps.Item.CategoryCode,
                        ps.Item.Category.CategoryName,

                        ps.BalQty,
                        ps.UnitPrice,
                        ps.DueDate,

                        CostCenterId = ps.CostId == 0 ? (int?)null : ps.CostId,
                        ProjectNo = ps.CostCenter != null ? ps.CostCenter.ProjectNo : null,
                        p.MainRemark
                    }
                ).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["PoSubId"] = r.PoSubId,
                    ["PoId"] = r.PoId,
                    ["IsOpenPo"] = r.IsOpenPO ? "Yes" : "No",
                    ["PoNo"] = $"{r.PONo}{r.Suffix}",
                    ["PoDate"] = r.PODate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,

                    ["CategoryCode"] = r.CategoryCode,
                    ["CategoryName"] = r.CategoryName,

                    ["Qty"] = r.BalQty,
                    ["BalQty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,
                    ["PoDuedate"] = r.DueDate,
                    ["CostCenterId"] = r.CostCenterId,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                    ["Remark"] = r.MainRemark ?? string.Empty
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching PO details for CustId: {custId}");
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
        private async Task<ProductionIssueComp> GetDcSubConWithDetailsAsync(int issueId)
        {
            return await _unitOfWork.ProductionIssueComps.GetQueryable()
                .Include(q => q.ProductionIssueCompSubs)
                .ThenInclude(s => s.IncomingItem)  // Include related item details
                .Include(q => q.ProductionIssueCompSubs)
                .ThenInclude(s => s.OutgoingItem)  // Include related out item details
                .FirstOrDefaultAsync(q => q.IssueId == issueId);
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
                        $"Deleted Item: {subitem.ItemCodeOut}",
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

        public async Task<(List<ProductionIssueCompVM> dcout, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.ProductionIssueComps.GetQueryable()
                .AsNoTracking()
                .Include(j => j.ProductionIssueCompSubs)
                .Include(j => j.StoreIssue)
                .AsQueryable();

            if (query == null)
                return (new List<ProductionIssueCompVM>(), 0);

            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = DynamicWhereBuilder.ApplyFilter(query, f.Key, f.Value);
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
        public async Task<List<AssemblyDefVM>> GetAssemblyItemsAsync(int assemblyId)
        {
            return await (
                from i in _unitOfWork.ItemRepositories.GetQueryable().AsNoTracking()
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



        public static class DynamicWhereBuilder
        {
            public static IQueryable<ProductionIssueComp> ApplyFilter(IQueryable<ProductionIssueComp> query, string field, object value)
            {
                if (value == null) return query;

                switch (field)
                {
                    case "IssueNo":
                        return query.Where(x => x.IssueNo.Contains(value.ToString()));
                    case "Customer":
                        return query.Where(x => x.Customer.CustName.Contains(value.ToString()));
                    //case "ItemCode":
                    //    return query.Where(x => x.DcSubConOutgoingSubs.Any(s => s.Item.ItemCode.Contains(value.ToString())));
                    //case "ItemName":
                    //    return query.Where(x => x.DcSubConOutgoingSubs.Any(s => s.Item.ItemName.Contains(value.ToString())));
                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(value.ToString()));

                    case "FromDate":
                        return query.Where(x => x.CreatedDate >= DateTime.Parse(value.ToString()));

                    case "ToDate":
                        return query.Where(x => x.CreatedDate <= DateTime.Parse(value.ToString()));
                }

                return query;
            }
        }
    }
}
