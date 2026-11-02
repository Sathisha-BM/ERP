using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService.IRawFishInspection;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using static V.SMART.Shared.BusinessLayer.BusinessService.FishService.VendorCategoryService;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService.RawFishInspectionService
{
    public class RawFishInspectionService : IRawFishInspectionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManager;

        public RawFishInspectionService(IUnitOfWork unitOfWork,ICommonService commonService,ILoggingService loggingService,CurrentUserService currentUserService,IMapper mapper,IStockManagerService stockManager)
            {
                    _unitOfWork = unitOfWork;
                    _commonService = commonService;
                    _loggingService = loggingService;
                    _currentUserService = currentUserService;
                    _mapper = mapper;
                    _stockManager = stockManager;
            }

        // 🔹 Vendors
        public async Task<VendorVM?> GetVendorByIdAsync(int VendorCode)
           => await _commonService.GetVendorByVenerCodeAsync(VendorCode);

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);


        public async Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText)
        {
            return await _commonService.SearchVendorsAsync(searchText);
        }

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
          => await _commonService.GetItemByItemIdAsync(itemId);


        public async Task<List<RawFishGRNAllocationVM>> GetGrnsBySupplier(int SupplierId)
        {
            try
            {
                var rawfishgrns = await _unitOfWork.RawFishGRNAllocationRepositorys
                    .GetQueryable()
                    .Include(i => i.RawFishGRN)
                    .Include(i => i.RawFishGRNAllocationSub)
                         .ThenInclude(i => i.Item)
                    .Where(i => i.SupplierId == SupplierId &&
                                i.RawFishGRNAllocationSub.Any(it => it.BalQty > 0))
                    .ToListAsync();

                return _mapper.Map<List<RawFishGRNAllocationVM>>(rawfishgrns);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error Occured in GetGrnsBySupplier()");
                return new List<RawFishGRNAllocationVM>();
            }
        }

        public async Task<string> GetInspectionNumberAsync(string suffix)
        {
            var lastGrn = await _unitOfWork.RawFishInspections.GetLastInspectionNoAsync(suffix);
            return lastGrn;
        }

        public async Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(int vendorCategoryCode)
        {
            var vendors = await _unitOfWork.Vendors.GetAllAsync();

            return vendors
                .Where(x => x.VendorCategoryCode == vendorCategoryCode)
                .OrderBy(x => x.VendorName)
                .Select(x => new VendorVM
                {
                    VendorCode = x.VendorCode,
                    VendorName = x.VendorName,
                    VendorAddress = x.VendorAddress,
                    VendorCategoryCode = x.VendorCategoryCode
                })
                .ToList();
        }

        public async Task<List<VendorCategoryVM>> GetAllSupplierCategoriesAsync()
        {
            var categories = await _unitOfWork.VendorCategories.GetAllAsync();

            return categories
                .OrderBy(x => x.VendorCategoryName)
                .Select(x => new VendorCategoryVM
                {
                    VendorCategoryCode = x.VendorCategoryCode,
                    VendorCategoryName = x.VendorCategoryName
                })
                .ToList();
        }

        public async Task<RawFishInspectioVm> UpsertINspectionAsync(RawFishInspectioVm fishscnVM, int screenCode)
        {
            if (fishscnVM == null)
                throw new ArgumentNullException(nameof(fishscnVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

           // using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                RawFishInspection entity;

                if (fishscnVM.InspectionId == 0)
                {
                    entity = _mapper.Map<RawFishInspection>(fishscnVM);

                    var NextNumber = await _unitOfWork.RawFishInspections.GetLastInspectionNoAsync(entity.Suffix);
                    entity.InspectionNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.RawInspectionsubs = fishscnVM.RawInspectionsubs.Select(s => _mapper.Map<RawFishInspectionSub>(s)).ToList();

                    //await SetSCNAuthorizationStatusAsync(entity, currentUser);

                    await _unitOfWork.RawFishInspections.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.RawInspectionsubs)
                    {
                        var RefGRNSubId=await _unitOfWork.RawFishGRNAllocationSubRepository.GetQueryable()
                            .Where(q => q.RawFishGRNCode == entity.RefRawFishGRNCode && sub.ItemId == q.ItemId)
                            .Select(q => q.RawFishGRNSubCode)
                            .FirstOrDefaultAsync();
                        if (RefGRNSubId > 0)
                        {
                            await AdjustGRNSubBalanceAsync(RefGRNSubId, 0, (sub.AcceptQty + sub.RejectQty + sub.ReworkQty), "Fish Inspection Creation");
                        }

                        //======= Accecpt=============
                        if (sub.AcceptQty > 0)
                        {

                            await _stockManager.AddOrUpdateStockAsync(sub.ItemId, 1,sub.AcceptQty, 1,"", screenCode, sub.InspectionSubId, entity.InspectionNo, entity.InspectionDate, sub.Remark, allowMultipleAdd: true);
                        }

                        //=======Reject=============
                        if (sub.RejectQty > 0 && sub.ItemId > 0)
                        {
                            await _stockManager.AddOrUpdateStockAsync(sub.ItemId, 6, sub.RejectQty, 1, "", screenCode,
                                sub.InspectionSubId, entity.InspectionNo, entity.InspectionDate, sub.Remark, allowMultipleAdd: true);
                        }

                        //==========Rework============
                        if (sub.ReworkQty > 0)
                        {
                            await _stockManager.AddOrUpdateStockAsync(sub.ItemId, 7, sub.ReworkQty,1, "", screenCode, sub.InspectionSubId, entity.InspectionNo, entity.InspectionDate, sub.Remark, allowMultipleAdd: true);
                        }
                    }

                    changes.AppendLine("Purchase SCN Created.");
                }
                else
                {
                    entity = await _unitOfWork.RawFishInspections.GetQueryable()
                        .Include(q => q.RawInspectionsubs)
                        .FirstOrDefaultAsync(q => q.InspectionId == fishscnVM.InspectionId)
                        ?? throw new InvalidOperationException("Raw Fish Inspection found.");

                    var parentChanges = GetPropertyChanges(entity, fishscnVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(fishscnVM, entity);

                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;
                    entity.NoOfItems = entity.RawInspectionsubs.Count();

                   // await SetSCNAuthorizationStatusAsync(entity, currentUser);

                    await HandleChildUpdatesAsync(entity, fishscnVM.RawInspectionsubs.ToList(), changes, screenCode);

                    changes.AppendLine("Raw Fish Inspection Updated.");
                }
                await _unitOfWork.SaveAsync();

                //await UpdateSCNTallyStatusAsync(fishscnVM.SCNId);
                //await transaction.CommitAsync();

                //await LogChangesAsync(changes, fishscnVM.SCNId == 0 ? "Purchase SCN Created" : "Purchase SCN  Updated");

                var savedEntity = await _unitOfWork.RawFishInspections.GetQueryable()
                    .Include(q => q.RawInspectionsubs)
                    .FirstOrDefaultAsync(q => q.InspectionId == entity.InspectionId);

                return _mapper.Map<RawFishInspectioVm>(savedEntity!);
            }
            catch (Exception ex)
            {
               // await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Failed to upsert Purchase SCN: {fishscnVM.InspectionNo}");
                throw new InvalidOperationException("Failed to save Purchase SCN. Please try again.");
            }
        }

        private async Task AdjustGRNSubBalanceAsync(int? refGRNSubId, decimal oldQty,decimal newQty,string context)
        {
            try
            {
                // 1. Validate GRN Sub ID
                if (!refGRNSubId.HasValue || refGRNSubId.Value <= 0)
                    return;

                // 2. Get GRN Sub record
                var grnSub = await _unitOfWork.RawFishGRNAllocationSubRepository
                    .GetAsync(refGRNSubId.Value);

                if (grnSub == null)
                    return;

                decimal balQty = grnSub.BalQty ?? 0m;

                // 3. Restore the old quantity when editing
                if (oldQty > 0)
                {
                    balQty += oldQty;
                }

                // 4. Validate available balance before consuming
                if (newQty > balQty)
                {
                    throw new InvalidOperationException(
                        $"{context}: Quantity ({newQty}) exceeds available GRN balance ({balQty}).");
                }

                // 5. Deduct the new quantity
                if (newQty > 0)
                {
                    balQty -= newQty;
                }

                // 6. Update GRN Sub balance
                grnSub.BalQty = balQty;

                await _unitOfWork.RawFishGRNAllocationSubRepository
                    .UpdateAsync(grnSub);

                await _unitOfWork.SaveAsync();

                // 7. Calculate total balance for the GRN
                var totalBalQty = await _unitOfWork.RawFishGRNAllocationSubRepository
                    .GetQueryable()
                    .Where(e => e.RawFishGRNCode == grnSub.RawFishGRNCode)
                    .SumAsync(e => e.BalQty ?? 0m);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,$"[AdjustGRNSubBalanceAsync] Error in {context}");

                throw new InvalidOperationException("Failed to adjust GRN balance. Please contact support.", ex);
            }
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

                _loggingService.LogDeveloperError(ex, $"Failed to GetPropertyChanges in Raw Fish Inspection");
                return null;
            }
        }

        private async Task HandleChildUpdatesAsync(RawFishInspection existingInspection,List<RawFishInspectioSubVm> inspectionSubVMs,StringBuilder changes,int screenCode)
        {
            try
            {
                var existingSubs = existingInspection.RawInspectionsubs.ToList();

                var incomingSubIds = inspectionSubVMs
                    .Where(x => x.InspectionSubId > 0)
                    .Select(x => x.InspectionSubId)
                    .ToHashSet();

                // ==========================================
                // 1. DELETE REMOVED CHILD ITEMS
                // ==========================================
                foreach (var sub in existingSubs
                    .Where(s => !incomingSubIds.Contains(s.InspectionSubId))
                    .ToList())
                {
                    decimal oldTotalQty =
                        sub.AcceptQty + sub.RejectQty + sub.ReworkQty;

                    // Restore the quantity to the original GRN allocation.
                    // Prefer the stored GRN sub ID when available.
                    var grnSub = await _unitOfWork.RawFishGRNAllocationSubRepository
                        .GetQueryable()
                        .FirstOrDefaultAsync(q =>
                            q.RawFishGRNCode == existingInspection.RefRawFishGRNCode
                            && q.ItemId == sub.ItemId);

                    if (grnSub != null && oldTotalQty > 0)
                    {
                        await AdjustGRNSubBalanceAsync(
                            grnSub.RawFishGRNSubCode,
                            oldTotalQty,
                            0m,
                            "Raw Fish Inspection - Child Deletion");
                    }

                    await DeleteStockIssueAndTrackAsync(
                        sub.InspectionSubId, sub.ItemId, screenCode);

                    await DeleteStockAddAsync(
                        sub.InspectionSubId, sub.ItemId, screenCode);

                    changes.AppendLine(
                        $"Child Deleted - InspectionSubId: {sub.InspectionSubId}, " +
                        $"Item: {sub.Item?.ItemCode}");

                    await _unitOfWork.RawFishInspectionSubs
                        .DeleteAsync(sub.InspectionSubId);
                }

                // ==========================================
                // 2. ADD NEW CHILD ITEMS
                // ==========================================
                foreach (var subVM in inspectionSubVMs)
                {
                    decimal newTotalQty =subVM.AcceptQty+ subVM.RejectQty+ subVM.ReworkQty;

                    if (subVM.InspectionSubId == 0)
                    {
                        var newSub = _mapper.Map<RawFishInspectionSub>(subVM);
                        newSub.InspectionId = existingInspection.InspectionId;

                        await _unitOfWork.RawFishInspectionSubs.CreateAsync(newSub);

                        // Deduct the new inspection quantity from GRN balance.
                        // InspectionSubId is not the GRN sub ID.
                        var grnSub = await _unitOfWork.RawFishGRNAllocationSubRepository
                            .GetQueryable()
                            .FirstOrDefaultAsync(q =>
                                q.RawFishGRNCode == existingInspection.RefRawFishGRNCode
                                && q.ItemId == subVM.ItemId);

                        if (grnSub != null && newTotalQty > 0)
                        {
                            await AdjustGRNSubBalanceAsync(grnSub.RawFishGRNSubCode,0m, newTotalQty, "Raw Fish Inspection - Child Creation");
                        }

                        changes.AppendLine($"Child Added - ItemCode: {subVM.Itemcode}, " +$"Qty: {newTotalQty}");
                        continue;
                    }

                    // ==========================================
                    // 3. MODIFY EXISTING CHILD ITEMS
                    // ==========================================
                    var existingSub = existingSubs.FirstOrDefault(
                        s => s.InspectionSubId == subVM.InspectionSubId);

                    if (existingSub == null)
                        continue;

                    decimal oldTotalQty =
                        existingSub.AcceptQty
                        + existingSub.RejectQty
                        + existingSub.ReworkQty;

                    // Find the matching GRN allocation.
                    var refGrnSub = await _unitOfWork.RawFishGRNAllocationSubRepository
                        .GetQueryable()
                        .FirstOrDefaultAsync(q =>
                            q.RawFishGRNCode == existingInspection.RefRawFishGRNCode
                            && q.ItemId == subVM.ItemId);

                    // Restore old quantity and consume new quantity.
                    if (refGrnSub != null &&
                        oldTotalQty != newTotalQty)
                    {
                        await AdjustGRNSubBalanceAsync(
                            refGrnSub.RawFishGRNSubCode,
                            oldTotalQty,
                            newTotalQty,
                            "Raw Fish Inspection - Child Update");
                    }

                  

                    // Remove previous stock movements before recreating them.
                    await DeleteStockIssueAndTrackAsync(subVM.InspectionSubId,
                        subVM.ItemId,
                        screenCode);

                    await DeleteStockAddAsync(
                        subVM.InspectionSubId,
                        subVM.ItemId,
                        screenCode);

                    // ACCEPTED STOCK
                    if (subVM.AcceptQty > 0)
                    {
                        await _stockManager.AddOrUpdateStockAsync(subVM.ItemId, 1, subVM.AcceptQty, 1, "", screenCode, subVM.InspectionSubId, existingInspection.InspectionNo,
                            existingInspection.InspectionDate, null, allowMultipleAdd: true);
                    }

                    // REJECTED STOCK
                    if (subVM.RejectQty > 0)
                    {
                        await _stockManager.AddOrUpdateStockAsync(subVM.ItemId,6,subVM.RejectQty, 1,
                            "",screenCode,subVM.InspectionSubId,existingInspection.InspectionNo, existingInspection.InspectionDate, null,allowMultipleAdd: true);
                    }

                    // REWORK STOCK
                    if (subVM.ReworkQty> 0)
                    {
                 
                        await _stockManager.AddOrUpdateStockAsync(subVM.ItemId,7, subVM.ReworkQty,1,"",screenCode,subVM.InspectionSubId,
                            
                            existingInspection.InspectionNo,existingInspection.InspectionDate,null,allowMultipleAdd: true);
                    }

                    // Capture changes before mapping incoming values.
                    var subChanges = GetPropertyChanges(existingSub, subVM);

                    if (!string.IsNullOrWhiteSpace(subChanges))
                    {
                        changes.AppendLine($"Child Updated - ItemCode {subVM.Itemcode}:\n{subChanges}");
                    }

                    // Map first, then update.
                    _mapper.Map(subVM, existingSub);

                    await _unitOfWork.RawFishInspectionSubs.UpdateAsync(existingSub);
                }

                // Save child changes once at the end.
                // The parent service should own the transaction.
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "[HandleChildUpdatesAsync] Failed to update inspection children.");
                throw;
            }
        }

        private async Task DeleteStockIssueAndTrackAsync(int ScnSubId, int itemId, int screenCode)
        {
            try
            {
                var issueIds = await _unitOfWork.StockIssues
                .GetQueryable()
                .Where(s => s.SubItemRefID == ScnSubId && s.ItemId == itemId && s.ScreenCode == screenCode)
                .Select(s => s.IssueId)
                .ToListAsync();

                foreach (var issueid in issueIds)
                {
                    if (issueid > 0)
                        await _stockManager.DeleteStockIssueAsync(issueid);

                    await _unitOfWork.SaveAsync();
                }
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Failed to DeleteStockIssueAndTrackAsync in Purchase SCN");
            }
        }

        private async Task DeleteStockAddAsync(int ScnSubId, int itemId, int screenCode)
        {
            try
            {
                var AddIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == ScnSubId && s.ItemId == itemId && s.ScreenCode == screenCode)
                .Select(s => s.AddId)
                .ToListAsync();

                foreach (var addId in AddIds)
                {
                    if (addId > 0)
                        await _stockManager.DeleteStockAddAsync(addId);

                    await _unitOfWork.SaveAsync();
                }
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Failed to DeleteStockIssueAndTrackAsync in Purchase SCN");
            }
        }


        public async Task<(List<RawFishInspectioVm> Inspections, int TotalCount)>  SearchWithDynamicFilterAsync(int pageNumber,int pageSize, Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.RawFishInspections
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(x => x.RefRawFishGRN)
                    .Include(x => x.Vendor)
                          .ThenInclude(v => v.Category)
                    .Include(x => x.RawInspectionsubs)
                        .ThenInclude(s => s.Item)
                            .ThenInclude(i => i.Category)
                    .Include(x => x.Vendor) 
                    .AsQueryable();

                // Apply dynamic filters
                if (filters != null)
                {
                    foreach (var f in filters)
                    {
                        query = RawFishInspectionFilterBuilder.ApplyFilter(query,f.Key,f.Value);
                    }
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync();

                // Apply sorting and pagination
                var list = await query
                    .OrderByDescending(x => x.InspectionId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Map entities to ViewModels
                var vmList = _mapper.Map<List<RawFishInspectioVm>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,"[RawFishInspection SearchWithDynamicFilterAsync] Unexpected error");

                throw new InvalidOperationException("Failed to retrieve Raw Fish Inspections. Please contact support.",ex);
            }
        }

        
        public static class RawFishInspectionFilterBuilder
        {
            public static IQueryable<RawFishInspection> ApplyFilter(
                IQueryable<RawFishInspection> query,
                string field,
                object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString()!.Trim();

                switch (field)
                {
                    case "InspectionNo":
                        {
                            var input = val;

                            string part1 = input;
                            string part2 = "";

                            int slashIndex = input.IndexOf('/');

                            if (slashIndex > -1)
                            {
                                part1 = input.Substring(0, slashIndex).Trim();
                                part2 = input.Substring(slashIndex + 1).Trim();
                            }

                            return query.Where(x =>
                                (string.IsNullOrEmpty(part1) ||
                                 x.InspectionNo.StartsWith(part1)) &&
                                (string.IsNullOrEmpty(part2) ||
                                 x.Suffix.Contains(part2)));
                        }

                    case "GRNNo":
                        {
                            var input = val;

                            return query.Where(x =>
                                x.RawInspectionsubs.Any(s =>
                                    s.RawFishInspection.RefRawFishGRN.GRNNo.Contains(input)));
                        }

                    case "SupplierCategory":
                        return query.Where(x =>
                            x.Vendor.Category.VendorCategoryName.Contains(val));

                    case "Supplier":
                        return query.Where(x =>
                            x.Vendor.VendorName.Contains(val));

                    case "RefGRNNo":
                        return query.Where(x =>
                            x.RefRawFishGRN.RawFishGRN.GRNNo.Contains(val));

                    case "LotNo":
                        return query.Where(x =>
                            x.RefRawFishGRN.LotNo.Contains(val));

                    case "ItemName":
                        return query.Where(x =>
                            x.RawInspectionsubs.Any(s =>
                                s.Item.ItemName.Contains(val)));

                    case "ItemCode":
                        return query.Where(x =>
                            x.RawInspectionsubs.Any(s =>
                                s.Item.ItemCode.Contains(val)));

                    case "CreatedBy":
                        return query.Where(x =>
                            x.CreatedBy.Contains(val));

                    case "ModifiedBy":
                        return query.Where(x =>
                            x.ModifiedBy.Contains(val));

                    case "FromDate":
                        if (DateTime.TryParse(val, out var fromDate))
                        {
                            fromDate = fromDate.Date;

                            return query.Where(x =>
                                x.InspectionDate >= fromDate);
                        }
                        return query;

                    case "ToDate":
                        if (DateTime.TryParse(val, out var toDate))
                        {
                            toDate = toDate.Date.AddDays(1);

                            return query.Where(x =>
                                x.InspectionDate < toDate);
                        }
                        return query;

                    case "Status":
                        return ApplyStatusFilter(query, val);
                }

                return query;
            }

            private static IQueryable<RawFishInspection> ApplyStatusFilter(
                IQueryable<RawFishInspection> query,
                string status)
            {
                return status switch
                {
                    "Completed" => query.Where(x => x.InspectionTally == true),

                    "Pending" => query.Where(x =>x.InspectionTally == false ),

                      _ => query
                };
            }
        }

        public async Task<List<RawFishInspection>> GetCheckUsersAsync()
        {
            var data = await _unitOfWork.RawFishInspections.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.CheckedBy))
                .GroupBy(x => x.CheckedBy)
                .Select(x => x.First())
                .OrderBy(x => x.CheckedBy)
                .ToList();
        }

        public async Task<List<RawFishInspection>> GetVerifyUsersAsync()
        {
            var data = await _unitOfWork.RawFishInspections.GetAllAsync();

            return data.Where(x => !string.IsNullOrWhiteSpace(x.VerifiedBy))
                .GroupBy(x => x.VerifiedBy)
                .Select(x => x.First())
                .OrderBy(x => x.VerifiedBy)
                .ToList();
        }


        public async Task<RawFishInspectioVm> GetInspectionByIdAsync(int inspectionId)
        {
            try
            {
                var entity = await _unitOfWork.RawFishInspections.GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(q => q.RefRawFishGRN).ThenInclude(s => s.RawFishGRN)
                    .Include(q => q.Vendor).ThenInclude(v => v.Category)
                    .Include(q => q.RawInspectionsubs)
                    .Include(q => q.RawInspectionsubs).ThenInclude(s => s.Item).ThenInclude(c => c.Category).FirstOrDefaultAsync(q => q.InspectionId == inspectionId);

                var scnVM = _mapper.Map<RawFishInspectioVm?>(entity);

                var itemIds = scnVM.RawInspectionsubs.Select(s => s.ItemId).Distinct().ToList();

                return scnVM;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"GetInspectionByIdAsync({inspectionId})");
                return null;
            }
        }

        public async Task<bool> DeleteFishInspectionByIdAsync(int InspectionId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var scn = await _unitOfWork.RawFishInspections
                    .GetQueryable()
                    .Include(e => e.RawInspectionsubs)
                    .FirstOrDefaultAsync(e => e.InspectionId == InspectionId);

                if (scn == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in scn.RawInspectionsubs)
                {
                    var RefGRNSubId=await _unitOfWork.RawFishGRNAllocationSubRepository.GetQueryable()
                                        .Where(q => q.RawFishGRNCode == scn.RefRawFishGRNCode && sub.ItemId == q.ItemId)
                                        .Select(q => q.RawFishGRNSubCode)
                                        .FirstOrDefaultAsync();

                    if (RefGRNSubId > 0)
                    {
                        await AdjustGRNSubBalanceAsync(RefGRNSubId, (sub.AcceptQty + sub.RejectQty + sub.ReworkQty), 0, "Inspection Deletion");
                    }

                    //await DeleteStockIssueAndTrackAsync(sub.InspectionId, sub.ItemId, screenCode);

                    await DeleteStockAddAsync(sub.InspectionSubId, sub.ItemId, screenCode);
                }

                var deleted = await _unitOfWork.RawFishInspections.DeleteAsync(InspectionId);

                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "RawFishInspection",
                    action: $"Deleted Inspection: {scn.InspectionNo}",
                    additionalInfo: $"Inspection Id: {scn.InspectionId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Failed to delete Inspection: {InspectionId}");
                throw;
            }
        }
    }
}
