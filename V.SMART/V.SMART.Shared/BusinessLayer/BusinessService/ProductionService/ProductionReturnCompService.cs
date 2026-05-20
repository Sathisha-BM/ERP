using AutoMapper;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using V.SMART.Shared.Data.Master.Accounts;
using V.SMART.Shared.Data.Master.Company_Module;
using V.SMART.Shared.Data.Master.General;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Data.Master.MasterScreeenManagement_Module;
using V.SMART.Shared.Data.Planning.ComponentRouteCard;
using V.SMART.Shared.Data.Production.ProductionComponent;
using V.SMART.Shared.Data.Production.ProductionReturnGrnAssy;
using V.SMART.Shared.Data.Production.ProductionSCNAssembly;
using V.SMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using V.SMART.Shared.ViewModels.ProductionViewModel.ProductionReturnAssyViewModel;
using V.SMART.Shared.ViewModels.ProductionViewModel.ProuctionCompViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.ReportViewModel.ProdCompStatusVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ProductionService
{
    public class ProductionReturnCompService : IProductionReturnCompService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly IStockManagerService _stockManagerService;
        private readonly IProductionSCNAssyservice _productionSCNAssyService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public ProductionReturnCompService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            IStockManagerService stockManagerService,
            IProductionSCNAssyservice productionSCNAssyService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _productionSCNAssyService = productionSCNAssyService;
            _stockManagerService = stockManagerService;
            _logs = logs;
            _mapper = mapper;
        }


        // 🔹 Customers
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

        //Stores
        public async Task<List<Store>> GetAllActiveStoresAsync()
        {
            var result = await _commonService.GetAllAddStoresAsync();
            return result.ToList();
        }

        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        public async Task<IEnumerable<CustomerVM>> SearchCustomers(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        //Machines
        public Task<List<Machine>> GetAllActiveMachinesAsync()
            => _commonService.GetAllMachineAsync();

        // 🔹 Production Return operations
        public async Task<List<Dictionary<string, object>>> GetPoDetailsByCustId(int custId)
        {
            try
            {
                // 1️⃣ Fetch PO data
                var poData = await (
                    from p in _unitOfWork.MfgPos.GetQueryable()
                    join ps in _unitOfWork.MfgPoSubs.GetQueryable()
                        on p.PoId equals ps.PoId
                    join i in _unitOfWork.ItemRepositories.GetQueryable()
                        on ps.ItemId equals i.ItemId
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
                        i.CategoryCode,
                        i.Category.CategoryName,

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

                // 2️⃣ Build Result
                var result = poData.Select(r => new Dictionary<string, object>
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

                    ["CategoryCode"] = r.CategoryCode,
                    ["Category"] = r.CategoryName ?? string.Empty,

                    ["Qty"] = r.ProdCompBalQty,
                    ["BalQty"] = r.ProdCompBalQty,

                    ["UnitPrice"] = r.UnitPrice,
                    ["PoDuedate"] = r.DueDate,

                    ["CostCenterId"] = r.CostCenterId,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                    ["Remark"] = r.MainRemark ?? string.Empty

                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching PO details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve PO details. Please try again.", ex);
            }
        }


        public async Task<List<int>> GetIssueIdsByPoSubIdAsync(int poSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.RefPoSubId == poSubId && x.IssueId.HasValue)
                    .Select(x => x.IssueId.Value)
                    .Distinct()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching IssueIds for PoSubId: {poSubId}");
                throw new InvalidOperationException("Failed to retrieve Issue details for the selected PO. Please try again.", ex);
            }
        }

        public async Task<List<int>> GetIssueIdsByRcSubIdAsync(int rcSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.RcSubId == rcSubId && x.IssueId.HasValue)
                    .Select(x => x.IssueId.Value)
                    .Distinct()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching IssueIds for RcSubId: {rcSubId}");
                throw new InvalidOperationException("Failed to retrieve Issue details for the selected Route Card. Please try again.", ex);
            }
        }

        public async Task<List<ProductionIssueCompSubVM>> GetIssuedQtyByIssueIdsAsync(List<int> issueIds)
        {
            if (issueIds == null || !issueIds.Any())
                return new List<ProductionIssueCompSubVM>();

            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.IssueId.HasValue
                             && issueIds.Contains(x.IssueId.Value)
                             && x.TransType == "Out")
                    .GroupBy(x => x.ItemId)
                    .Select(g => new ProductionIssueCompSubVM
                    {
                        ItemId = g.Key,
                        BalQty = g.Sum(x => x.BalQty)
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching issued quantities for IssueIds: {string.Join(",", issueIds)}");
                throw new InvalidOperationException("Failed to retrieve issued quantity details. Please try again.", ex);
            }
        }
        public async Task<RouteCardSub?> GetRcDetailsByRcSubIdAsync(int rcSubId)
        {
            try
            {
                return await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .Include(x => x.RouteCard)
                    .Where(x => x.RCSubId == rcSubId)
                    .Select(x => x)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetRcDetailsByRcSubIdAsync failed for RCSubId : {rcSubId}");
                throw;
            }
        }



        public async Task<int> GetPendingJobOrdersCountAsync()
        {
            try
            {
                return await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .Where(j => j.IssuedQty > 0)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching pending job orders count");
                throw new InvalidOperationException("Failed to retrieve pending job orders count. Please try again.", ex);
            }
        }



        public async Task<(List<ProductionReturnCompVM> returnCompVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
                    Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.ProductionReturnComps.GetQueryable()
                .Include(j => j.ProductionReturnCompSubs)
                    .ThenInclude(s => s.Item)
                .Include(j => j.ProductionReturnCompSubs)
                    .ThenInclude(s => s.RouteCardSubs)
                .AsQueryable();

            // Apply Dynamic Filters
            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = MaterialReturnFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.ReturnId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Use AutoMapper
            var vmList = _mapper.Map<List<ProductionReturnCompVM>>(list);

            return (vmList, total);
        }

        public static class MaterialReturnFilterBuilder
        {
            public static IQueryable<ProductionReturnComp> ApplyFilter(
                IQueryable<ProductionReturnComp> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "ReturnNo":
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
                                (string.IsNullOrEmpty(part1) || x.ReturnNo.StartsWith(part1)) &&
                                (string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }

                    case "JobNo":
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
                                x.ProductionReturnCompSubs.Any(s =>
                                    (string.IsNullOrEmpty(part1) || s.RouteCardSubs.RouteCard.RCNo.StartsWith(part1)) &&
                                    (string.IsNullOrEmpty(part2) || s.RouteCardSubs.RouteCard.Suffix.Contains(part2))
                                )
                            );
                        }


                    case "ItemCode":
                        return query.Where(x => x.ProductionReturnCompSubs
                            .Any(s => s.Item.ItemCode.Contains(val)));

                    case "ItemName":
                        return query.Where(x => x.ProductionReturnCompSubs
                            .Any(s => s.Item.ItemName.Contains(val)));

                    case "Status":
                        return ApplyStatusFilter(query, val);

                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(val));

                    case "FromDate":
                        if (DateTime.TryParse(val, out var fromDate))
                            return query.Where(x => x.ReturnDateNow >= fromDate);
                        break;

                    case "ToDate":
                        if (DateTime.TryParse(val, out var toDate))
                            return query.Where(x => x.ReturnDateNow <= toDate);
                        break;
                }

                return query;
            }

            private static IQueryable<ProductionReturnComp> ApplyStatusFilter(
                IQueryable<ProductionReturnComp> query, string status)
            {
                return status switch
                {
                    "Completed" => query.Where(x => x.ReturnTally == true),
                    "Pending" => query.Where(x => x.ReturnTally == false),
                    _ => query
                };
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteProductionReturnCompAsync(int returnId, int screenCode)
        {
            try
            {
                //var returnAssy = await _unitOfWork.ProductionReturnComps
                //    .GetQueryable()
                //    .FirstOrDefaultAsync(r => r.ReturnId == returnId);

                //if (returnAssy == null)
                //    return (false, "Production Return Comp not found.");

                //// Load all sub-ids once for both flow types
                //var returnSubIds = await _unitOfWork.ProductionReturnCompSubs
                //    .GetQueryable()
                //    .Where(s => s.ReturnId == returnId)
                //    .Select(s => s.ReturnSubId)
                //    .ToListAsync();

                //// ---------- CASE 1: Normal Return (Not Rejection & Not Return Type) ----------
                //if (!returnAssy.Rejection && !returnAssy.Return)
                //{
                //    bool hasSCNTrans = await _unitOfWork.ProductionSCNCompSubs
                //        .GetQueryable()
                //        .AnyAsync(qs => qs.RefReturnSubId.HasValue
                //                     && returnSubIds.Contains(qs.RefReturnSubId.Value));

                //    if (hasSCNTrans)
                //        return (false, "Cannot delete this Production Return as Production SCN transaction exists.");

                //    // Check stock usage
                //    bool usedStock = await _unitOfWork.StockAdds
                //        .GetQueryable()
                //        .AnyAsync(sa =>
                //            returnSubIds.Contains(sa.SubItemRefID) &&
                //            sa.ScreenCode == screenCode &&
                //            sa.BalQty < sa.AddQty);

                //    if (usedStock)
                //        return (false, "Cannot delete this Production Return. Some items have already been transacted in another screen.");
                //}
                //else
                //{
                //    // ---------- CASE 2: Rejection / Return Flow ----------
                //    var returnSubs = await _unitOfWork.ProductionReturnCompSubs
                //        .GetQueryable()
                //        .Where(s => s.ReturnId == returnId)
                //        .ToListAsync();

                //    foreach (var sub in returnSubs)
                //    {
                //        var result = await ValidateDeleteAsync(
                //            sub.RefJobOrderId ?? 0,
                //            sub.ItemId ?? 0,
                //            sub.QtyReturned.GetValueOrDefault(),
                //            returnAssy.AddStoreId ?? 0
                //        );

                //        if (!result.IsValid)
                //            return (false, result.Message);
                //    }

                //    bool usedStock = await _unitOfWork.StockAdds
                //        .GetQueryable()
                //        .AnyAsync(sa =>
                //            returnSubIds.Contains(sa.SubItemRefID) &&
                //            sa.ScreenCode == screenCode &&
                //            sa.BalQty < sa.AddQty);

                //    if (usedStock)
                //        return (false, "Cannot delete this Production Return. Some items have already been transacted in another screen.");
                //}

                return (true, "Production Return Assy can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteProductionReturnAssyAsync for ReturnId: {returnId}");
                throw new Exception("Error checking Production Return Assy delete eligibility", ex);
            }
        }


        public async Task<(bool IsValid, string Message)> ValidateDeleteAsync(int jobId, int itemId, decimal qtyReturned, int addStoreId)
        {
            var jobOrderSub = await _unitOfWork.JobOrderSubs
                .GetQueryable()
                .Where(j => j.JobId == jobId && j.ItemId == itemId)
                .FirstOrDefaultAsync();

            if (jobOrderSub != null)
            {
                if (jobOrderSub.BalQty < qtyReturned)
                {
                    return (false, $"Cannot delete. Job Order balance ({jobOrderSub.BalQty}) is less than returned qty ({qtyReturned}).");
                }
            }

            return (true, "OK");
        }

        public async Task<(decimal AddQty, decimal BalQty)> GetQtyBalQtyByStockAddAsync(int screenCode, int storeId, int itemId, int subItemRefId)
        {
            try
            {
                return await _stockManagerService.GetQtyBalQtyByStockAddAsync(screenCode, storeId, itemId, subItemRefId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching stock details for Screen Code: {screenCode}, SubItemRefId: {subItemRefId}");
                throw new InvalidOperationException("Failed to retrieve SCNGen sub-item stock details.");
            }
        }

        public async Task<List<int>> GetDistinctRcSubIdsWithPendingIssueAsync()
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.TransType == "Out"
                             && x.BalQty > 0
                             && x.RcSubId.HasValue)
                    .Select(x => x.RcSubId.Value)
                    .Distinct()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching distinct RcSubIds with pending issued quantity");
                throw new InvalidOperationException("Failed to retrieve pending Route Card issue details. Please try again.", ex);
            }
        }


        public async Task<List<Dictionary<string, object>>> GetAllOpenRcDetailsAsync(int? custId)
        {

            var result = new List<Dictionary<string, object>>();

            try
            {
                var rcSubIds = await GetDistinctRcSubIdsWithPendingIssueAsync();

                if (!rcSubIds.Any())
                    return result;

                var routeCardSubs = await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .Include(x => x.IncomingItem)
                    .Include(x => x.Process)
                    .Include(x => x.Machine)
                    .Include(x => x.RouteCard)
                        .ThenInclude(r => r.CostCenter)
                    .Where(x => rcSubIds.Contains(x.RCSubId))
                    .ToListAsync();

                var groupedData = routeCardSubs
                    .GroupBy(x => new { x.ItemIdIn, x.RCSubId })
                    .Select(g =>
                    {
                        var first = g.First();

                        var seqNo = first.SeqNo;

                        var utility = seqNo == 1
                            ? (first.RouteCard?.RMWeight ?? 1)
                            : 1;

                        return new
                        {
                            ItemId = g.Key.ItemIdIn,
                            RefRcSubId = g.Key.RCSubId,

                            Qty = g.Sum(x => x.IssuedQty),

                            SeqNo = seqNo,
                            Utility = utility,

                            ItemCode = first.IncomingItem?.ItemCode ?? string.Empty,
                            ItemName = first.IncomingItem?.ItemName ?? string.Empty,
                            MeasureUnit = first.IncomingItem?.MeasureUnit ?? string.Empty,
                            CategoryCode = first.IncomingItem?.CategoryCode,
                            Category = first.IncomingItem?.Category?.CategoryName ?? string.Empty,

                            RCNo = first.RouteCard != null
                                ? $"{first.RouteCard.RCNo}{first.RouteCard.Suffix}"
                                : string.Empty,

                            RCDt = first.RouteCard?.RCDate,

                            ProcessId = first.ProcessId,
                            ProcessName = first.Process?.ProcessName ?? string.Empty,

                            MachineId = first.MachineId,
                            MachineName = first.Machine?.MachineName ?? string.Empty,

                            CostCenterId = first.RouteCard?.CostId,
                            CostCenter = first.RouteCard?.CostCenter?.ProjectNo ?? string.Empty
                        };
                    }).ToList();

                var itemIds = groupedData
                    .Where(x => x.ItemId.HasValue)
                    .Select(x => x.ItemId!.Value)
                    .Distinct()
                    .ToList();

                var unitPriceDict = await GetBulkLastUnitPricesAsync(itemIds, custId);

                foreach (var rcSub in groupedData)
                {
                    result.Add(new Dictionary<string, object>
                    {
                        ["Selected"] = false,

                        ["RefRcSubId"] = rcSub.RefRcSubId,
                        ["RCNo"] = rcSub.RCNo,
                        ["RCDt"] = rcSub.RCDt,

                        ["TransType"] = "In",
                        ["SeqNo"] = rcSub.SeqNo,

                        ["ItemId"] = rcSub.ItemId,
                        ["ItemCode"] = rcSub.ItemCode,
                        ["ItemName"] = rcSub.ItemName,
                        ["MeasureUnit"] = rcSub.MeasureUnit,

                        ["CategoryCode"] = rcSub.CategoryCode,
                        ["Category"] = rcSub.Category ?? string.Empty,

                        ["Qty"] = rcSub.Qty,
                        ["Utility"] = rcSub.Utility,

                        ["UnitPrice"] = rcSub.ItemId.HasValue &&
                                        unitPriceDict.TryGetValue(rcSub.ItemId.Value, out var rate)
                                            ? rate
                                            : 0m,

                        ["ProcessId"] = rcSub.ProcessId,
                        ["ProcessName"] = rcSub.ProcessName,
                        ["MachineId"] = rcSub.MachineId,
                        ["MachineName"] = rcSub.MachineName,

                        ["CostCenterId"] = rcSub.CostCenterId,
                        ["CostCenter"] = rcSub.CostCenter
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching open Route Card details");
                throw new InvalidOperationException("Failed to retrieve open Route Card details. Please try again.", ex);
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

                    rate = await (from qs in _unitOfWork.ProductionReturnCompSubs.GetQueryable()
                                  join q in _unitOfWork.ProductionReturnComps.GetQueryable()
                                      on qs.ReturnId equals q.ReturnId
                                  where qs.ItemId == itemId && q.CustId == custId
                                  orderby q.ReturnId descending
                                  select qs.UnitPrice)
                                  .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.ProductionReturnCompSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.ReturnSubId descending
                                      select qs.UnitPrice)
                                      .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId
                                            && isub.CustomerId == custId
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
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.", ex);
            }
        }

        public async Task<List<Dictionary<string, object>>> GetAllProductionIssuedItemsAsync()
        {
            try
            {
                var data = await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(i => i.BalQty > 0 && i.TransType == "Out")
                    .Select(j => new
                    {
                        j.IssueSubId,
                        j.RcSubId,

                        RCNo = j.ComponentRouteCardSub.RouteCard.RCNo,
                        RCSuffix = j.ComponentRouteCardSub.RouteCard.Suffix,
                        RCDate = j.ComponentRouteCardSub.RouteCard.RCDate,

                        IssueNo = j.ProductionIssueComp.IssueNo,
                        IssueSuffix = j.ProductionIssueComp.Suffix,
                        IssueDate = j.ProductionIssueComp.IssueDate,

                        j.ItemId,
                        ItemCode = j.Item.ItemCode,
                        ItemName = j.Item.ItemName,
                        MeasureUnit = j.Item.MeasureUnit,

                        CategoryCode = j.Item.CategoryCode,
                        CategoryName = j.Item.Category.CategoryName,

                        j.BalQty,
                        j.UnitPrice,

                        j.ProcessId,
                        ProcessName = j.Process.ProcessName,

                        j.MachineId,
                        MachineName = j.Machine.MachineName,

                        CostCenterId = j.CostId,
                        ProjectNo = j.CostCenter.ProjectNo
                    })
                    .ToListAsync();

                return data.Select(r => new Dictionary<string, object>
                {

                    ["Selected"] = false,

                    ["TransType"] = "Out",

                    ["IssueSubId"] = r.IssueSubId,
                    ["RefRcSubId"] = r.RcSubId,

                    ["RCNo"] = $"{r.RCNo}{r.RCSuffix}",
                    ["RCDt"] = r.RCDate,

                    ["IssueNo"] = $"{r.IssueNo}{r.IssueSuffix}",
                    ["IssueDt"] = r.IssueDate,

                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode,
                    ["ItemName"] = r.ItemName,
                    ["MeasureUnit"] = r.MeasureUnit,

                    ["CategoryCode"] = r.CategoryCode,
                    ["Category"] = r.CategoryName ?? string.Empty,

                    ["Qty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,

                    ["ProcessId"] = r.ProcessId,
                    ["ProcessName"] = r.ProcessName,

                    ["MachineId"] = r.MachineId,
                    ["MachineName"] = r.MachineName,

                    ["CostCenterId"] = r.CostCenterId,
                    ["CostCenter"] = r.ProjectNo
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching Production Issue items");
                throw new InvalidOperationException(
                    "Failed to retrieve open Production Issue items. Please try again."
                );
            }
        }

        public async Task<bool> DeleteProdAssyReturnByReturnIdAsync(int returnId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var productionReturnComp = await _unitOfWork.ProductionReturnComps
                    .GetQueryable()
                    .Include(e => e.ProductionReturnCompSubs)
                    .FirstOrDefaultAsync(e => e.ReturnId == returnId);

                if (productionReturnComp == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in productionReturnComp.ProductionReturnCompSubs)
                {
                    if (!productionReturnComp.Return && !productionReturnComp.Rejection)
                    {
                        if (sub.ReturnSubId > 0)
                        {
                            await RollbackTracksAddIssueQtyAsync(sub.ReturnSubId);
                        }

                        if (sub.RefRcSubId.GetValueOrDefault()>0)
                        {
                            await AdjustRcBalanceAsync(sub.RefRcSubId.GetValueOrDefault(), sub.Qty ?? 0, 0, "Production Return comp Delete");
                        }

                        //await AdjustJobOrderBalanceAsync(sub.RefJobOrderId, sub.QtyReturned ?? 0, 0, "Production Return Assy Delete");
                    }
                    else
                    {

                        //await AdjustProductionAssyIssueItemBalanceAsync(sub.RefIssueSubId, sub.QtyReturned ?? 0, 0, "Production Return Assy Delete");

                        //await AdjustMfgPoSubItemBalanceAsync(sub.RefJobOrderId.Value, sub.ItemId.Value, sub.QtyReturned ?? 0, 0, "Production Return Assy Delete");
                    }
                    await DeleteStockAddAsync(sub.ReturnSubId, sub.ItemId.Value, screenCode, productionReturnComp.ReturnNo);

                    if (sub.RefPoSubId > 0)
                    {
                        await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, 0, sub.Qty ?? 0, "Production return Component deletion.");
                    }

                }


                var ProductionReturnComp = await _unitOfWork.ProductionReturnComps.GetAsync(returnId);
                await _unitOfWork.ProductionReturnComps.DeleteAsync(ProductionReturnComp);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Production Return Component",
                    action: $"Deleted Return no: {productionReturnComp.ReturnNo}",
                    additionalInfo: $"Return Id: {productionReturnComp.ReturnId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Production Return Assy: {returnId}");
                throw;
            }
        }


        public async Task<ProductionReturnCompVM?> GetProductionByReturnIdAsync(int returnId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionReturnComps.GetQueryable()
                    .Include(q => q.AddStore)
                    .Include(q => q.ProductionReturnCompSubs)
                    .Include(q => q.ProductionReturnCompSubs)
                    .ThenInclude(s => s.Item)
                    .Include(q => q.ProductionReturnCompSubs)
                    .ThenInclude(s => s.CostCenter)
                    .Include(q => q.ProductionReturnCompSubs)
                    .ThenInclude(s => s.Process)
                    .Include(q => q.ProductionReturnCompSubs)
                    .ThenInclude(s => s.Machine)
                    .Include(q => q.ProductionReturnCompSubs)
                    .ThenInclude(s => s.RouteCardSubs)
                    .FirstOrDefaultAsync(q => q.ReturnId == returnId);
                if (entity == null)
                    return null;

                var vm = _mapper.Map<ProductionReturnCompVM>(entity);
                return vm;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetProductionByReturnIdAsync({returnId})");
                return null;
            }
        }

        public async Task<string> GetProductionReturnNumberAsync(string suffix)
        {
            try
            {
                var lastProdIssue = await _unitOfWork.ProductionReturnComps
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => Convert.ToInt32(q.ReturnNo))
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastProdIssue != null)
                {
                    var parts = lastProdIssue.ReturnNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Production Return number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Production Return number.");
            }
        }

        public async Task DeleteAndResequenceAsync(ProductionReturnCompSubVM subitem, ProductionReturnCompVM productionReturnCompVM, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.ReturnSubId > 0)
                {
                    var entity = await _unitOfWork.ProductionReturnCompSubs.GetAsync(subitem.ReturnSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");



                    if (!productionReturnCompVM.Rejection && !productionReturnCompVM.Return)
                    {
                        if (subitem.ReturnSubId > 0)
                            await RollbackTracksAddIssueQtyAsync(subitem.ReturnSubId);

                        //await AdjustJobOrderBalanceAsync(subitem.RefJobOrderId, subitem.QtyReturned ?? 0, 0, "Production return Assy Delete");
                    }
                    else
                    {
                        await AdjustProductionCompIssueItemBalanceAsync(subitem.RefIssueSubId, subitem.Qty ?? 0, 0, "Production Return Component Delete");

                        //await AdjustMfgPoSubItemBalanceAsync(subitem.RefJobOrderId.Value, subitem.ItemId.Value, subitem.QtyReturned ?? 0, 0, "Production Return Assy Delete");
                    }
                    await DeleteStockAddAsync(subitem.ReturnSubId, subitem.ItemId.Value, screenCode, productionReturnCompVM.ReturnNo);


                    await _unitOfWork.ProductionReturnCompSubs.DeleteAsync(entity.ReturnSubId);
                    await _unitOfWork.SaveAsync();

                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Production Return Assembly",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Return No: {productionReturnCompVM?.ReturnNo}"
                    );
                }
                else
                {
                    productionReturnCompVM.ProductionReturnCompSubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.ProductionReturnCompSubs
                    .GetQueryable()
                    .Where(x => x.ReturnId == productionReturnCompVM.ReturnId)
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

        public async Task<List<ProductionReturnCompSubVM>> GetProductionReturnSubByReturnIdAsync(int returnId)
        {
            try
            {
                var subs = await _unitOfWork.ProductionReturnCompSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.ReturnId == returnId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ProductionReturnCompSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production Return sub items for Return: {returnId}");
                throw new InvalidOperationException("Failed to retrieve Production Return sub-items. Please try again.");
            }
        }

        public async Task<decimal> GetJobOrderBalQtyFromJobId(int jobId)
        {
            try
            {
                return await _unitOfWork.JobOrders.GetQueryable()
                    .Where(e => e.JobId == jobId)
                    .Select(e => e.JobOrderQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for JobId: {jobId}");
                throw new InvalidOperationException("Failed to retrieve Job Order Balance quantity.");
            }
        }
        public async Task<ProductionReturnCompSubVM?> GetProductionReturnSubItemDetailByReturnSubIdAsync(int returnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionReturnCompSubs
                    .GetQueryable()
                    .Where(q => q.ReturnSubId == returnSubId)
                    .Select(q => new ProductionReturnCompSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching production sub item detail for ReturnSubid: {returnSubId}");
                throw new InvalidOperationException("Failed to retrieve production sub-item details.");
            }
        }


        public async Task<ProductionReturnCompVM> UpsertProductionReturnAsync(ProductionReturnCompVM prodReturnCompVM, int screenCode)
        {
            if (prodReturnCompVM == null)
                throw new ArgumentNullException(nameof(prodReturnCompVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionReturnComp entity;

                if (prodReturnCompVM.ReturnId == 0)
                {
                    entity = _mapper.Map<ProductionReturnComp>(prodReturnCompVM);

                    var nextNumber = await _unitOfWork.ProductionReturnComps.GetLastReturnNoAsync(entity.Suffix);
                    entity.ReturnNo = nextNumber;
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.ProductionReturnCompSubs = prodReturnCompVM.ProductionReturnCompSubVMs
                        .Select(s => _mapper.Map<ProductionReturnCompSub>(s))
                        .ToList();

                    await _unitOfWork.ProductionReturnComps.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.ProductionReturnCompSubs)
                    {
                        if (!entity.Rejection && !entity.Return)
                        {
                            if (sub.RefPoSubId.HasValue && sub.RefPoSubId > 0)
                            {
                                await CreateTracksForSubsAndReduceIssueAndUpdateIssueTallyAsync(sub.ReturnSubId, sub.RefPoSubId.Value,
                                    sub.ItemId.Value, sub.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                                await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component Create");
                            }
                            else if (sub.RefRcSubId.HasValue && sub.RefRcSubId > 0)
                            {
                                await CreateTracksForRouteCardSubsAndReduceIssueAndUpdateIssueTallyAsync(sub.ReturnSubId, sub.RefRcSubId.Value,
                                    sub.ItemId.Value, sub.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                                await UpsertRCSubWipIssuedQtyAsync(sub.RefRcSubId, 0, sub.Qty ?? 0, "Production return Component Create");
                            }
                        }
                        else
                        {
                            await AdjustProductionCompIssueItemBalanceAsync(sub.RefIssueSubId, 0, sub.Qty ?? 0, "Production return Component Create");

                            if (sub.RefPoSubId.HasValue && sub.RefPoSubId > 0)
                            {
                                //await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component Create");

                            }
                            else if (sub.RefRcSubId.HasValue && sub.RefRcSubId > 0)
                            {
                                await RevertRCSubIssuedToBalQtyAsync(sub.RefRcSubId, 0, sub.Qty ?? 0, "Production return Component Return/Rejection");
                            }
                        }

                        await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.GetValueOrDefault(), entity.AddStoreId.GetValueOrDefault(), sub.Qty.GetValueOrDefault(),
                                sub.UnitPrice, null, screenCode, sub.ReturnSubId, entity.ReturnNo, entity.ReturnDate, null, sub.RefRcSubId);
                    }

                    if (entity.IsNoInspection)
                    {
                        await CreateProuctionSCNFromProductionGRNCompAsync(entity);
                    }

                    changes.AppendLine("Production Return Component Created Successfully.");
                }
                else
                {
                    // ---------------- UPDATE ----------------
                    entity = await _unitOfWork.ProductionReturnComps.GetQueryable()
                        .Include(q => q.ProductionReturnCompSubs)
                        .Include(q => q.ProductionReturnCompTracks)
                        .FirstOrDefaultAsync(q => q.ReturnId == prodReturnCompVM.ReturnId)
                        ?? throw new InvalidOperationException("Production Return Component not found.");

                    var parentChanges = GetPropertyChanges(entity, prodReturnCompVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(prodReturnCompVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, prodReturnCompVM.ProductionReturnCompSubVMs, screenCode, currentUser, now, changes);

                    await _unitOfWork.SaveAsync();

                    changes.AppendLine("Production Return Component Updated.");
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();

                await LogChangesAsync(changes, prodReturnCompVM.ReturnId == 0 ? "Production Return Component Created" : "Production Return Component Updated");

                var savedEntity = await _unitOfWork.ProductionReturnComps.GetQueryable()
                    .Include(q => q.ProductionReturnCompSubs).ThenInclude(s => s.Item)
                    .Include(q => q.AddStore)
                    .Include(q => q.ProductionReturnCompSubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.ProductionReturnCompTracks)
                    .FirstOrDefaultAsync(q => q.ReturnId == entity.ReturnId);

                return _mapper.Map<ProductionReturnCompVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Production Return Component: {prodReturnCompVM.ReturnNo}");
                throw new InvalidOperationException("Failed to save Production Return Component. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(ProductionReturnComp existingProdReturnComp, List<ProductionReturnCompSubVM> incomingSubVMs, int screenCode, string currentUser, DateTime now, StringBuilder changes)
        {
            var existingSubIds = existingProdReturnComp.ProductionReturnCompSubs.Select(s => s.ReturnSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.ReturnSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingProdReturnComp.ProductionReturnCompSubs.Where(s => !incomingSubIds.Contains(s.ReturnSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - ReturnSubId: {sub.ReturnSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.ProductionReturnCompSubs.DeleteAsync(sub.ReturnSubId);
                await _unitOfWork.SaveAsync();

                if (sub.ReturnSubId > 0)
                    await RollbackTracksAddIssueQtyAsync(sub.ReturnSubId);

                if (!existingProdReturnComp.Rejection && !existingProdReturnComp.Return)
                {
                    if (sub.RefPoSubId.HasValue && sub.RefPoSubId > 0)
                    {
                        await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component delete");
                    }
                    else if (sub.RefRcSubId.HasValue && sub.RefRcSubId > 0)
                    {
                        await UpsertRCSubWipIssuedQtyAsync(sub.RefRcSubId, sub.Qty ?? 0, 0, "Production return Component delete");
                    }
                }
                else
                {
                    await AdjustProductionCompIssueItemBalanceAsync(sub.RefIssueSubId, sub.Qty ?? 0, 0, "Production return Component delete");


                    if (sub.RefPoSubId.HasValue && sub.RefPoSubId > 0)
                    {
                        //await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component Create");

                    }
                    else if (sub.RefRcSubId.HasValue && sub.RefRcSubId > 0)
                    {
                        await RevertRCSubIssuedToBalQtyAsync(sub.RefRcSubId, sub.Qty ?? 0, 0, "Production return Component Return/Rejection Delete");
                    }
                }

                await DeleteStockAddAsync(sub.ReturnSubId, sub.ItemId.Value, screenCode, existingProdReturnComp.ReturnNo);
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.ReturnSubId == 0)
                {
                    var newSub = _mapper.Map<ProductionReturnCompSub>(subVM);
                    newSub.ReturnId = existingProdReturnComp.ReturnId;
                    await _unitOfWork.ProductionReturnCompSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    if (!existingProdReturnComp.Rejection && !existingProdReturnComp.Return)
                    {
                        if (newSub.RefPoSubId.HasValue && newSub.RefPoSubId > 0)
                        {
                            await CreateTracksForSubsAndReduceIssueAndUpdateIssueTallyAsync(newSub.ReturnSubId, newSub.RefPoSubId.Value,
                                newSub.ItemId.Value, newSub.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                            await AdjustMfgPoSubItemBalanceAsync(newSub.RefPoSubId.Value, newSub.ItemId.Value, newSub.Qty ?? 0, 0, "Production return Component Create");
                        }
                        else if (newSub.RefRcSubId.HasValue && newSub.RefRcSubId > 0)
                        {
                            await CreateTracksForRouteCardSubsAndReduceIssueAndUpdateIssueTallyAsync(newSub.ReturnSubId, newSub.RefRcSubId.Value,
                                newSub.ItemId.Value, newSub.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                            await UpsertRCSubWipIssuedQtyAsync(newSub.RefRcSubId, 0, newSub.Qty ?? 0, "Production return Component Create");
                        }
                    }
                    else
                    {
                        await AdjustProductionCompIssueItemBalanceAsync(newSub.RefIssueSubId, 0, newSub.Qty ?? 0, "Production return Assy Create");

                        if (newSub.RefPoSubId.HasValue && newSub.RefPoSubId > 0)
                        {
                            //await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component Create");

                        }
                        else if (newSub.RefRcSubId.HasValue && newSub.RefRcSubId > 0)
                        {
                            await RevertRCSubIssuedToBalQtyAsync(newSub.RefRcSubId, 0, newSub.Qty ?? 0, "Production return Component Return/Rejection Create");
                        }

                    }
                    await _stockManagerService.AddOrUpdateStockAsync(newSub.ItemId.Value, existingProdReturnComp.AddStoreId.Value, newSub.Qty.GetValueOrDefault(),
                        newSub.UnitPrice, null, screenCode, newSub.ReturnSubId, existingProdReturnComp.ReturnNo, existingProdReturnComp.ReturnDate, null, newSub.RefRcSubId.Value);

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
                }
                else
                {
                    var existingSub = existingProdReturnComp.ProductionReturnCompSubs.FirstOrDefault(s => s.ReturnSubId == subVM.ReturnSubId);
                    if (existingSub != null)
                    {
                        if (!existingProdReturnComp.Rejection && !existingProdReturnComp.Return)
                        {
                            if (existingSub.ReturnSubId > 0)
                                await RollbackTracksAddIssueQtyAsync(existingSub.ReturnSubId);

                            if (subVM.RefPoSubId.HasValue && subVM.RefPoSubId > 0)
                            {
                                await CreateTracksForSubsAndReduceIssueAndUpdateIssueTallyAsync(subVM.ReturnSubId, subVM.RefPoSubId.Value,
                                    subVM.ItemId.Value, subVM.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                                await AdjustMfgPoSubItemBalanceAsync(subVM.RefPoSubId.Value, subVM.ItemId.Value, existingSub.Qty.GetValueOrDefault(), subVM.Qty ?? 0, "Production return Component Create");
                            }
                            else if (subVM.RefRcSubId.HasValue && subVM.RefRcSubId > 0)
                            {
                                await CreateTracksForRouteCardSubsAndReduceIssueAndUpdateIssueTallyAsync(subVM.ReturnSubId, subVM.RefRcSubId.Value,
                                    subVM.ItemId.Value, subVM.Qty.GetValueOrDefault(), screenCode, currentUser, now);

                                await UpsertRCSubWipIssuedQtyAsync(subVM.RefRcSubId, existingSub.Qty.GetValueOrDefault(), subVM.Qty ?? 0, "Production return Component Update");
                            }
                        }
                        else
                        {
                            await AdjustProductionCompIssueItemBalanceAsync(subVM.RefIssueSubId, existingSub.Qty.GetValueOrDefault(), subVM.Qty ?? 0, "Production return Component Create");

                            if (subVM.RefPoSubId.HasValue && subVM.RefPoSubId > 0)
                            {
                                //await AdjustMfgPoSubItemBalanceAsync(sub.RefPoSubId.Value, sub.ItemId.Value, sub.Qty ?? 0, 0, "Production return Component Create");

                            }
                            else if (subVM.RefRcSubId.HasValue && subVM.RefRcSubId > 0)
                            {
                                await RevertRCSubIssuedToBalQtyAsync(subVM.RefRcSubId, existingSub.Qty ?? 0, subVM.Qty ?? 0, "Production return Component Return/Rejection Update");
                            }
                        }

                        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, existingProdReturnComp.AddStoreId.Value, subVM.Qty.GetValueOrDefault(),
                            subVM.UnitPrice, null, screenCode, subVM.ReturnSubId, existingProdReturnComp.ReturnNo, existingProdReturnComp.ReturnDate, null, subVM.RefRcSubId.Value);

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        private async Task UpsertRCSubWipIssuedQtyAsync(int? refRcSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refRcSubId.HasValue || refRcSubId == 0)
                    return;

                var routeCardProcess = await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.RCSubId == refRcSubId.Value)
                    ?? throw new InvalidOperationException("Route Card Process not found");

                // 🔄 Revert OLD qty
                if (oldQty > 0)
                {
                    routeCardProcess.IssuedQty += oldQty;
                    routeCardProcess.WipQty -= oldQty;
                }

                // ❌ Validation
                if (newQty > routeCardProcess.IssuedQty)
                    throw new InvalidOperationException(
                        $"{context}: Qty cannot exceed available Issued Qty.");

                // 🔄 Apply NEW qty
                if (newQty > 0)
                {
                    routeCardProcess.IssuedQty -= newQty;
                    routeCardProcess.WipQty += newQty;
                }

                await _unitOfWork.RouteCardSubs.UpdateAsync(routeCardProcess);
                await _unitOfWork.SaveAsync();
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(
                    ex, $"[AdjustRCSubItemBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex, $"[AdjustRCSubItemBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException(
                    "Failed to adjust Route Card sub balance. Please contact support.");
            }
        }


        private async Task RevertRCSubIssuedToBalQtyAsync(int? refRcSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refRcSubId.HasValue || refRcSubId == 0)
                    return;

                var routeCardProcess = await _unitOfWork.RouteCardSubs
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.RCSubId == refRcSubId.Value)
                    ?? throw new InvalidOperationException("Route Card Process not found");

                if (oldQty > 0)
                {
                    routeCardProcess.IssuedQty += oldQty;
                    routeCardProcess.BalQty -= oldQty;
                }

                if (newQty > routeCardProcess.IssuedQty)
                    throw new InvalidOperationException(
                        $"{context}: Qty cannot exceed available Issued Qty.");

                if (newQty > 0)
                {
                    routeCardProcess.IssuedQty -= newQty;
                    routeCardProcess.BalQty += newQty;
                }

                await _unitOfWork.RouteCardSubs.UpdateAsync(routeCardProcess);
                await _unitOfWork.SaveAsync();
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[RevertRCSubItemBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[RevertRCSubItemBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to revert Route Card sub balance. Please contact support.");
            }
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

        private async Task DeleteStockAddAsync(int returnSubId, int itemId, int screenCode, string refNo)
        {
            var addIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == returnSubId && s.ItemId == itemId && s.ScreenCode == screenCode && s.RefNo == refNo)
                .Select(s => s.AddId)
                .ToListAsync();

            foreach (var addId in addIds)
            {
                if (addId > 0)
                    await _stockManagerService.DeleteStockAddAsync(addId);
            }
        }


        private async Task RollbackTracksAddIssueQtyAsync(int refReturnSubId)
        {
            var now = DateTime.Now;

            try
            {
                var tracks = await _unitOfWork.ProductionReturnCompTracks
                    .GetQueryable()
                    .Where(x => x.RefReturnSubId == refReturnSubId)
                    .ToListAsync();

                if (!tracks.Any())
                    return;

                foreach (var track in tracks)
                {
                    var issueSubs = await _unitOfWork.ProductionIssueCompSubs
                        .GetQueryable()
                        .Where(x => x.IssueSubId == track.RefIssueSubId)
                        .ToListAsync();

                    foreach (var issueSub in issueSubs)
                    {
                        issueSub.BalQty += track.QtyOut.GetValueOrDefault();

                        await _unitOfWork.ProductionIssueCompSubs.UpdateAsync(issueSub);

                        if (!issueSub.IssueId.HasValue)
                        {
                            await _logs.LogDeveloperInfo($"[RollbackTracksAddIssueQtyAsync] IssueId missing. IssueSubId={issueSub.IssueSubId}");
                            continue;
                        }

                        var totalBalQty = await _unitOfWork.ProductionIssueCompSubs
                            .GetQueryable()
                            .Where(x =>
                                x.IssueId == issueSub.IssueId.Value &&
                                x.TransType == "Out")
                            .SumAsync(x => x.BalQty);

                        var issueComp = await _unitOfWork.ProductionIssueComps
                            .GetAsync(issueSub.IssueId.Value);

                        if (issueComp != null)
                        {
                            issueComp.IssueTally = totalBalQty == 0;
                            await _unitOfWork.ProductionIssueComps.UpdateAsync(issueComp);
                            await _unitOfWork.SaveAsync();
                        }
                    }

                    await _unitOfWork.ProductionReturnCompTracks.DeleteAsync(track);
                    await _unitOfWork.SaveAsync();
                }

                await _unitOfWork.SaveAsync();
                await _logs.LogDeveloperInfo($"[RollbackTracksAddIssueQtyAsync] Rollback completed successfully. RefReturnSubId={refReturnSubId}");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[RollbackTracksAddIssueQtyAsync] Failed rollback for RefReturnSubId={refReturnSubId}");
                throw new InvalidOperationException("Failed to rollback issued quantities. Please contact support.");
            }
        }


        private async Task CreateTracksForSubsAndReduceIssueAndUpdateIssueTallyAsync(
            int returnSubId,
            int refPoSubId,
            int itemId,
            decimal qtyReturned,
            int screenCode,
            string currentUser,
            DateTime now)
        {
            var issueIds = await GetIssueIdsByPoSubIdAsync(refPoSubId);
            if (issueIds == null || !issueIds.Any())
                return;

            var categoryCode = await _commonService.GetItemCategoryCodeByItemIdAsync(itemId);

            if (categoryCode == 3 || categoryCode == 7)
            {
                var bomData = await _unitOfWork.AssmblyDefs.GetQueryable()
                    .Where(x => x.AssmblyID == itemId && x.UtilQty > 0)
                    .Select(x => new
                    {
                        ComponentItemId = x.ItemId,
                        x.UtilQty
                    })
                    .ToListAsync();

                foreach (var bom in bomData)
                {
                    decimal componentNeeded = qtyReturned * bom.UtilQty;

                    var issueSubs = await _unitOfWork.ProductionIssueCompSubs
                        .GetQueryable()
                        .Where(x => x.IssueId.HasValue
                                 && issueIds.Contains(x.IssueId.Value)
                                 && x.ItemId == bom.ComponentItemId
                                 && x.BalQty > 0)
                        .OrderBy(x => x.IssueSubId)
                        .ToListAsync();

                    foreach (var issue in issueSubs)
                    {
                        if (componentNeeded <= 0)
                            break;

                        decimal availableQty = issue.BalQty ?? 0;
                        decimal takeQty = Math.Min(availableQty, componentNeeded);
                        if (takeQty <= 0)
                            continue;

                        // 🔹 Create Track
                        var track = new ProductionReturnCompTrack
                        {
                            RefReturnSubId = returnSubId,
                            RefIssueSubId = issue.IssueSubId,

                            // Incoming → Assembly
                            ItemIdIn = itemId,
                            QtyIn = qtyReturned,

                            // Outgoing → Component
                            ItemIdOut = bom.ComponentItemId,
                            QtyOut = takeQty,

                            CreatedBy = currentUser,
                            CreatedDate = now
                        };

                        await _unitOfWork.ProductionReturnCompTracks.CreateAsync(track);

                        // 🔹 Reduce Issue Balance
                        issue.BalQty = availableQty - takeQty;
                        if (issue.BalQty < 0) issue.BalQty = 0;

                        await _unitOfWork.ProductionIssueCompSubs.UpdateAsync(issue);

                        componentNeeded -= takeQty;
                    }

                    // 🔹 Update IssueTally per IssueId
                    foreach (var issueId in issueSubs.Select(x => x.IssueId!.Value).Distinct())
                    {
                        var totalBalQty = await _unitOfWork.ProductionIssueCompSubs
                            .GetQueryable()
                            .Where(x => x.IssueId == issueId)
                            .SumAsync(x => x.BalQty ?? 0);

                        var issueHead = await _unitOfWork.ProductionIssueComps.GetAsync(issueId);
                        if (issueHead != null)
                        {
                            issueHead.IssueTally = (totalBalQty == 0);
                            await _unitOfWork.ProductionIssueComps.UpdateAsync(issueHead);
                        }
                    }
                }

                await _unitOfWork.SaveAsync();
            }
            else if (categoryCode == 2)
            {
                var compData = await _unitOfWork.CompMasters.GetQueryable()
                    .Where(x => x.CompItemId == itemId && x.Weight > 0)
                    .Select(x => new
                    {
                        RawMaterialItemId = x.RMId,
                        x.Weight
                    })
                    .FirstOrDefaultAsync();

                if (compData == null)
                    return;

                decimal componentNeeded = qtyReturned * compData.Weight;

                var issueSubs = await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.IssueId.HasValue
                             && issueIds.Contains(x.IssueId.Value)
                             && x.ItemId == compData.RawMaterialItemId
                             && x.BalQty > 0)
                    .OrderBy(x => x.IssueSubId)
                    .ToListAsync();

                foreach (var issue in issueSubs)
                {
                    if (componentNeeded <= 0)
                        break;

                    decimal availableQty = issue.BalQty ?? 0;
                    decimal takeQty = Math.Min(availableQty, componentNeeded);
                    if (takeQty <= 0)
                        continue;

                    var track = new ProductionReturnCompTrack
                    {
                        RefReturnSubId = returnSubId,
                        RefIssueSubId = issue.IssueSubId,

                        // Incoming → Component
                        ItemIdIn = itemId,
                        QtyIn = qtyReturned,

                        // Outgoing → Raw Material
                        ItemIdOut = compData.RawMaterialItemId,
                        QtyOut = takeQty,

                        CreatedBy = currentUser,
                        CreatedDate = now
                    };

                    await _unitOfWork.ProductionReturnCompTracks.CreateAsync(track);

                    issue.BalQty = availableQty - takeQty;
                    if (issue.BalQty < 0) issue.BalQty = 0;

                    await _unitOfWork.ProductionIssueCompSubs.UpdateAsync(issue);

                    componentNeeded -= takeQty;
                }

                // 🔹 Update IssueTally
                foreach (var issueId in issueSubs.Select(x => x.IssueId!.Value).Distinct())
                {
                    var totalBalQty = await _unitOfWork.ProductionIssueCompSubs
                        .GetQueryable()
                        .Where(x => x.IssueId == issueId)
                        .SumAsync(x => x.BalQty ?? 0);

                    var issueHead = await _unitOfWork.ProductionIssueComps.GetAsync(issueId);
                    if (issueHead != null)
                    {
                        issueHead.IssueTally = (totalBalQty == 0);
                        await _unitOfWork.ProductionIssueComps.UpdateAsync(issueHead);
                    }
                }

                await _unitOfWork.SaveAsync();
            }
        }


        private async Task CreateTracksForRouteCardSubsAndReduceIssueAndUpdateIssueTallyAsync(int returnSubId, int refRcSubId, int itemId,
                        decimal qtyReturned, int screenCode, string currentUser, DateTime now)
        {
            var issueIds = await GetIssueIdsByRcSubIdAsync(refRcSubId);

            if (issueIds == null || !issueIds.Any())
                return;

            var RcSubData = await _unitOfWork.RouteCardSubs.GetQueryable()
                            .Include(x => x.RouteCard)
                            .Where(x => x.RCSubId == refRcSubId).FirstOrDefaultAsync();

            if (RcSubData == null)
                return;

            var utility = 1m;

            if (RcSubData.SeqNo == 1)
            {
                utility = RcSubData.RouteCard.RMWeight;
            }

            decimal rmRequiredQty = qtyReturned * utility;
            
            //var issueSubs = await _unitOfWork.ProductionIssueCompSubs
            //    .GetQueryable()
            //    .Where(x =>
            //        x.IssueId.HasValue &&
            //        issueIds.Contains(x.IssueId.Value) &&
            //        x.ItemId == RcSubData.ItemIdOut &&
            //        (x.BalQty ?? 0) > 0
            //        && x.TransType == "Out")
            //    .OrderBy(x => x.IssueSubId)
            //    .ToListAsync();

            var query = _unitOfWork.ProductionIssueCompSubs
                .GetQueryable()
                .Where(x =>
                    x.IssueId.HasValue &&
                    issueIds.Contains(x.IssueId.Value) &&
                    (x.BalQty ?? 0) > 0 &&
                    x.TransType == "Out");

            if (!RcSubData.IsBOM)
            {
                query = query.Where(x => x.ItemId == RcSubData.ItemIdOut);
            }

            var issueSubs = await query
                .OrderBy(x => x.IssueSubId)
                .ToListAsync();


            decimal availableQty = 0;
            decimal consumeQty = 0;
            foreach (var issueSub in issueSubs)
            {
                if (!RcSubData.IsBOM)
                {
                    if (rmRequiredQty <= 0)
                        break;

                    availableQty = issueSub.BalQty ?? 0;
                    consumeQty = Math.Min(availableQty, rmRequiredQty);

                    if (consumeQty <= 0)
                        continue;
                }
                else
                {
                    if (rmRequiredQty <= 0)
                        rmRequiredQty= issueSub.BalQty ?? 0;

                    availableQty = issueSub.BalQty ?? 0;
                    consumeQty = Math.Min(availableQty, rmRequiredQty);

                    if (consumeQty <= 0)
                        continue;
                }

                    var track = new ProductionReturnCompTrack
                    {
                        RefReturnSubId = returnSubId,
                        RefIssueSubId = issueSub.IssueSubId,
                        RefRcSubId = refRcSubId,

                        ItemIdIn = itemId,
                        QtyIn = qtyReturned,

                        ItemIdOut = RcSubData.ItemIdOut,
                        QtyOut = consumeQty,

                        CreatedBy = currentUser,
                        CreatedDate = now
                    };

                await _unitOfWork.ProductionReturnCompTracks.CreateAsync(track);
                await _unitOfWork.SaveAsync();

                issueSub.BalQty = availableQty - consumeQty;
                if (issueSub.BalQty < 0)
                    issueSub.BalQty = 0;

                await _unitOfWork.ProductionIssueCompSubs.UpdateAsync(issueSub);
                await _unitOfWork.SaveAsync();

                rmRequiredQty -= consumeQty;
            }

            var affectedIssueIds = issueSubs
                .Select(x => x.IssueId!.Value)
                .Distinct()
                .ToList();

            foreach (var issueId in affectedIssueIds)
            {
                var remainingBalQty = await _unitOfWork.ProductionIssueCompSubs
                    .GetQueryable()
                    .Where(x => x.IssueId == issueId && x.TransType == "Out")
                    .SumAsync(x => x.BalQty ?? 0);

                var issueHead = await _unitOfWork.ProductionIssueComps.GetAsync(issueId);
                if (issueHead != null)
                {
                    issueHead.IssueTally = (remainingBalQty == 0);
                    await _unitOfWork.ProductionIssueComps.UpdateAsync(issueHead);
                    await _unitOfWork.SaveAsync();
                }
            }

            await _unitOfWork.SaveAsync();
        }


        private async Task AdjustMfgPoSubItemBalanceAsync(int refPoSubId, int itemId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (refPoSubId == 0) return;

                var poSub = await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(j => j.PoSubId == refPoSubId && j.ItemId == itemId).FirstOrDefaultAsync();

                if (poSub == null) return;

                if (oldQty > 0)
                    poSub.ProdCompBalQty -= oldQty;

                if (newQty > poSub.Qty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Required BalQty.");

                if (newQty > 0)
                    poSub.ProdCompBalQty += newQty;

                await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                await _unitOfWork.SaveAsync();

            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustMfgPoSubItemBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustMfgPoSubItemBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to Adjust MfgPo Sub Balance. Please contact support.");
            }
        }

        private async Task AdjustProductionCompIssueItemBalanceAsync(int? refIssueSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refIssueSubId.HasValue || refIssueSubId == 0) return;

                var compIssueSub = await _unitOfWork.ProductionIssueCompSubs.GetQueryable()
                                    .Where(p => p.IssueSubId == refIssueSubId).FirstOrDefaultAsync();

                if (compIssueSub == null) return;

                if (oldQty > 0)
                    compIssueSub.BalQty += oldQty;

                if (newQty > compIssueSub.Qty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Required BalQty.");

                if (newQty > 0)
                    compIssueSub.BalQty -= newQty;

                await _unitOfWork.ProductionIssueCompSubs.UpdateAsync(compIssueSub);
                await _unitOfWork.SaveAsync();

                var totalBalQty = await _unitOfWork.ProductionIssueCompSubs
                                        .GetQueryable()
                                        .Where(e => e.IssueId == compIssueSub.IssueId)
                                        .SumAsync(e => e.BalQty);

                var compIssue = await _unitOfWork.ProductionIssueComps.GetAsync(compIssueSub.IssueId.Value);
                if (compIssue != null)
                {
                    compIssue.IssueTally = (totalBalQty == 0);
                    await _unitOfWork.ProductionIssueComps.UpdateAsync(compIssue);
                    await _unitOfWork.SaveAsync();
                }
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustProductionCompIssueItemBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustProductionCompIssueItemBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to Adjust Production Issue Sub Balance. Please contact support.");
            }
        }

        private async Task CreateProuctionSCNFromProductionGRNCompAsync(ProductionReturnComp grn)
        {
            var changes = new StringBuilder();

            try
            {
                //var suffix = FinancialYearHelper.GetFinancialYearSuffix(DateTime.Now);


                //var MapStoreForProdSCN = await GetMappedStoreForFormAsync("SCNProductionAssyForm");
                //var addStore = 1;

                //if (MapStoreForProdSCN.StoreId > 0)
                //{
                //    addStore = MapStoreForProdSCN.StoreId;
                //}


                //var scn = new ProductionSCNAssy
                //{
                //    Suffix = suffix,
                //    SCNNo = await _productionSCNAssyService.GetSCNNumberAsync(suffix),
                //    SCNDate = DateTime.Now,
                //    IssueStoreId = grn.AddStoreId,
                //    AddStoreId = addStore,
                //    CreatedBy = grn.CreatedBy,
                //    CreatedDate = DateTime.Now,
                //    MainRemark = "Auto-generated due to No Inspection",
                //};

                //scn.ProductionSCNAssySubs = grn.ProductionReturnCompSubs.Select(s => new ProductionSCNAssySub
                //{
                //    SlNo = s.SlNo,
                //    SCNId = scn.SCNId,
                //    ItemId = s.ItemId.Value,
                //    RefReturnSubId = s.ReturnSubId,
                //    BalQty = s.QtyReturned.GetValueOrDefault(),
                //    AccQty = s.QtyReturned.GetValueOrDefault(),
                //    UnitPrice = s.UnitPrice,
                //    CostId = s.CostId,
                //}).ToList();


                //// Save SCN
                //await _unitOfWork.ProductionSCNAssys.CreateAsync(scn);
                //await _unitOfWork.SaveAsync();

                //foreach (var sub in scn.ProductionSCNAssySubs)
                //{
                //    if (sub.RefReturnSubId > 0)
                //    {
                //        var ReturnAssySub = await _unitOfWork.ProductionReturnCompSubs.GetAsync(sub.RefReturnSubId.Value);

                //        if (ReturnAssySub == null)
                //            throw new InvalidOperationException("Invalid GRN Sub reference.");

                //        ReturnAssySub.BalQty -= sub.AccQty;

                //        await _unitOfWork.ProductionReturnCompSubs.UpdateAsync(ReturnAssySub);
                //        await _unitOfWork.SaveAsync();

                //        var totalBalQty = await _unitOfWork.ProductionReturnCompSubs
                //            .GetQueryable()
                //            .Where(x => x.ReturnId == ReturnAssySub.ReturnId)
                //            .SumAsync(x => x.BalQty);

                //        grn.ReturnTally = (totalBalQty == 0);
                //        await _unitOfWork.ProductionReturnComps.UpdateAsync(grn);
                //        await _unitOfWork.SaveAsync();
                //    }

                //    var ScnScreenCode = await GetScreenCodeByScreenNameAsync("Production SCN Assembly");

                //    await _stockManagerService.IssueOrUpdateStockAsync(sub.ItemId, grn.AddStoreId.Value, sub.AccQty,
                //        sub.UnitPrice, null, ScnScreenCode, sub.SCNSubId, scn.SCNNo, scn.SCNDate, allowMultipleIssue: true);

                //    await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId, addStore, sub.AccQty,
                //        sub.UnitPrice, null, ScnScreenCode, sub.SCNSubId, scn.SCNNo, scn.SCNDate, sub.Remark, allowMultipleAdd: true);

                //}

                //await LogChangesAsync(changes, "Purchase SCN Created");
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<decimal?> GetIssueBalQtyByIssueSubId(int issueSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueCompSubs.GetQueryable()
                        .Where(x => x.IssueSubId == issueSubId)
                        .SumAsync(x => x.BalQty);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error loading Production Issue Compo details for IssueSubId: {issueSubId}");
                throw new InvalidOperationException($"Failed to load Issue Comp details for IssueSubId: {issueSubId}", ex);
            }

        }


        public async Task<List<ProductionReturnCompTrackVM>> GetAllExistingRouteCardAsync()
        {
            try
            {
                return await _unitOfWork.RouteCards.GetQueryable()
                    //.Where(rc => rc.RcBalQty > 0)
                    .OrderBy(rc => rc.RCId)
                    .Select(rc => new ProductionReturnCompTrackVM
                    {
                        RefRcSubId = rc.RCId,
                        RefRcNo = rc.RCNo + rc.Suffix
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching existing Route Cards with balance quantity");
                throw;
            }
        }

        // Get property changes for logging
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
                screen: "Production Return Assembly",
                action: action,
                additionalInfo: changes.ToString()
            );
        }



        public async Task<ProductionReturnCompSubVM?> GetProdReturnSubItemDetailByReturnSubIdAsync(int returnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionReturnCompSubs
                    .GetQueryable()
                    .Where(q => q.ReturnSubId == returnSubId)
                    .Select(q => new ProductionReturnCompSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production Return sub item detail for ReturnSubId: {returnSubId}");
                throw new InvalidOperationException("Failed to retrieve Prouction Return sub-item details.");
            }
        }

        public async Task<List<ProductionReturnCompStatusVM>> GetProductionReturnComponentStatusListAsync(string status)
        {
            try
            {

                var result = await _commonService.ExecuteStatusSPAsync<ProductionReturnCompStatusVM>("Sp_GetProductionReturnCompStatusList", status);
                return result.ToList();


            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private async Task AdjustRcBalanceAsync(int? refRcSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refRcSubId.HasValue || refRcSubId == 0)
                    return;

                var routeCardSub = await _unitOfWork.RouteCardSubs.GetAsync(refRcSubId.Value);
                if (routeCardSub == null)
                    return;

                if (oldQty > 0)
                {
                    routeCardSub.IssuedQty += oldQty;
                    routeCardSub.WipQty -= oldQty;
                }

                if (newQty > routeCardSub.IssuedQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Route Card Item Balance Qty.");

                if (newQty > 0)
                {
                    routeCardSub.IssuedQty -= newQty;
                    routeCardSub.WipQty += newQty;
                }

                routeCardSub.ProcessStatus = await GetProcessStatusAsync(routeCardSub);

                await _unitOfWork.RouteCardSubs.UpdateAsync(routeCardSub);
                await _unitOfWork.SaveAsync();
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustRcBalanceAsync] RouteCard validation failed | Context: {context} | RcSubId: {refRcSubId}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustRcBalanceAsync] Unexpected error while adjusting RouteCard balance | Context: {context} | RcSubId: {refRcSubId}");
                throw new InvalidOperationException("Failed to adjust Route Card balance. Please contact support.");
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
    }
}
