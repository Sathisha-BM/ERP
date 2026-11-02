using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using static MudBlazor.Icons;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class ProductionReBaggingService : IProductionReBaggingService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManager;

        public ProductionReBaggingService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper,
            IStockManagerService stockManager)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
            _stockManager = stockManager;
        }

        public async Task<List<ProductionReBaggingLotVM>> GetAvailableLotsAsync()
        {
            try
            {
                var data = await _unitOfWork
                    .FishMealOilFinalAnalysisReportRepositorys
                    .GetQueryable()
                    .AsNoTracking()

                    // Only accepted Fish Meal reports
                    .Where(x => x.FishMealDecision == "Accepted")

                    // Exclude reports already entered in ReBagging
                    .Where(x => !_unitOfWork
                        .productionReBaggingSubRepositorys
                        .GetQueryable()
                        .Any(s => s.RawFishGRNSubCode == x.Id))

                    .Select(x => new ProductionReBaggingLotVM
                    {
                        Id = x.Id,
                        LotNo = x.LotNumber,
                        BalQty = (int) x.FishMealQuantityOfBags
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Error occurred in GetAvailableLotsAsync");

                return new List<ProductionReBaggingLotVM>();
            }
        }



        public async Task<string> GetNextRBFMNoAsync()
    {
        var lastNo = await _unitOfWork.ProductionReBaggingRepositorys
            .GetQueryable()
            .AsNoTracking()
            .OrderByDescending(x => x.ReBaggingMixingFishMealId)
            .Select(x => x.RBFMNo)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(lastNo))
        {
            var parts = lastNo.Split('-');

            if (parts.Length == 2 &&
                int.TryParse(parts[1], out int currentNumber))
            {
                nextNumber = currentNumber + 1;
            }
        }

        return $"RBFM-{nextNumber:D4}";
    }


        // Get an existing record for modification
        public async Task<ProductionReBaggingLotVM?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork
                .ProductionReBaggingRepositorys
                .GetQueryable()
                .AsNoTracking()
                .Include(x => x.ReBaggingMixingFishMealSubs)
                .FirstOrDefaultAsync(
                    x => x.ReBaggingMixingFishMealId == id);

            if (entity == null)
                return null;

            return _mapper.Map<ProductionReBaggingLotVM>(entity);
        }

        // Save a new record
        public async Task<ProductionReBaggingLotVM> SaveAsync(ProductionReBaggingLotVM model,int screenCode)
        {
            try
            {
                if (model.ProductionReBaggingLotSubVM == null ||
                    model.ProductionReBaggingLotSubVM.Count == 0)
                {
                    throw new InvalidOperationException("Please select at least one lot.");
                }

                ValidateLots(model.ProductionReBaggingLotSubVM);

                var entity = _mapper.Map<ReBaggingMixingFishMeal>(model);

                entity.ReBaggingMixingFishMealId = 0;
                entity.CreatedDate = DateTime.Now;

                foreach (var sub in entity.ReBaggingMixingFishMealSubs)
                {
                    sub.ReBaggingMixingFishMealSubId = 0;
                    sub.ReBaggingMixingFishMealId = 0;
                }

                await _unitOfWork.ProductionReBaggingRepositorys.CreateAsync(entity);

                await _unitOfWork.SaveAsync();

                foreach (var row in model.PackingRows)
                {
                    if (row.SlNo == 1 || row.SlNo == 2)
                    {
                        var itemid = await GetOrCreateItemIdByCodeAsync(row.MaterialName);

                        await _stockManager.IssueOrUpdateStockAsync(itemId: itemid, storeId: 1, issueQty: row.Qty, unitPrice: 1m,
                            batchNo: model.LotNo, screenCode: screenCode, subItemRefId: entity.ReBaggingMixingFishMealId, refNo: model.RBFMNo,
                            refDate: entity.RBFMDate, rcSubId: null, allowMultipleIssue: false);

                    }
                }

                return _mapper.Map<ProductionReBaggingLotVM>(entity);
            }
            catch(Exception ex)
            {
                await _logs.LogDeveloperError(ex, "An Error Occured in SaveAsync");
                return null;
            }
        }

        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
                  => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        // Modify an existing record
        public async Task<ProductionReBaggingLotVM> ModifyAsync(ProductionReBaggingLotVM model)
        {
            if (model.ReBaggingMixingFishMealId <= 0)
            {
                throw new InvalidOperationException(
                    "A valid RBFM record ID is required.");
            }

            if (model.ProductionReBaggingLotSubVM == null ||
                model.ProductionReBaggingLotSubVM.Count == 0)
            {
                throw new InvalidOperationException(
                    "Please select at least one lot.");
            }

            ValidateLots(model.ProductionReBaggingLotSubVM);

            // Load existing master and child records
            var entity = await _unitOfWork
                .ProductionReBaggingRepositorys
                .GetQueryable()
                .Include(x => x.ReBaggingMixingFishMealSubs)
                .FirstOrDefaultAsync(
                    x => x.ReBaggingMixingFishMealId ==
                         model.ReBaggingMixingFishMealId);

            if (entity == null)
            {
                throw new InvalidOperationException(
                    "RBFM record not found.");
            }

            // Update master fields
            entity.RBFMNo = model.RBFMNo;
            entity.RBFMDate = model.RBFMDate;
            entity.CodeNo = model.CodeNo;
            entity.BatchNo = model.BatchNo;
            entity.CheckedBy = model.CheckedBy;
            entity.VerifiedBy = model.VerifiedBy;
            entity.ModifiedBy = model.ModifiedBy;
            entity.ModifiedDate = DateTime.Now;

            //// Remove existing child records
            //_unitOfWork .productionReBaggingSubRepositorys.re(entity.ReBaggingMixingFishMealSubs);

            //entity.ReBaggingMixingFishMealSubs.Clear();

            // Add updated child records
            foreach (var subVM in model.ProductionReBaggingLotSubVM)
            {
                var sub = _mapper.Map<ReBaggingMixingFishMealSub>(subVM);

                sub.ReBaggingMixingFishMealSubId = 0;
                sub.ReBaggingMixingFishMealId =
                    entity.ReBaggingMixingFishMealId;

                entity.ReBaggingMixingFishMealSubs.Add(sub);
            }

            // Commit master and child changes
            await _unitOfWork.SaveAsync();

            return _mapper.Map<ProductionReBaggingLotVM>(entity);
        }

        // Server-side validation
        private static void ValidateLots(
            List<ProductionReBaggingLotSubVM> lots)
        {
            if (lots.Any(x =>
                x.RawFishGRNSubCode <= 0 ||
                x.SelectedBags <= 0 ||
                x.SelectedBags > x.AvailableBags))
            {
                throw new InvalidOperationException(
                    "Enter a valid selected bag quantity for every lot.");
            }
        }



        public async Task<( List<ProductionReBaggingLotVM> grnVMs,int TotalCount)> SearchWithDynamicFilterAsync(
         int pageNumber,
         int pageSize,
         Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.ProductionReBaggingRepositorys
                .GetQueryable()
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.ReBaggingMixingFishMealSubs)
                .AsQueryable();

            // Apply dynamic filters
            // Apply Dynamic Filters
            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = RBFMFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            // Get total count before pagination
            int totalCount = await query.CountAsync();

            // Validate pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Max(1, pageSize);

            var records = await query
                .OrderByDescending(x => x.ReBaggingMixingFishMealId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map to RBFM ViewModel
            var vmList = _mapper.Map<List<ProductionReBaggingLotVM>>(records);

            return (vmList, totalCount);
        }



    public static class RBFMFilterBuilder
    {
        public static IQueryable<ReBaggingMixingFishMeal> ApplyFilter(
            IQueryable<ReBaggingMixingFishMeal> query,
            string field,
            object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return query;

            string searchValue = value.ToString()!;

            switch (field)
            {
                case "RBFMNo":
                    query = query.Where(x =>
                        x.RBFMNo != null &&
                        x.RBFMNo.Contains(searchValue));
                    break;

                case "CodeNo":
                    query = query.Where(x =>
                        x.CodeNo != null &&
                        x.CodeNo.Contains(searchValue));
                    break;

                case "BatchNo":
                    query = query.Where(x =>
                        x.BatchNo != null &&
                        x.BatchNo.Contains(searchValue));
                    break;

                case "CheckedBy":
                    query = query.Where(x =>
                        x.CheckedBy != null &&
                        x.CheckedBy.Contains(searchValue));
                    break;

                case "VerifiedBy":
                    query = query.Where(x =>
                        x.VerifiedBy != null &&
                        x.VerifiedBy.Contains(searchValue));
                    break;

                case "RBFMDate":
                    if (DateTime.TryParse(searchValue, out var date))
                    {
                        query = query.Where(x =>
                            x.RBFMDate.Date == date.Date);
                    }
                    break;
            }

            return query;
        }
}



        public async Task<bool> IsDocumentUploaded(int invId)
        {
            try
            {
                return await _unitOfWork.Correspondances.GetQueryable()
                    .AnyAsync(c =>
                        c.ReferenceType == "Purchase GRN" &&
                        c.DocumentType == "Correspondence" &&
                        c.ReferenceId == invId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in IsDocumentUploaded()");
                return false;
            }
        }

        public async Task<(bool CanDelete, string Message)> DeleteRBFMByIdAsync(int grnId, int screenCode)
        {
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                var rbfm = await _unitOfWork
                    .ProductionReBaggingRepositorys
                    .GetQueryable()
                    .Include(x => x.ReBaggingMixingFishMealSubs)
                    .Include(x => x.PackingRows)
                    .FirstOrDefaultAsync(x => x.ReBaggingMixingFishMealId == grnId);
                
                if (rbfm == null)
                {
                    await transaction.RollbackAsync();
                    return (true, "Production ReBaggingFishMeal can be safely deleted.");
                }

                // Delete child records first if cascade delete is not configured.
                if (rbfm.ReBaggingMixingFishMealSubs != null &&
                    rbfm.ReBaggingMixingFishMealSubs.Any())
                {
                    foreach (var sub in rbfm.ReBaggingMixingFishMealSubs.ToList())
                    {
                        _unitOfWork.productionReBaggingSubRepositorys.DeleteAsync(sub);
                    }
                }

                // Delete RBFM master record.
                await _unitOfWork .ProductionReBaggingRepositorys.DeleteAsync(rbfm);

                foreach (var plan in rbfm.PackingRows)
                {
                    var itemid = await GetOrCreateItemIdByCodeAsync(plan.MaterialName);
                    await DeleteStockIssueAndTrackAsync(rbfm.ReBaggingMixingFishMealId, itemid, screenCode);
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return (true, "Production ReBaggingFishMeal can be safely deleted.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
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
                    CategoryCode = 2,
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
                await _logs.LogDeveloperError(ex, $"Error in GetOrCreateItemIdByCodeAsync for ItemCode: {itemCode}");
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
