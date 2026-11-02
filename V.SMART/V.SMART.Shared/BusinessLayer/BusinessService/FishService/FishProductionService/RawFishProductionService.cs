using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService.IFishProductionService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using V.SMART.Shared.Data.FishModel.RawFishProduction;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService.FishProductionService
{
    public  class RawFishProductionService : IRawFishProductionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManager;

        public RawFishProductionService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            ILoggingService loggingService,
            CurrentUserService currentUserService,
            IMapper mapper,  IStockManagerService stockManager)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _mapper = mapper;
            _stockManager = stockManager;

        }

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        public async Task<decimal> GetStockForItemsAsync(string itemcode)
        {
            var itemid=await GetOrCreateItemIdByCodeAsync(itemcode);
            return await _stockManager.GetStockForItemAsync(itemid, 1);
        }

        public async Task<List<FishProductionPlanVM>> GetRawFishProductionByIdAsync()
        {
            var rawFishInspection = await _unitOfWork
                .RawFishInspectionSubs
                .GetQueryable()
                .Where(i => i.BalQty > 0)
                .Include(i => i.RawFishInspection)
                    .ThenInclude(r => r.RefRawFishGRN)
                        .ThenInclude(g => g.RawFishGRN)
                .Include(i => i.Item)
                .ToListAsync();

            if (rawFishInspection == null || !rawFishInspection.Any())
            {
                throw new Exception("Raw fish production not found.");
            }

            var rawFishProduction = rawFishInspection.Select(i => new FishProductionPlanVM
                {
                    FishProductionPlanId = 0,
                    FishProductionId = 0,
                    LotNo = i.RawFishInspection?.RefRawFishGRN?.LotNo ?? string.Empty,
                    FishType = i.Item?.ItemCode ?? string.Empty,
                    VehicleNo = i.RawFishInspection?.RefRawFishGRN?.RawFishGRN?.VehicleNo ?? string.Empty,
                    ActualQtyKg = i.BalQty,
                    PlannedQtyKg = i.BalQty,
                    RefinspectionSubid=i.InspectionSubId,
                    ItemId=i.ItemId,
            })
                .ToList();

            return rawFishProduction;
        }

        public async Task<int> SaveProductionAsync(FishProduction request,int screenCode)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.ProductionNo))
                throw new InvalidOperationException(
                    "Production number is required.");

            if (request.Plans == null || request.Plans.Count == 0)
                throw new InvalidOperationException(
                    "At least one raw fish lot is required.");

            if (request.Plans.Any(x =>
                x.PlannedQtyKg <= 0 || x.ItemId <= 0 ||
                x.RefinspectionSubid <= 0))
            {
                throw new InvalidOperationException(
                    "Each production lot must have a valid item, inspection reference, and planned quantity.");
            }

            if ((request.Materials ?? new List<FishProductionMaterial>())
                .Any(x => x.UsedQty < 0))
            {
                throw new InvalidOperationException(
                    "Material used quantity cannot be negative.");
            }

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                FishProduction? entity = null;

                if (request.FishProductionId > 0)
                {
                    entity = await _unitOfWork.Fishproductions
                        .GetQueryable()
                        .Include(x => x.Plans)
                        .Include(x => x.MealProductions)
                        .Include(x => x.Materials)
                        .Include(x => x.OilProductions)
                        .FirstOrDefaultAsync(
                            x => x.FishProductionId == request.FishProductionId);

                    if (entity == null)
                    {
                        throw new KeyNotFoundException(
                            $"Fish production {request.FishProductionId} was not found.");
                    }
                }

                bool isNew = entity == null;

                // Preserve previous plan balances and IDs before editing.
                var oldPlans = isNew
                    ? new List<FishProductionPlan>()
                    : entity!.Plans.Select(x => new FishProductionPlan
                    {
                        FishProductionPlanId = x.FishProductionPlanId,
                        ItemId = x.ItemId,
                        RefinspectionSubid = x.RefinspectionSubid,
                        PlannedQtyKg = x.PlannedQtyKg,
                        LotNo = x.LotNo
                    }).ToList();

                if (isNew)
                {
                    entity = new FishProduction
                    {
                        CreatedBy = currentUser,
                        CreatedAt = now
                    };
                }
                else
                {
                    entity!.ModifiedBy = currentUser;
                    entity.ModifiedAt = now;
                }

                // Update header.
                entity!.ProductionNo = request.ProductionNo.Trim();
                entity.ProductionDate = request.ProductionDate;
                entity.Suffix = request.Suffix;
                entity.Plant = request.Plant;
                entity.ProductionStartTime = request.ProductionStartTime;
                entity.ProductionEndTime = request.ProductionEndTime;
                entity.CheckedBy = request.CheckedBy;
                entity.VerifiedBy = request.VerifiedBy;
                entity.Status = FishProductionStatus.Completed;

                if (isNew)
                {
                    await _unitOfWork.Fishproductions.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();
                }

                // Synchronize all production child rows.
                SyncPlans(entity, request.Plans.ToList());

                SyncMealProductions(
                    entity,
                    (request.MealProductions ??
                        new List<FishMealProduction>()).ToList());

                SyncMaterials(
                    entity,
                    (request.Materials ??
                        new List<FishProductionMaterial>()).ToList());

                SyncOilProductions(
                    entity,
                    (request.OilProductions ??
                        new List<FishOilProduction>()).ToList());

                await _unitOfWork.SaveAsync();

                // Reconcile inspection balances using the previous and new quantities.
                var oldBalances = oldPlans
                    .Where(x => x.RefinspectionSubid > 0)
                    .GroupBy(x => x.RefinspectionSubid)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.PlannedQtyKg));

                var newBalances = entity.Plans
                    .Where(x => x.RefinspectionSubid > 0)
                    .GroupBy(x => x.RefinspectionSubid)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.PlannedQtyKg));

                foreach (var inspectionSubId in
                    oldBalances.Keys.Union(newBalances.Keys))
                {
                    oldBalances.TryGetValue(inspectionSubId, out decimal oldQty);
                    newBalances.TryGetValue(inspectionSubId, out decimal newQty);

                    if (oldQty == newQty)
                        continue;

                    await AdjustRawFishInspectionBalanceAsync(
                        inspectionSubId,
                        oldQty: oldQty,
                        newQty: newQty,
                        context: $"Fish Production {entity.ProductionNo}");
                }

                // Issue/update raw fish stock.
                // The plan row ID is the stable child reference.
                foreach (var plan in entity.Plans)
                {
                    await _stockManager.IssueOrUpdateStockAsync(
                        itemId: plan.ItemId ??0,
                        storeId: 1, // Confirm this is the raw fish production store.
                        issueQty: plan.PlannedQtyKg,
                        unitPrice: 1m, // Replace with your actual costing rule.
                        batchNo: null,
                        screenCode: screenCode,
                        subItemRefId: plan.FishProductionPlanId,
                        refNo: entity.ProductionNo,
                        refDate: entity.ProductionDate,
                        rcSubId: null,
                        allowMultipleIssue: false);
                }

                // Issue/update material stock using actual UsedQty.
                foreach (var material in entity.Materials)
                {
                    if (material.UsedQty <= 0)
                        continue;

                    if (material.ItemId <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Inventory ItemId is missing for material '{material.MaterialName}'.");
                    }

                    var itemid = await GetOrCreateItemIdByCodeAsync(material.MaterialName);

                    await _stockManager.IssueOrUpdateStockAsync( itemId: itemid, storeId: 1, issueQty: material.UsedQty, unitPrice: 1m, 
                        batchNo: material.BatchNo,screenCode: screenCode,subItemRefId: material.FishProductionMaterialId,refNo: entity.ProductionNo,
                        refDate: entity.ProductionDate,rcSubId: null,allowMultipleIssue: false);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return entity.FishProductionId;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex,$"Failed to save Fish Production: {request.ProductionNo}");
                throw;
            }
        }
        private async Task AdjustRawFishInspectionBalanceAsync(int? refInspectionSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refInspectionSubId.HasValue || refInspectionSubId.Value <= 0)
                    return;

                var inspectionSub = await _unitOfWork.RawFishInspectionSubs
                    .GetAsync(refInspectionSubId.Value);

                if (inspectionSub == null)
                    throw new InvalidOperationException(
                        $"{context}: Raw fish inspection record not found.");

                // Restore the previous quantity when editing.
                if (oldQty > 0)
                    inspectionSub.BalQty += oldQty;

                if (newQty < 0)
                    throw new InvalidOperationException(
                        $"{context}: Quantity cannot be negative.");

                // Validate against the restored available balance.
                if (newQty > inspectionSub.BalQty)
                    throw new InvalidOperationException(
                        $"{context}: Quantity cannot exceed the available inspection balance.");

                // Deduct the new quantity.
                if (newQty > 0)
                    inspectionSub.BalQty -= newQty;

                await _unitOfWork.RawFishInspectionSubs.UpdateAsync(inspectionSub);

                await _unitOfWork.SaveAsync();
            }
            catch (InvalidOperationException ex)
            {
                await _loggingService.LogDeveloperError(ex, $"[AdjustRawFishInspectionBalance] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"[AdjustRawFishInspectionBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to adjust raw fish inspection balance. Please contact support.");
            }
        }

        public async Task<string> GetProductionNumberAsync(string suffix)       
        {
            try
            {
                var lastProd = await _unitOfWork.Fishproductions
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.ProductionNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastProd != null)
                {
                    var parts = lastProd.ProductionNo.Split('/');

                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error generating production number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate production number.");
            }
        }

        private async Task<int> GetOrCreateItemIdByCodeAsync(string itemCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(itemCode))
                    throw new ArgumentException("ItemCode is required.", nameof(itemCode));

                itemCode = itemCode.Trim();

                // 1. Check whether the item already exists
                var item = await _unitOfWork.ItemRepositories
                    .FirstOrDefaultAsync(x => x.ItemCode == itemCode);

                if (item != null)
                {
                    // Return existing ItemId; do not create a duplicate
                    return item.ItemId;
                }

                // 3. Create a new item with sample values
                item = new Item
                {
                    ItemCode = itemCode,
                    ItemName = ".",
                    BtOtorMfg = "BtOt",
                    MeasureUnit = "NOS",
                    PurchaseUnit = "NOS",
                    HSNCode = "998873",
                    SACCode = "998873",
                    IsServcL = "Y",
                    IsServcS = "Y",
                    CategoryCode = 0,
                    Remarks = "Auto-created item",
                    CreatedDate = DateTime.Now
                };

                // 4. Validate the entity
                var results = new List<ValidationResult>();
                var context = new ValidationContext(item);

                if (!Validator.TryValidateObject(item, context, results, true))
                {
                    var errors = string.Join(", ", results.Select(x => x.ErrorMessage));
                    throw new Exception($"Item validation failed: {errors}");
                }

                // 5. Save the item
                await _unitOfWork.ItemRepositories.CreateAsync(item);
                await _unitOfWork.SaveAsync();

                // 6. Return the newly generated ItemId
                return item.ItemId;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,$"Error in GetOrCreateItemIdByCodeAsync for ItemCode: {itemCode}");
                throw;
            }
        }

        public async Task<(List<FishProduction> fishProductionVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber,int pageSize,Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.Fishproductions
                    .GetQueryable()
                    .Include(x => x.Plans)
                    .Include(x => x.MealProductions)
                    .Include(x => x.Materials)
                    .Include(x => x.OilProductions)
                    .AsQueryable();

                if (filters != null)
                {
                    foreach (var filter in filters)
                    {
                        query = FishProductionFilterBuilder.ApplyFilter(
                            query,
                            filter.Key,
                            filter.Value);
                    }
                }

                var totalCount = await query.CountAsync();

                var list = await query
                    .AsNoTracking()
                    .AsSplitQuery()
                    .OrderByDescending(x => x.FishProductionId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<FishProduction>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,"Error in SearchWithDynamicFilterAsync (FishProduction)");
                throw new InvalidOperationException("Failed to load fish production list.",ex);
            }
        }

        public static class FishProductionFilterBuilder
        {
            public static IQueryable<FishProduction> ApplyFilter(
                IQueryable<FishProduction> query,
                string field,
                object value)
            {
                try
                {
                    if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                        return query;

                    string val = value.ToString()!.Trim();

                    switch (field)
                    {
                        case "ProductionNo":
                            return query.Where(x =>
                                x.ProductionNo != null &&
                                x.ProductionNo.Contains(val));

                        case "Plant":
                            return query.Where(x =>
                                x.Plant != null &&
                                x.Plant.Contains(val));

                        case "Status":
                            return ApplyStatusFilter(query, val);

                        case "CreatedBy":
                            return query.Where(x =>
                                x.CreatedBy != null &&
                                x.CreatedBy.Contains(val));

                        case "CheckedBy":
                            return query.Where(x =>
                                x.CheckedBy != null &&
                                x.CheckedBy.Contains(val));

                        case "VerifiedBy":
                            return query.Where(x =>
                                x.VerifiedBy != null &&
                                x.VerifiedBy.Contains(val));

                        case "FromDate":
                            if (DateTime.TryParse(val, out var fromDate))
                            {
                                return query.Where(x =>
                                    x.ProductionDate >= fromDate.Date);
                            }
                            return query;

                        case "ToDate":
                            if (DateTime.TryParse(val, out var toDate))
                            {
                                return query.Where(x =>
                                    x.ProductionDate < toDate.Date.AddDays(1));
                            }
                            return query;

                        case "LotNo":
                            return query.Where(x =>
                                x.Plans.Any(p =>
                                    p.LotNo != null &&
                                    p.LotNo.Contains(val)));

                        case "VehicleNo":
                            return query.Where(x =>
                                x.Plans.Any(p =>
                                    p.VehicleNo != null &&
                                    p.VehicleNo.Contains(val)));

                        case "FishType":
                            return query.Where(x =>
                                x.Plans.Any(p =>
                                    p.FishType != null &&
                                    p.FishType.Contains(val)));

                        default:
                            return query;
                    }
                }
                catch
                {
                    return query;
                }
            }

            private static IQueryable<FishProduction> ApplyStatusFilter(
                IQueryable<FishProduction> query,
                string status)
            {
                try
                {
                    if (Enum.TryParse<FishProductionStatus>(
                            status, true, out var parsedStatus))
                    {
                        return query.Where(x =>
                            x.Status == parsedStatus);
                    }

                    return query;
                }
                catch
                {
                    return query;
                }
            }
        }

        public async Task<FishProduction?> GetProductionForEditAsync(int productionId)
        {
            try
            {
                if (productionId <= 0)
                    throw new ArgumentException("Invalid production ID.", nameof(productionId));

                var production = await _unitOfWork.Fishproductions
                    .GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Plans)
                    .Include(x => x.MealProductions)
                    .Include(x => x.Materials)
                    .Include(x => x.OilProductions)
                    .FirstOrDefaultAsync(x => x.FishProductionId == productionId);

                if (production == null)
                {
                    throw new KeyNotFoundException($"Fish production with ID {productionId} was not found.");
                }

                return production;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,"Error in GetProductionForEditAsync (FishProduction)");
                throw;
            }
        }

        private static void SyncPlans(FishProduction entity, List<FishProductionPlan> requested)
        {
            entity.Plans ??= new List<FishProductionPlan>();

            SyncChildren(
                entity.Plans,
                requested,
                x => x.FishProductionPlanId,
                (target, source) =>
                {
                    target.LotNo = source.LotNo;
                    target.VehicleNo = source.VehicleNo;
                    target.FishType = source.FishType;
                    target.PlannedQtyKg = source.PlannedQtyKg;
                    target.RefinspectionSubid = source.RefinspectionSubid;
                    target.ItemId = source.ItemId;
                },
                source => new FishProductionPlan
                {
                    FishProductionId = entity.FishProductionId,
                    LotNo = source.LotNo,
                    VehicleNo = source.VehicleNo,
                    FishType = source.FishType,
                    PlannedQtyKg = source.PlannedQtyKg,
                    RefinspectionSubid = source.RefinspectionSubid,
                    ItemId = source.ItemId
                });
        }

        private static void SyncMealProductions(
            FishProduction entity,
            List<FishMealProduction> requested)
        {
            entity.MealProductions ??= new List<FishMealProduction>();

            SyncChildren(
                entity.MealProductions,
                requested ?? new List<FishMealProduction>(),
                x => x.FishMealProductionId,
                (target, source) =>
                {
                    target.LotNo = source.LotNo;
                    target.PlannedQtyKg = source.PlannedQtyKg;
                    target.ProducedQtyKg = source.ProducedQtyKg;
                    target.BagsProduced = source.BagsProduced;
                    target.BagWeightKg = source.BagWeightKg;
                },
                source => new FishMealProduction
                {
                    FishProductionId = entity.FishProductionId,
                    LotNo = source.LotNo,
                    PlannedQtyKg = source.PlannedQtyKg,
                    ProducedQtyKg = source.ProducedQtyKg,
                    BagsProduced = source.BagsProduced,
                    BagWeightKg = source.BagWeightKg
                });
        }

        private static void SyncMaterials(
            FishProduction entity,
            List<FishProductionMaterial> requested)
        {
            entity.Materials ??= new List<FishProductionMaterial>();

            SyncChildren(
                entity.Materials,
                requested ?? new List<FishProductionMaterial>(),
                x => x.FishProductionMaterialId,
                (target, source) =>
                {
                    target.ItemId = source.ItemId;
                    target.MaterialName = source.MaterialName;
                    target.LotNo = source.LotNo;
                    target.BatchNo = source.BatchNo;
                    target.LotNo = source.LotNo;
                    target.PlannedQty = source.PlannedQty;
                    target.UsedQty = source.UsedQty;
                },
                source => new FishProductionMaterial
                {
                    FishProductionId = entity.FishProductionId,
                    ItemId = source.ItemId,
                    MaterialName = source.MaterialName,
                    BatchNo = source.BatchNo,
                    LotNo = source.LotNo,
                    PlannedQty = source.PlannedQty,
                    UsedQty = source.UsedQty
                });
        }

        private static void SyncOilProductions(FishProduction entity, List<FishOilProduction> requested)
        {
            entity.OilProductions ??= new List<FishOilProduction>();

            SyncChildren(
                entity.OilProductions,
                requested ?? new List<FishOilProduction>(),
                x => x.FishOilProductionId,
                (target, source) =>
                {
                    target.LotNo = source.LotNo;
                    target.FishType = source.FishType;
                    target.RawQtyKg = source.RawQtyKg;
                    target.PlannedOilQtyKg = source.PlannedOilQtyKg;
                    target.ProducedOilQtyKg = source.ProducedOilQtyKg;
                },
                source => new FishOilProduction
                {
                    FishProductionId = entity.FishProductionId,
                    LotNo = source.LotNo,
                    FishType = source.FishType,
                    RawQtyKg = source.RawQtyKg,
                    PlannedOilQtyKg = source.PlannedOilQtyKg,
                    ProducedOilQtyKg = source.ProducedOilQtyKg
                });
        }

        private static void SyncChildren<TEntity>(ICollection<TEntity> existing, IEnumerable<TEntity> requested, Func<TEntity, int> getId, Action<TEntity, TEntity> update, Func<TEntity, TEntity> create) where TEntity : class
        {
            var requestedRows = requested.ToList();
            var existingRows = existing.ToList();

            var requestedIds = requestedRows
                .Select(getId)
                .Where(id => id > 0)
                .ToHashSet();

            // Remove rows deleted from the submitted form.
            foreach (var row in existingRows)
            {
                int id = getId(row);

                if (id > 0 && !requestedIds.Contains(id))
                    existing.Remove(row);
            }

            foreach (var source in requestedRows)
            {
                int id = getId(source);

                var target = id > 0
                    ? existing.FirstOrDefault(x => getId(x) == id)
                    : null;

                if (target != null)
                {
                    update(target, source);
                }
                else
                {
                    existing.Add(create(source));
                }
            }
        }

        public async Task<bool> DeleteProductionAsync(int productionId,int screenCode)
        {
            if (productionId <= 0)
                throw new ArgumentException("Invalid fish production ID.",nameof(productionId));

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var production = await _unitOfWork.Fishproductions
                    .GetQueryable()
                    .Include(x => x.Plans)
                    .Include(x => x.MealProductions)
                    .Include(x => x.Materials)
                    .Include(x => x.OilProductions)
                    .FirstOrDefaultAsync(x => x.FishProductionId == productionId);

                if (production == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                var changes = new StringBuilder();

                // 1. Restore the raw-fish inspection balances.
                // Group by inspection sub-row to handle multiple plans
                // referring to the same inspection row.
                var planGroups = production.Plans
                    .Where(x => x.RefinspectionSubid > 0)
                    .GroupBy(x => x.RefinspectionSubid)
                    .Select(g => new
                    {
                        InspectionSubId = g.Key,
                        TotalQty = g.Sum(x => x.PlannedQtyKg),
                        LotNos = string.Join(
                            ", ",
                            g.Select(x => x.LotNo)
                             .Where(lot => !string.IsNullOrWhiteSpace(lot))
                             .Distinct())
                    })
                    .ToList();

                foreach (var plan in planGroups)
                {
                    if (plan.TotalQty <= 0)
                        continue;

                    await AdjustRawFishInspectionBalanceAsync(plan.InspectionSubId,oldQty: plan.TotalQty,newQty: 0m,context:$"Fish Production Deletion {production.ProductionNo}, " + $"Lot {plan.LotNos}");

                   

                    changes.AppendLine( $"Restored raw fish quantity: {plan.TotalQty} kg, " + $"Inspection Sub ID: {plan.InspectionSubId}, " + $"Lot: {plan.LotNos}");
                }

                if (production != null)
                {
                    foreach (var plan in production.Plans)
                    {
                        await DeleteStockIssueAndTrackAsync(plan.FishProductionPlanId, plan.ItemId ??0, screenCode);
                    }
                }

                if (production != null)
                {
                    foreach (var plan in production.Materials)
                    {
                        var itemid = await GetOrCreateItemIdByCodeAsync(plan.MaterialName);
                        await DeleteStockIssueAndTrackAsync(plan.FishProductionMaterialId, itemid, screenCode);
                    }
                }

                // 3. Delete the production and its dependent rows.
                await _unitOfWork.Fishproductions.DeleteAsync(production);

                await _unitOfWork.SaveAsync();

                // 4. Commit only after the balance changes and deletion succeed.
                await transaction.CommitAsync();

                // 5. Audit log after successful commit.
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Fish Production List",
                    action: $"Deleted Fish Production: {production.ProductionNo}",
                    additionalInfo:
                        $"FishProductionId: {production.FishProductionId}" +
                        Environment.NewLine +
                        $"Production Date: {production.ProductionDate:dd/MM/yyyy}" +
                        Environment.NewLine +
                        changes);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex,$"Failed to delete Fish Production ID: {productionId}");
                throw;
            }
        }

        private async Task DeleteStockIssueAndTrackAsync(int productiomSubId, int itemId, int screenCode)
        {
            var issueId = await _unitOfWork.StockIssues
                .GetQueryable()
                .Where(s => s.SubItemRefID == productiomSubId && s.ItemId == itemId && s.ScreenCode == screenCode)
                .Select(s => s.IssueId)
                .FirstOrDefaultAsync();

            if (issueId > 0)
                await _stockManager.DeleteStockIssueAsync(issueId);

            await _unitOfWork.SaveAsync();
        }




    }
}
