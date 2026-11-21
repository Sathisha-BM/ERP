using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILabourServices;
using V.SMART.Shared.Data.Master.Company_Module;
using V.SMART.Shared.Data.SalesAndLabour.SharadaRouteCard;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.SharadaRouteCardVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.LabourServices
{
    public class SharadaRoutecardservice : IsharadaRoutecardService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManagerService;
        private readonly IExcelTemplateService _excelTemplateService;


        public SharadaRoutecardservice(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            IStockManagerService stockManagerService,
            ILoggingService logs,
            IMapper mapper,
            IExcelTemplateService excelTemplateService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _stockManagerService = stockManagerService;
            _logs = logs;
            _mapper = mapper;
            _excelTemplateService = excelTemplateService;

        }

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();


        public async Task<int> GetPendingSCNCountAsync(int CustId)
        {
            var routeCardSubs = _unitOfWork.SharadaRoutecardSubs
                .GetQueryable()
                .AsNoTracking();


            return await _unitOfWork.LabourSCNs
                .GetQueryable()
                .AsNoTracking()
                .Where(h =>
                    h.Customer.CustId == CustId &&
                    h.LabourSCNSubs.Any(s => !routeCardSubs.Any(rc => rc.RefLabScnSubid == s.SCNSubId)
                    )
                )
                .CountAsync();
        }

        public async Task<List<Dictionary<string, object>>> GetSCNDetailsByCustId(int CustId, int ScreenCode)
        {
            try
            {
                var routeCardSubs = _unitOfWork.SharadaRoutecardSubs.GetQueryable().AsNoTracking();
                var scnData = await (
                    from g in _unitOfWork.LabourSCNs.GetQueryable().AsNoTracking()

                    join gs in _unitOfWork.LabourSCNSubs.GetQueryable().AsNoTracking()
                        on g.SCNId equals gs.SCNId

                    join grns in _unitOfWork.LabourGRNSubs.GetQueryable().AsNoTracking()
                        on gs.RefGRNSubId equals grns.GRNSubId into grnSubGroup

                    from grns in grnSubGroup.DefaultIfEmpty()

                    join grn in _unitOfWork.LabourGRNs.GetQueryable().AsNoTracking()
                        on grns.GRNId equals grn.GRNId into grnGroup

                    from grn in grnGroup.DefaultIfEmpty()

                    join i in _unitOfWork.ItemRepositories.GetQueryable().AsNoTracking()
                        on gs.ItemId equals i.ItemId

                    where g.Customer.CustId == CustId && (g.RouteCardTally == false || g.RouteCardTally==null)
                          && !routeCardSubs.Any(rc => rc.RefLabScnSubid == gs.SCNSubId)

                    select new
                    {
                        gs.SCNSubId,
                        g.SCNNo,
                        g.Suffix,
                        g.SCNDate,
                        
                        ItemIdIN = gs.ItemId,
                        RefGRNNo = grn != null ? grn.GRNNo + grn.Suffix : null,
                        RefDcNo = grn != null ? grn.RefDcNo : null,
                        BatchNo = grn != null ? grn.BatchNo + "/" + gs.SlNo : null,
                        ItemCode = i.ItemCode,
                        ItemName = i.ItemName,
                        UOM = i.MeasureUnit,
                        HSN = i.HSNCode,

                        CategoryName = i.Category != null
                            ? i.Category.CategoryName
                            : null,

                        UnitConvert = i.UnitConvert,
                        AltRate = i.AltRate,

                        gs.AcceptQty,
                        gs.BalQty,
                        gs.UnitPrice,

                        CostCenterId = gs.CostId == 0
                            ? (int?)null
                            : gs.CostId,

                        ProjectNo = gs.CostCenter != null
                            ? gs.CostCenter.ProjectNo
                            : null,

                        Remarks = g.MainRemarks,
                        HeatNo = gs.HeatNo,

                        Customer = g.Customer.CustName
                    }
                ).ToListAsync();


                // Prepare result
                var result = scnData.Select(r =>
                {
                    decimal stockQty = 0;

                    return new Dictionary<string, object>
                    {
                        ["Selected"] = false,
                        ["SCNSubid"] = r.SCNSubId,
                        ["SCNNo"]  = r.SCNNo+r.Suffix,    
                        ["SCNDate"] = r.SCNDate.ToString("dd/MM/yyyy"),
                        ["RefGRNNo"] = r.RefGRNNo ?? "",
                        ["RefDcNo"] = r.RefDcNo ?? "",
                        ["BatchNo"] = r.BatchNo ?? "",
                        ["ItemId"] = r.ItemIdIN,
                        ["ItemCode"] = r.ItemCode ?? "",
                        ["ItemName"] = r.ItemName ?? "",
                        ["UOM"] = r.UOM ?? "",
                        ["HSNCode"] = r.HSN ?? "",
                        ["Category"] = r.CategoryName ?? "",

                        ["Qty"] = r.BalQty,
                        ["BalQty"] = r.BalQty,

                        ["Stock Qty"] = stockQty,

                        ["CostId"] = r.CostCenterId,
                        ["ProjectNo"] = r.ProjectNo ?? "",

                        ["Remarks"] = r.Remarks ?? "",

                        ["UnitConvert"] = (r.UnitConvert == null || r.UnitConvert == 0)? 1: r.UnitConvert,

                        ["AltRate"] = r.AltRate,

                        ["BatchNo"] = r.BatchNo,
                        ["HeatNo"] = r.HeatNo,

                        ["Customer"] = r.Customer ?? string.Empty
                    };
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching SCN details for CustId: {CustId}");

                throw new InvalidOperationException("Failed to retrieve SCN details. Please try again.", ex);
            }
        }


        public async Task<SharadaRouteCardVM> UpsertRouteCardAsync(SharadaRouteCardVM routeCardVM, int screenCode)
        {
            if (routeCardVM == null)
                throw new ArgumentNullException(nameof(routeCardVM));

            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                var currentUser = await _currentUserService.GetUsernameAsync();
                var now = DateTime.Now;

                SharadaRouteCard entity;

                if (routeCardVM.RcId == 0)
                {
                    // CREATE
                    entity = _mapper.Map<SharadaRouteCard>(routeCardVM);

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.SharadaRouteCardSubs =
                        _mapper.Map<List<SharadaRouteCardSub>>(
                            routeCardVM.SharadaRouteCardSubs ?? new());

                    await _unitOfWork.SharadaRoutecards.CreateAsync(entity);
                }
                else
                {
                    // MODIFY
                    entity = await _unitOfWork.SharadaRoutecards
                        .GetQueryable()
                        .Include(x => x.SharadaRouteCardSubs)
                        .FirstOrDefaultAsync(x => x.RcId == routeCardVM.RcId);

                    if (entity == null)
                        throw new Exception("Route Card not found.");

                    // Update header fields
                    _mapper.Map(routeCardVM, entity);

                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    // Synchronize child records
                    var incomingSubs = routeCardVM.SharadaRouteCardSubs ?? new();

                    foreach (var incoming in incomingSubs)
                    {
                        var existing = entity.SharadaRouteCardSubs
                            .FirstOrDefault(x =>
                                x.RcSubId == incoming.RcSubId &&
                                incoming.RcSubId != 0);

                        if (existing != null)
                        {
                            // Update existing child
                            _mapper.Map(incoming, existing);
                        }
                        else
                        {
                            // Add new child
                            var newSub =_mapper.Map<SharadaRouteCardSub>(incoming);

                            newSub.RCId = entity.RcId;

                            entity.SharadaRouteCardSubs.Add(newSub);
                        }
                    }

                    // Identify deleted child records
                    var incomingIds = incomingSubs
                        .Where(x => x.RcSubId != 0)
                        .Select(x => x.RcSubId)
                        .ToHashSet();

                    var removedSubs = entity.SharadaRouteCardSubs
                        .Where(x => x.RcSubId != 0 &&
                                    !incomingIds.Contains(x.RcSubId))
                        .ToList();

                    foreach (var removed in removedSubs)
                    {
                        entity.SharadaRouteCardSubs.Remove(removed);

                        await _unitOfWork.SharadaRoutecardSubs.DeleteAsync(removed);
                    }
                }

                // UPDATE LABOUR SCN ROUTE CARD TALLY
                // Do not depend on LabourSCNSub navigation property.

                var refScnSubIds = (routeCardVM.SharadaRouteCardSubs ?? new())
                    .Where(x => x.RefLabScnSubid.HasValue)
                    .Select(x => x.RefLabScnSubid!.Value)
                    .Distinct()
                    .ToList();

                if (refScnSubIds.Any())
                {
                    var scnIds = await _unitOfWork.LabourSCNSubs
                        .GetQueryable()
                        .Where(x => refScnSubIds.Contains(x.SCNSubId))
                        .Select(x => x.SCNId)
                        .Distinct()
                        .ToListAsync();

                    if (scnIds.Any())
                    {
                        var scnEntities = await _unitOfWork.LabourSCNs
                            .GetQueryable()
                            .Where(x => scnIds.Contains(x.SCNId))
                            .ToListAsync();

                        foreach (var scn in scnEntities)
                        {
                            scn.RouteCardTally = true;
                            scn.SCNTally = true;
                            await _unitOfWork.LabourSCNs.UpdateAsync(scn);
                        }
                    }
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();

                // Return saved Route Card
                var savedEntity = await _unitOfWork.SharadaRoutecards
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(x => x.Item)
                    .Include(x => x.Customer)
                    .FirstOrDefaultAsync(x => x.RcId == entity.RcId);

                if (savedEntity == null)
                    throw new Exception("Saved Route Card could not be retrieved.");

                return _mapper.Map<SharadaRouteCardVM>(savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _logs.LogDeveloperError(ex, "Error while saving Route Card.");

                throw new Exception($"Error while saving Route Card: {ex.Message}", ex);
            }
        }



        public async Task<bool> DeleteRouteCardByIdAsync(int RcId, int screenCode)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var routeCard = await _unitOfWork.SharadaRoutecards
                    .GetQueryable()
                    .Include(x => x.SharadaRouteCardSubs)
                    .FirstOrDefaultAsync(x => x.RcId == RcId);

                if (routeCard == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var changes = new StringBuilder();

                changes.AppendLine($"Route Card Id: {routeCard.RcId}");
                changes.AppendLine($"Total Items: {routeCard.SharadaRouteCardSubs.Count}");

                // Get Labour SCN Sub IDs before deleting Route Card
                var refScnSubIds = routeCard.SharadaRouteCardSubs
                    .Where(x => x.RefLabScnSubid.HasValue)
                    .Select(x => x.RefLabScnSubid!.Value)
                    .Distinct()
                    .ToList();

                // Get related SCN IDs
                var scnIds = new List<int>();

                if (refScnSubIds.Any())
                {
                    scnIds = await _unitOfWork.LabourSCNSubs
                        .GetQueryable()
                        .Where(x => refScnSubIds.Contains(x.SCNSubId))
                        .Select(x => x.SCNId)
                        .Distinct()
                        .ToListAsync();
                }

                // Delete Route Card and its child records
                var deleted = await _unitOfWork.SharadaRoutecards
                    .DeleteAsync(RcId);

                if (!deleted)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Update Labour SCN tally only when no other Route Card
                // references the same Labour SCN.
                if (scnIds.Any())
                {
                    foreach (var scnId in scnIds)
                    {
                        var stillReferenced = await _unitOfWork.SharadaRoutecardSubs
                            .GetQueryable()
                            .AnyAsync(x =>
                                x.RefLabScnSubid.HasValue &&
                                refScnSubIds.Contains(x.RefLabScnSubid.Value) &&
                                x.RCId != RcId);

                        if (!stillReferenced)
                        {
                            var scn = await _unitOfWork.LabourSCNs
                                .GetQueryable()
                                .FirstOrDefaultAsync(x => x.SCNId == scnId);

                            if (scn != null)
                            {
                                scn.RouteCardTally = false;

                                scn.SCNTally = false;

                                await _unitOfWork.LabourSCNs.UpdateAsync(scn);
                            }
                        }
                    }
                }

                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Route Card",
                    action: $"Deleted Route Card: {RcId}",
                    additionalInfo: changes.ToString()
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _logs.LogDeveloperError(
                    ex, $"Failed to delete Route Card: {RcId}");

                throw;
            }
        }


        public async Task<(List<SharadaRouteCardVM> RouteCards, int TotalCount)> SearchRouteCardWithDynamicFilterAsync(int pageNumber, int pageSize,Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.SharadaRoutecards
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(x => x.Customer)
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(s => s.Item)
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(s => s.LabourSCNSub)
                    .AsQueryable();

                if (filters != null)
                {
                    foreach (var filter in filters)
                    {
                        query = RouteCardDynamicWhereBuilder.ApplyFilter(
                            query,
                            filter.Key,
                            filter.Value);
                    }
                }

                var total = await query.CountAsync();

                var list = await query
                    .OrderByDescending(x => x.RcId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<SharadaRouteCardVM>>(list);

                return (vmList, total);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "[SearchRouteCardWithDynamicFilterAsync] Unexpected error");

                throw new InvalidOperationException("Failed to search Route Cards. Please contact support.", ex);
            }
        }

        public static class RouteCardDynamicWhereBuilder
        {
            public static IQueryable<SharadaRouteCard> ApplyFilter(
                IQueryable<SharadaRouteCard> query,
                string field,
                object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString()!.Trim();

                switch (field)
                {
                    case "RcNo":
                        return query.Where(x =>
                            x.RCNo != null &&
                            x.RCNo.Contains(val));

                    case "ItemCode":
                        return query.Where(x =>
                            x.SharadaRouteCardSubs.Any(s =>
                                s.Item.ItemCode != null &&
                                s.Item.ItemCode.Contains(val)));

                    case "ItemName":
                        return query.Where(x =>
                            x.SharadaRouteCardSubs.Any(s =>
                                s.Item.ItemName != null &&
                                s.Item.ItemName.Contains(val)));

                    case "RefLabScnNo":
                        return query.Where(x =>
                            x.SharadaRouteCardSubs.Any(s =>
                                s.LabourSCNSub.LabourSCN.SCNNo != null &&
                               s.LabourSCNSub.LabourSCN.SCNNo.Contains(val)));

                    case "RefGRNo":
                        return query.Where(x =>
                            x.SharadaRouteCardSubs.Any(s =>
                                s.LabourSCNSub.LabourGRNSub.LabourGRN != null &&
                                s.LabourSCNSub.LabourGRNSub.LabourGRN.GRNNo.Contains(val)));

                    case "RefDcNo":
                        return query.Where(x => x.SharadaRouteCardSubs.Any(s =>
                                s.LabourSCNSub.LabourGRNSub.LabourGRN != null &&
                                s.LabourSCNSub.LabourGRNSub.LabourGRN.RefDcNo.Contains(val)));

                    case "CreatedBy":
                        return query.Where(x =>
                            x.CreatedBy != null &&
                            x.CreatedBy.Contains(val));

                    case "FromDate":
                        if (DateTime.TryParse(val, out var fromDate))
                            return query.Where(x => x.CreatedDate >= fromDate);
                        break;

                    case "ToDate":
                        if (DateTime.TryParse(val, out var toDate))
                            return query.Where(x =>
                                x.CreatedDate < toDate.Date.AddDays(1));
                        break;
                }

                return query;
            }
        }

        public async Task<SharadaRouteCardVM?> GetRouteCardByIdAsync(int RcId)
        {
            try
            {
                var entity = await _unitOfWork.SharadaRoutecards
                    .GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(s => s.Item)
                            .ThenInclude(i => i.Category)
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(s => s.LabourSCNSub)
                            .ThenInclude(s => s.LabourSCN)
                    .Include(x => x.SharadaRouteCardSubs)
                        .ThenInclude(s => s.LabourSCNSub)
                            .ThenInclude(s => s.LabourGRNSub)
                                .ThenInclude(g => g.LabourGRN)
                    .FirstOrDefaultAsync(x => x.RcId == RcId);

                if (entity == null)
                    return null;

                var routeCardVM = _mapper.Map<SharadaRouteCardVM>(entity);

                return routeCardVM;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetRouteCardByIdAsync({RcId})");

                return null;
            }
        }

        public async Task<string> GetLastSCNNumberAsync(string suffix)
        {
            try
            {
                var lastGrn = await _unitOfWork.SharadaRoutecards
                            .GetQueryable()
                            .Where(q => q.Suffix == suffix)
                            .OrderByDescending(q => q.RCNo)
                            .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastGrn != null)
                {
                    var parts = lastGrn.RCNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Labour SCN number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Labour number.");
            }
        }


        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        //Companydetails
        public async Task<Companydetails> GetCompanyDetailsAsync()
           => await _commonService.GetCompanyDetailsAsync();


        // 🔹 Customer
        public async Task<CustomerVM?> GetCustomerByIdAsync(int CustId)
           => await _commonService.GetCustomerByIdAsync(CustId);


        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
           => await _commonService.GetItemByItemIdAsync(itemId);

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

    }
}
