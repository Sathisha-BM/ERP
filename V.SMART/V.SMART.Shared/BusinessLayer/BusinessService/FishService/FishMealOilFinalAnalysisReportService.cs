using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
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
using static MudBlazor.Colors;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class FishMealOilFinalAnalysisReportService : IFishMealOilFinalAnalysisReportService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManager;

        public FishMealOilFinalAnalysisReportService(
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

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        public async Task<FishMealOilFinalAnalysisReportVM?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork
                    .FishMealOilFinalAnalysisReportRepositorys
                    .GetQueryable()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                    return null;

                return _mapper.Map<FishMealOilFinalAnalysisReportVM>(
                    entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex,$"Failed to get Raw Fish GRN. Code={id}");
                throw;
            }
        }

        public async Task<bool> SaveAsync(FishMealOilFinalAnalysisReportVM model, int screenCode)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                // Set default FAR date
                model.FARDate ??= DateTime.Today;

                // Check duplicate FAR number
                if (!string.IsNullOrWhiteSpace(model.FARNo))
                {
                    var duplicate = await IsDuplicateBillNoAsync(
                        model.FARNo,
                        model.Id);

                    if (duplicate)
                        throw new Exception("FAR No already exists.");
                }

                var currentUser =
                    await _currentUserService.GetUsernameAsync();

                await using var transaction =
                    await _unitOfWork.BeginTransactionAsync();

                FishMealOilFinalAnalysisReport entity;

                // ================= CREATE =================
                if (model.Id == 0)
                {
                    entity = _mapper.Map<FishMealOilFinalAnalysisReport>(model);

                    entity.CreatedDate = DateTime.Now;
                    entity.CreatedBy = currentUser;

                    await _unitOfWork
                        .FishMealOilFinalAnalysisReportRepositorys
                        .CreateAsync(entity);
                }
                // ================= UPDATE =================
                else
                {
                    entity = await _unitOfWork
                        .FishMealOilFinalAnalysisReportRepositorys
                        .FirstOrDefaultAsync(x => x.Id == model.Id);

                    if (entity == null)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Update existing record
                    _mapper.Map(model, entity);

                    // Preserve CreatedBy and CreatedDate
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = currentUser;
                }

                // Save FAR first to generate entity.Id during CREATE
                await _unitOfWork.SaveAsync();// 7. Update RowFishGrn GRNally = 1
               
                
                if (model.refFishProductionId > 0)
                {
                    var grn = await _unitOfWork.Fishmealproductions
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.FishProductionId == model.refFishProductionId);

                    if (grn == null)
                        throw new InvalidOperationException(
                            "Referenced Raw Fish GRN not found.");

                    grn.ProductionMealTally = true;

                    await _unitOfWork.SaveAsync();
                }



                if (model.refFishProductionId > 0)
                {
                    var grn = await _unitOfWork.FishOilProductions
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.FishProductionId == model.refFishProductionId);

                    if (grn == null)
                        throw new InvalidOperationException(
                            "Referenced Raw Fish GRN not found.");

                    grn.ProductionOilTally = true;

                    await _unitOfWork.SaveAsync();
                }

                // Use actual saved entity ID
                int farId = entity.Id;

                // ================= FISH MEAL STOCK =================
                if (model.FishMealDecision == "Accepted")
                {
                    var itemId = await GetOrCreateItemIdByCodeAsync("Meal Bags");

                    await _stockManager.AddOrUpdateStockAsync(
                        itemId: itemId,
                        storeId: 1,
                        qty: Convert.ToInt32(model.FishMealQuantityOfBags),
                        unitPrice: 1m,
                        batchNo: model.LotNumber,
                        screenCode: screenCode,
                        subItemRefId: farId,
                        refNo: model.FARNo,
                        refDate: model.FARDate ?? DateTime.Today,
                        remarks: null,
                        RcSubId: null,
                        allowMultipleAdd: false
                    );
                }

                // ================= FISH OIL STOCK =================
                if (model.FishOilDecision == "Accepted")
                {
                    var itemId = await GetOrCreateItemIdByCodeAsync("Oil Bags");

                    await _stockManager.AddOrUpdateStockAsync(
                        itemId: itemId,
                        storeId: 1,
                        qty: Convert.ToInt32(model.FishOilQuantityOfBags),
                        unitPrice: 1m,
                        batchNo: model.LotNumber,
                        screenCode: screenCode,
                        subItemRefId: farId,
                        refNo: model.FARNo,
                        refDate: model.FARDate ?? DateTime.Today,
                        remarks: null,
                        RcSubId: null,
                        allowMultipleAdd: false
                    );
                }

                // Save stock changes
                await _unitOfWork.SaveAsync();

                // Commit transaction
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex,"Failed to save Fish Meal & Oil Final Analysis Report.");
                throw;
            }
        }


        // =====================================================
        // DUPLICATE BILL NO
        // =====================================================

        public async Task<bool>
            IsDuplicateBillNoAsync(
                string billNo,
                int? excludeCode = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                    billNo))
                {
                    return false;
                }


                billNo =
                    billNo.Trim();


                var query =
                    _unitOfWork
                        .FishMealOilFinalAnalysisReportRepositorys
                        .GetQueryable()
                        .Where(x =>
                            x.FARNo != null &&
                            x.FARNo.Trim() == billNo);


                if (excludeCode.HasValue)
                {
                    query = query.Where(x =>
                        x.Id !=
                        excludeCode.Value);
                }


                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"Failed to check duplicate Bill No. " +
                    $"BillNo={billNo}");

                throw;
            }
        }


        public async Task<List<FishMealOilFinalAnalysisReportVM>> GetAllAsync()
        {
            var reports = await _unitOfWork
                .FishMealOilFinalAnalysisReportRepositorys
                .GetQueryable()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return _mapper.Map<List<FishMealOilFinalAnalysisReportVM>>(reports);
        }


        public async Task<(bool CanDelete, string Message)> CanDeleteAsync(int reportId, int screenCode)
        {
            var report = await _unitOfWork
                .FishMealOilFinalAnalysisReportRepositorys
                .GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == reportId);

            if (report == null)
            {
                return (false, "Fish Meal Oil Final Analysis Report not found.");
            }

            // Add dependent-record checks here if required.

            return (true, "Report can be deleted.");
        }

        public async Task<bool> DeleteAsync(int reportId ,int screenCode)
        {
            var repository = _unitOfWork
                .FishMealOilFinalAnalysisReportRepositorys;

            var report = await repository
                .GetQueryable()
                .FirstOrDefaultAsync(x => x.Id == reportId);

            if (report == null)
                return false;

            repository.DeleteAsync(report);


            if (report.refFishProductionId > 0)
            {
                var fishMeal = await _unitOfWork.Fishmealproductions
                    .GetQueryable()
                    .FirstOrDefaultAsync(x =>
                        x.FishProductionId == report.refFishProductionId);

                if (fishMeal != null)
                {
                    fishMeal.ProductionMealTally = false;
                }
            }

            // ================= RESET FISH OIL TALLY =================

            if (report.refFishProductionId > 0)
            {
                var fishOil = await _unitOfWork.FishOilProductions
                    .GetQueryable()
                    .FirstOrDefaultAsync(x =>
                        x.FishOilProductionId == report.refFishProductionId);

                if (fishOil != null)
                {
                    fishOil.ProductionOilTally = false;
                }
            }

            var itemid = await GetOrCreateItemIdByCodeAsync("Meal Bags");

            await DeleteStockAddAsync(report.Id, itemid, screenCode);

            var itemid2 = await GetOrCreateItemIdByCodeAsync("Oil Bags");

            await DeleteStockAddAsync(report.Id, itemid2, screenCode);

            await _unitOfWork.SaveAsync();

            return true;
        }

        public async Task<string> GetNextFARNoAsync()
        {
            var lastFARNo = await _unitOfWork
                .FishMealOilFinalAnalysisReportRepositorys
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.FARNo != null && x.FARNo != "")
                .OrderByDescending(x => x.Id)
                .Select(x => x.FARNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastFARNo) &&
                int.TryParse(lastFARNo, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }

            return nextNumber.ToString("D3");
        }


        //public async Task<List<ProductionReBaggingLotSubVM>> GetAvailableLotsAsync()
        //{
        //    var data = await _unitOfWork.FishProductionPlans
        //        .GetQueryable()
        //        .AsNoTracking()
        //        .Where(x => x.BalQty > 0)
        //        .ToListAsync();

        //    return data
        //        .Select(x => new ProductionReBaggingLotSubVM
        //        {
        //            RawFishGRNSubCode = x.RawFishGRNSubCode,
        //            LotNo = x.Lotno,
        //            AvailableBags = x.BalQty,
        //            SelectedBags = 0,
        //            Quantity = 0
        //        })
        //        .Where(x => !string.IsNullOrWhiteSpace(x.LotNo))
        //        .ToList();
        //}

        public async Task<List<FishMealOilFinalAnalysisReportVM>> GetAvailableLotsAsync()
        {
            var result = new List<FishMealOilFinalAnalysisReportVM>();

            // 2. Fish meal production lots
            var mealLots = await _unitOfWork.Fishmealproductions
                .GetQueryable()
                .AsNoTracking()
                .Where(x =>
                    x.ProductionMealTally == false &&
                    !string.IsNullOrWhiteSpace(x.LotNo))
                .Select(x => new FishMealOilFinalAnalysisReportVM
                {
                    LotNumber = x.LotNo,
                    FishMealQuantityOfBags = x.BagsProduced,
                    refFishProductionId=x.FishMealProductionId

                })
                .ToListAsync();

            result.AddRange(mealLots);

            return result;
        }

        public async Task<FishMealOilFinalAnalysisReportVM?> GetFishOilBatchNumbersAsync(string lotno)
        {
            try
            {
                var oilBatch = await _unitOfWork.FishOilProductions
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x => x.LotNo == lotno)
                    .Select(x => new FishMealOilFinalAnalysisReportVM
                    {
                        BatchNumber = x.LotNo,
                        FishOilQuantityOfBags = (int)x.ProducedOilQtyKg
                    })
                    .FirstOrDefaultAsync();

                return oilBatch;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex,"An Error Occurred in GetFishOilBatchNumbersAsync");

                return null;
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
                var item = await _unitOfWork.ItemRepositories.FirstOrDefaultAsync(x => x.ItemCode == itemCode);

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

        private async Task DeleteStockAddAsync(int reportId, int itemId, int screenCode)
        {
            try
            {
                var AddIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == reportId && s.ItemId == itemId && s.ScreenCode == screenCode)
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

                await _logs.LogDeveloperError(ex, $"Failed to DeleteStockIssueAndTrackAsync in Purchase SCN");
            }
        }
    }
}


