using AutoMapper;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class RawFishGRNAllocationService : IRawFishGRNAllocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public RawFishGRNAllocationService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            ILoggingService loggingService,
            CurrentUserService currentUserService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _mapper = mapper;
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

        public async Task<List<UnitAndTankLinkVM>> GetPlantCodesAsync()
        {
            var links = await _unitOfWork.UnitAndTankLinkRepository.GetAllAsync();

            return links
                .Where(x => !string.IsNullOrWhiteSpace(x.UnitCode))
                .GroupBy(x => x.UnitCode)
                .Select(g => new UnitAndTankLinkVM
                {
                    UnitCode = g.Key
                })
                .OrderBy(x => x.UnitCode)
                .ToList();
        }

        public async Task<List<RawFishGRNAllocation>> GetCheckUsersAsync()
        {
            var data = await _unitOfWork.RawFishGRNAllocationRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.CheckedBy))
                .GroupBy(x => x.CheckedBy)
                .Select(x => x.First())
                .OrderBy(x => x.CheckedBy)
                .ToList();
        }

        public async Task<List<RawFishGRNAllocation>> GetVerifyUsersAsync()
        {
            var data = await _unitOfWork.RawFishGRNAllocationRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.VerifiedBy))
                .GroupBy(x => x.VerifiedBy)
                .Select(x => x.First())
                .OrderBy(x => x.VerifiedBy)
                .ToList();
        }


        public async Task<List<string>> GetVechicleAsync()
        {
            var data = await _unitOfWork.RawFishGRNRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.VehicleNo))
                .Select(x => x.VehicleNo.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }





        // =====================================================
        // GET BY CODE
        // =====================================================

        public async Task<RawFishGRNAllocationVM?> GetRawFishGRNAsync(
            int code)
        {
            try
            {
                var entity = await _unitOfWork.RawFishGRNAllocationRepositorys
                    .GetQueryable()
                    .Include(x => x.Vendorcategory)
                    .Include(x => x.Vendor)
                    .Include(x => x.RawFishGRNAllocationSub)
                        .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(x => x.RawFishGRNCode == code);

                if (entity == null)
                {
                    return null;
                }

                return _mapper.Map<RawFishGRNAllocationVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to get Raw Fish GRN. Code={code}");

                throw;
            }
        }


        //public async Task<string> GenerateRawFishLotNoAsync()
        //{
        //    var lastLot = await _unitOfWork
        //        .RawFishGRNAllocationRepositorys
        //        .GetLatestAsync(
        //            x => !string.IsNullOrWhiteSpace(x.LotNo),
        //            x => x.RawFishGRNCode);

        //    var nextNumber = 1;

        //    if (lastLot != null &&
        //        !string.IsNullOrWhiteSpace(lastLot.LotNo))
        //    {
        //        // Example:
        //        // 2309/5118-07

        //        var lotNo = lastLot.LotNo.Trim();

        //        var lastPart = lotNo
        //            .Split('-')
        //            .LastOrDefault();

        //        if (int.TryParse(lastPart, out var lastNumber))
        //        {
        //            nextNumber = lastNumber + 1;
        //        }
        //    }

        //    return $"{DateTime.Today:ddMM}/{nextNumber:D3}";
        //}




        public async Task<string> GenerateRawFishGRNNoAsync()
        {
            var lastGRN = await _unitOfWork.RawFishGRNAllocationRepositorys
                .GetLatestAsync(
                    x => true,
                    x => x.RawFishGRNCode);

            var nextNumber = 1;

            if (lastGRN != null &&
                !string.IsNullOrWhiteSpace(lastGRN.GRNNo))
            {
                // If GRNNo is like GRN000001
                var numberPart = lastGRN.GRNNo
                    .Replace("GRN", "")
                    .Trim();

                if (int.TryParse(numberPart, out var lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{nextNumber:D3}";
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<List<RawFishGRNAllocationVM>>
            GetAllRawFishGRNAsync()
        {
            try
            {
                var entities = await _unitOfWork
                    .RawFishGRNAllocationRepositorys
                    .GetQueryable()
                    .Include(x => x.Vendorcategory)
                    .Include(x => x.Vendor)
                    .OrderByDescending(x =>
                        x.RawFishGRNCode)
                    .ToListAsync();

                return _mapper.Map<List<RawFishGRNAllocationVM>>(
                    entities);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Failed to get Raw Fish GRN list.");

                throw;
            }
        }

        // =====================================================
        // DELETE
        // =====================================================

        //public async Task<bool> DeleteRawFishGRNAsync(
        //    int code)
        //{
        //    try
        //    {
        //        var entity =
        //            await _unitOfWork
        //                .RawFishGRNAllocationRepositorys
        //                .GetQueryable()
        //                .FirstOrDefaultAsync(x =>
        //                    x.RawFishGRNCode == code);

        //        if (entity == null)
        //        {
        //            return false;
        //        }


        //        _unitOfWork.RawFishGRNAllocationRepositorys.DeleteAsync(entity);


        //        await _unitOfWork.SaveAsync();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        await _loggingService.LogDeveloperError(
        //            ex,
        //            $"Failed to delete Raw Fish GRN. Code={code}");

        //        throw;
        //    }
        //}

        public async Task<bool> DeleteRawFishGRN(int allocationCode)
        {
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Get allocation record
                var allocation = await _unitOfWork
                    .RawFishGRNAllocationRepositorys
                    .GetQueryable()
                    .FirstOrDefaultAsync(
                        x => x.RawFishGRNCode == allocationCode);

                if (allocation == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Store original GRN reference
                var refGRNCode = allocation.RefFishGRNCode;

                // Delete allocation record
                await _unitOfWork.RawFishGRNAllocationRepositorys
                    .DeleteAsync(allocation);

                // Reset GRNTally in the original GRN table
                if (refGRNCode > 0)
                {
                    var grn = await _unitOfWork.RawFishGRNRepositorys
                        .GetQueryable()
                        .FirstOrDefaultAsync(
                            x => x.RawFishGRNCode == refGRNCode);

                    if (grn != null)
                    {
                        // Check whether another allocation references this GRN
                        var anotherAllocationExists = await _unitOfWork
                            .RawFishGRNAllocationRepositorys
                            .GetQueryable()
                            .AnyAsync(x =>
                                x.RefFishGRNCode == refGRNCode &&
                                x.RawFishGRNCode != allocationCode);

                        if (!anotherAllocationExists)
                        {
                            grn.GRNTally = false;
                        }
                    }
                }

                // Save changes and commit
                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<List<RawFishGRNAllocationVM>> GetAllAsync()
        {
            var data = await _unitOfWork.RawFishGRNAllocationRepositorys.GetAllAsync();

            return _mapper.Map<List<RawFishGRNAllocationVM>>(data);
        }

        //public async Task<List<UnitAndTankLinkVM>> GetTanksByPlantAsync(string plant)
        //{
        //    var plants = await _unitOfWork.UnitAndTankLinkRepository.GetAllAsync();

        //         return plants
        //        .Where(x => x.UnitCode == plant)
        //        .Select(x => new UnitAndTankLinkVM
        //        {
        //            UnitAndTankLinkCode = x.UnitAndTankLinkCode,
        //            TankCode = x.TankCode,
        //            UnitCode = x.UnitCode
        //        })
        //        .ToList();
        //}


        public async Task<List<UnitAndTankLinkVM>> GetTanksByPlantAsync(string plant)
        {
            if (string.IsNullOrWhiteSpace(plant))
                return new List<UnitAndTankLinkVM>();

            var data = await _unitOfWork
                .UnitAndTankLinkRepository
                .GetAllAsync();

            return data
                .Where(x => x.UnitCode == plant)
                .Where(x => !string.IsNullOrWhiteSpace(x.TankCode))
                .Select(x => new UnitAndTankLinkVM
                {
                    UnitAndTankLinkCode = x.UnitAndTankLinkCode,
                    UnitCode = x.UnitCode,
                    TankCode = x.TankCode
                })
                .GroupBy(x => x.TankCode)
                .Select(x => x.First())
                .ToList();
        }




        //public async Task<RawFishGRNAllocationVM> CreateRawFishGRNAsync(RawFishGRNAllocationVM model)
        //{
        //    try
        //    {


        //        // ------------------------------------------------
        //        // Validate duplicate Bill No
        //        // ------------------------------------------------
        //        if (!string.IsNullOrWhiteSpace(model.Lotno))
        //        {
        //            var duplicate = await IsDuplicateBillNoAsync(model.Lotno);

        //            if (duplicate)
        //            {
        //                throw new Exception("Bill No already exists.");
        //            }
        //        }

        //        // ------------------------------------------------
        //        // Generate GRN Number
        //        // ------------------------------------------------
        //        //  model.GRNNo = await GenerateGRNNoAsync();


        //        // ------------------------------------------------
        //        // GRN Date
        //        // ------------------------------------------------
        //        if (model.GRNDate == default)
        //        {
        //            model.GRNDate = DateTime.Today;
        //        }

        //        // ------------------------------------------------
        //        // Map VM -> Entity
        //        // ------------------------------------------------
        //        var entity = _mapper.Map<RawFishGRNAllocation>(model);

        //        // ------------------------------------------------
        //        // Audit
        //        // ------------------------------------------------
        //        var currentUser = await _currentUserService.GetUsernameAsync();
        //        entity.CreatedDate = DateTime.Now;
        //        entity.CreatedBy = currentUser;


        //        // If required:
        //        // entity.CreatedBy = currentUser;

        //        // ------------------------------------------------
        //        // ADD ENTITY
        //        // ------------------------------------------------
        //        await _unitOfWork.RawFishGRNAllocationRepositorys.CreateAsync(entity);

        //        // ------------------------------------------------
        //        // SAVE
        //        // ------------------------------------------------
        //        await _unitOfWork.SaveAsync();

        //        // ------------------------------------------------
        //        // Return created VM
        //        // ------------------------------------------------
        //        return _mapper.Map<RawFishGRNAllocationVM>(entity);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _loggingService.LogDeveloperError(
        //            ex,
        //            "Failed to create Raw Fish GRN.");

        //        throw;
        //    }
        //}

        //  public async Task<RawFishGRNAllocationVM> CreateRawFishGRNAsync(
        //RawFishGRNAllocationVM model)
        //  {
        //      try
        //      {
        //          // ------------------------------------------------
        //          // 1. Validate duplicate Lot No
        //          // ------------------------------------------------
        //          if (!string.IsNullOrWhiteSpace(model.Lotno))
        //          {
        //              var duplicate = await IsDuplicateBillNoAsync(model.Lotno);

        //              if (duplicate)
        //              {
        //                  throw new Exception("Bill No already exists.");
        //              }
        //          }

        //          // ------------------------------------------------
        //          // 2. GRN Date
        //          // ------------------------------------------------
        //          if (model.GRNDate == default)
        //          {
        //              model.GRNDate = DateTime.Today;
        //          }

        //          // ------------------------------------------------
        //          // 3. Current User
        //          // ------------------------------------------------
        //          var currentUser =
        //              await _currentUserService.GetUsernameAsync();

        //          // ------------------------------------------------
        //          // 4. Map VM -> MAIN Entity
        //          // -------------------------------------------------
        //          var mainEntity =_mapper.Map<RawFishGRNAllocation>(model);

        //          mainEntity.RawFishGRNAllocationSub = model.RawFishGRNAllocationSubVM.Select(s => _mapper.Map<RawFishGRNAllocationSub>(s)).ToList();

        //          mainEntity.CreatedDate = DateTime.Now;
        //          mainEntity.CreatedBy = currentUser;

        //          mainEntity.RawFishGRNAllocationSub =
        //              (model.RawFishGRNAllocationSubVM
        //                  ?? new List<RawFishGRNAllocationSubVM>())
        //              .Select(s =>
        //              {
        //                  var subEntity =
        //                      _mapper.Map<RawFishGRNAllocationSub>(s);

        //                  // Establish the parent-child relationship
        //                  subEntity.RawFishGRNAllocation = mainEntity;

        //                  return subEntity;
        //              })
        //              .ToList();

        //          // ------------------------------------------------
        //          // 5. Create MAIN record
        //          // ------------------------------------------------
        //          await _unitOfWork.RawFishGRNAllocationRepositorys
        //              .CreateAsync(mainEntity);



        //          // ------------------------------------------------
        //          // 7. Save MAIN + SUB
        //          // ------------------------------------------------
        //          await _unitOfWork.SaveAsync();

        //          // ------------------------------------------------
        //          // 8. Return created VM
        //          // ------------------------------------------------
        //          return _mapper.Map<RawFishGRNAllocationVM>(
        //              mainEntity);



        //      }
        //      catch (Exception ex)
        //      {
        //          await _loggingService.LogDeveloperError(
        //              ex,
        //              "Failed to create Raw Fish GRN.");

        //          throw;
        //      }
        //  }



        public async Task<RawFishGRNAllocationVM> CreateRawFishGRNAsync(
            RawFishGRNAllocationVM model)
        {
            try
            {
                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                // 1. Validate duplicate Lot No
                if (!string.IsNullOrWhiteSpace(model.Lotno))
                {
                    var duplicate = await IsDuplicateBillNoAsync(model.Lotno);

                    if (duplicate)
                    {
                        throw new InvalidOperationException(
                            "Bill No already exists.");
                    }
                }

                // 2. Set GRN Date
                if (model.GRNDate == default)
                {
                    model.GRNDate = DateTime.Today;
                }

                // 3. Get Current User
                var currentUser =
                    await _currentUserService.GetUsernameAsync();

                // 4. Map VM to Main Entity
                var mainEntity =
                    _mapper.Map<RawFishGRNAllocation>(model);

                mainEntity.CreatedDate = DateTime.Now;
                mainEntity.CreatedBy = currentUser;

                // 5. Map Sub-Records and Establish Relationship
                mainEntity.RawFishGRNAllocationSub =
                    (model.RawFishGRNAllocationSubVM
                        ?? new List<RawFishGRNAllocationSubVM>())
                    .Select(s =>
                    {
                        var subEntity =
                            _mapper.Map<RawFishGRNAllocationSub>(s);

                        subEntity.RawFishGRNAllocation = mainEntity;

                        return subEntity;
                    })
                    .ToList();

                // 6. Create Main Record
                await _unitOfWork.RawFishGRNAllocationRepositorys
                    .CreateAsync(mainEntity);

                // 7. Save Main + Sub Records
                await _unitOfWork.SaveAsync();


                // 7. Update RowFishGrn GRNally = 1
                if (model.RefFishGRNCode > 0)
                {
                    var grn = await _unitOfWork.RawFishGRNRepositorys
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.RawFishGRNCode == model.RefFishGRNCode);

                    if (grn == null)
                        throw new InvalidOperationException(
                            "Referenced Raw Fish GRN not found.");

                    grn.GRNTally = true;

                    await _unitOfWork.SaveAsync();
                }



                // 8. Return Created VM
                return _mapper.Map<RawFishGRNAllocationVM>(mainEntity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Failed to create Raw Fish GRN.");

                throw;
            }
        }





        //// =====================================================
        //// UPDATE
        //// =====================================================

        //public async Task<RawFishGRNAllocationVM>
        //    UpdateRawFishGRNAsync(
        //        RawFishGRNAllocationVM model)
        //{
        //    try
        //    {
        //        if (model.RawFishGRNCode <= 0)
        //        {
        //            throw new Exception(
        //                "Invalid Raw Fish GRN code.");
        //        }


        //        // ------------------------------------------------
        //        // Duplicate Bill Check
        //        // ------------------------------------------------

        //        if (!string.IsNullOrWhiteSpace(model.Lotno))
        //        {
        //            var duplicate = await IsDuplicateBillNoAsync(
        //                    model.Lotno,
        //                    model.RawFishGRNCode);

        //            if (duplicate)
        //            {
        //                throw new Exception(
        //                    "Bill No already exists.");
        //            }
        //        }


        //        // ------------------------------------------------
        //        // Find Existing
        //        // ------------------------------------------------

        //        var entity =
        //            await _unitOfWork
        //                .RawFishGRNAllocationRepositorys
        //                .GetQueryable()
        //                .FirstOrDefaultAsync(x =>
        //                    x.RawFishGRNCode ==
        //                    model.RawFishGRNCode);


        //        if (entity == null)
        //        {
        //            throw new Exception(
        //                "Raw Fish GRN not found.");
        //        }


        //        // ------------------------------------------------
        //        // Preserve GRN No
        //        // ------------------------------------------------

        //        var existingGRNNo = entity.GRNNo;


        //        // ------------------------------------------------
        //        // Map
        //        // ------------------------------------------------

        //        _mapper.Map(model,entity);

        //        entity.RawFishGRNAllocationSub = model.RawFishGRNAllocationSubVM .Select(s => _mapper.Map<RawFishGRNAllocationSub>(s)) .ToList();


        //        // Never change GRN number during update
        //        entity.GRNNo =existingGRNNo;


        //        // ------------------------------------------------
        //        // Audit
        //        // ------------------------------------------------



        //        var currentUser = await _currentUserService.GetUsernameAsync();
        //        entity.ModifiedDate = DateTime.Now;
        //        entity.ModifiedBy = currentUser;


        //        // entity.ModifiedBy = currentUser;


        //        // ------------------------------------------------
        //        // Save
        //        // ------------------------------------------------

        //        _unitOfWork.RawFishGRNAllocationRepositorys.UpdateAsync(entity);

        //        await _unitOfWork.SaveAsync();


        //        return _mapper.Map<RawFishGRNAllocationVM>(entity);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _loggingService.LogDeveloperError(
        //            ex,
        //            $"Failed to update Raw Fish GRN. " +
        //            $"Code={model.RawFishGRNCode}");

        //        throw;
        //    }
        //}


        public async Task<RawFishGRNAllocationVM> UpdateRawFishGRNAsync(
            RawFishGRNAllocationVM model)
        {
            try
            {
                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                if (model.RawFishGRNCode <= 0)
                {
                    throw new InvalidOperationException(
                        "Invalid Raw Fish GRN code.");
                }

                // 1. Check duplicate Lot No, excluding current record
                if (!string.IsNullOrWhiteSpace(model.Lotno))
                {
                    var duplicate = await IsDuplicateBillNoAsync(
                        model.Lotno,
                        model.RawFishGRNCode);

                    if (duplicate)
                    {
                        throw new InvalidOperationException(
                            "Bill No already exists.");
                    }
                }

                // 2. Load existing main record and sub-records
                var entity = await _unitOfWork
                    .RawFishGRNAllocationRepositorys
                    .GetQueryable()
                    .Include(x => x.RawFishGRNAllocationSub)
                    .FirstOrDefaultAsync(x =>
                        x.RawFishGRNCode == model.RawFishGRNCode);

                if (entity == null)
                {
                    throw new InvalidOperationException(
                        "Raw Fish GRN not found.");
                }

                // 3. Preserve generated GRN No and existing sub-record collection
                var existingGRNNo = entity.GRNNo;
                var existingSubs = entity.RawFishGRNAllocationSub.ToList();

                // 4. Update main record fields
                _mapper.Map(model, entity);

                // Restore the tracked collection before synchronizing children
                entity.RawFishGRNAllocationSub = existingSubs;

                // Do not change generated GRN No
                entity.GRNNo = existingGRNNo;

                // 5. Replace existing sub-records
                // Requires EF Core orphan deletion/cascade configuration.
                entity.RawFishGRNAllocationSub.Clear();

                var subVMs = model.RawFishGRNAllocationSubVM
                            ?? new List<RawFishGRNAllocationSubVM>();

                foreach (var subVM in subVMs)
                {
                    var subEntity =
                        _mapper.Map<RawFishGRNAllocationSub>(subVM);

                    // Establish parent-child relationship
                    subEntity.RawFishGRNAllocation = entity;

                    entity.RawFishGRNAllocationSub.Add(subEntity);
                }

                // 6. Set audit fields
                var currentUser =
                    await _currentUserService.GetUsernameAsync();

                entity.ModifiedDate = DateTime.Now;
                entity.ModifiedBy = currentUser;

                // 7. Save changes
                // The entity is tracked by EF Core, so SaveAsync is sufficient
                // when GetQueryable() returns a tracking query.
                await _unitOfWork.SaveAsync();

                // 8. Return updated record
                return _mapper.Map<RawFishGRNAllocationVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to update Raw Fish GRN. " +
                    $"Code={model?.RawFishGRNCode}");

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
                        .RawFishGRNAllocationRepositorys
                        .GetQueryable()
                        .Where(x =>
                            x.LotNo != null &&
                            x.LotNo.Trim() == billNo);


                if (excludeCode.HasValue)
                {
                    query = query.Where(x =>
                        x.RawFishGRNCode !=
                        excludeCode.Value);
                }


                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to check duplicate Bill No. " +
                    $"BillNo={billNo}");

                throw;
            }
        }

        public async Task<List<RawFishGRNVM>> GetVendorGrns(int supplierid)
        {
            try
            {
                var grns = await _unitOfWork.RawFishGRNRepositorys.GetQueryable()
                         .Where(x => x.SupplierId == supplierid && x.GRNTally == false).ToListAsync();

                return _mapper.Map<List<RawFishGRNVM>>(grns);
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<RawFishGRNAllocationVM?> GetRawFishGRNByIdAsync(int grnCode)
        {
            var entity = await _unitOfWork
                .RawFishGRNAllocationRepositorys
                .GetQueryable()
                .Include(x => x.RawFishGRNAllocationSub)
                .ThenInclude(i => i.Item)
                .Include(v => v.RawFishGRN)
                .FirstOrDefaultAsync(x => x.RawFishGRNCode == grnCode);

            if (entity == null)
                return null;

            return _mapper.Map<RawFishGRNAllocationVM>(entity);
        }


        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText, int? custId = null)
          => await _commonService.SearchItemsAsync(searchText, custId);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
       => await _commonService.GetItemByItemIdAsync(itemId);

        public Task<PurchaseRowFishInvoice?> GetLastInvAsync(int VendorCode)
        {
            throw new NotImplementedException();
        }


        public async Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode)
        {
            try
            {
                var grn = await _unitOfWork.RawFishGRNAllocationRepositorys
                                .GetQueryable()
                                .Include(e => e.RawFishGRNAllocationSub)
                                .Where(e => e.RawFishGRNCode == grnId).FirstOrDefaultAsync();

                if (grn == null)
                    return (true, "Purchase GRN can be safely deleted.");

                var grnSubIds = grn.RawFishGRNAllocationSub
                    .Select(es => es.RawFishGRNSubCode)
                    .ToList();

                bool hasSCN = await _unitOfWork.PurchaseRowFishInvoiceSubRepositorys
                    .GetQueryable()
                    .AnyAsync(qs =>
                        qs.RawFishGRNSubCode.HasValue &&
                        grnSubIds.Contains(qs.RawFishGRNSubCode.Value));

                if (hasSCN)
                    return (false, "Cannot delete this Purchase GRN as a SCN transaction exists.");


                var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                                .Where(sa =>
                                grnSubIds.Contains(sa.SubItemRefID) &&
                                sa.ScreenCode == screenCode &&
                                sa.BalQty < sa.AddQty)
                                .AnyAsync();

                if (usedStock)
                    return (false, "Cannot delete Purchase GRN. Some sub-items have already been transacted/issued.");


                //if (grn.GRNCancel || grn.ShortClose)
                //    return (false, "Cannot delete this Purchase GRN as it is Cancelled or Short Closed.");


                //if (grn.PurchaseGRNSubs.Any(es => es.ItemCancel))
                //    return (false, "Cannot delete this Purchase GRN as one or more GRN items are cancelled.");


                return (true, "Purchase GRN can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in CanDeleteGRNAsync for GRNId: {grnId}");
                throw new Exception("Error checking PurchaseGRN delete eligibility", ex);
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
                await _loggingService.LogDeveloperError(ex, "Error in IsDocumentUploaded()");
                return false;
            }
        }


        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);



        public async Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode)
        {
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Get allocation record
                var allocation = await _unitOfWork.RawFishGRNAllocationRepositorys.GetQueryable()
                    .FirstOrDefaultAsync(x => x.RawFishGRNCode == GRNId);

                if (allocation == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // Store original GRN reference
                var refGRNCode = allocation.RefFishGRNCode;

                // Delete allocation record
                await _unitOfWork.RawFishGRNAllocationRepositorys.DeleteAsync(allocation);

                // Reset GRNTally in the original GRN table
                if (refGRNCode > 0)
                {
                    var grn = await _unitOfWork.RawFishGRNRepositorys.GetQueryable().FirstOrDefaultAsync(
                            x => x.RawFishGRNCode == refGRNCode);

                    if (grn != null)
                    {
                        grn.GRNTally = false;
                    }
                }

                // Save changes and commit
                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<(List<RawFishGRNAllocationVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.RawFishGRNAllocationRepositorys
                         .GetQueryable()
                         .AsSplitQuery()
                         .Include(e => e.Vendor)
                        .Include(e => e.RawFishGRNAllocationSub)
                             .ThenInclude(s => s.Item)
                         .Include(e => e.RawFishGRNAllocationSub)
                         //.ThenInclude(s => s.CostCenter)
                         .AsQueryable();

            string? status = null;
            // Apply Dynamic Filters
            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = PurchaseGRNFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.RawFishGRNCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Use AutoMapper
            var vmList = _mapper.Map<List<RawFishGRNAllocationVM>>(list);

            return (vmList, total);
        }





        public static class PurchaseGRNFilterBuilder
        {
            public static IQueryable<RawFishGRNAllocation> ApplyFilter(
                IQueryable<RawFishGRNAllocation> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "GRNNo":
                        {
                            var input = val.ToString()?.Trim();
                            if (string.IsNullOrEmpty(input))
                                return query;

                            string part1 = input;
                            //string part2 = "";

                            int slashIndex = input.IndexOf('/');

                            if (slashIndex > -1)
                            {
                                part1 = input.Substring(0, slashIndex).Trim();
                                //part2 = input.Substring(slashIndex).Trim();
                            }

                            return query.Where(x =>
                                (string.IsNullOrEmpty(part1) || x.GRNNo.StartsWith(part1))
                            //(string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }

                    case "Vendor":
                        return query.Where(x => x.Vendor.VendorName.Contains(val));

                    case "ItemName":
                        return query.Where(x => x.RawFishGRNAllocationSub
                            .Any(s => s.Item.ItemName.Contains(val)));

                    case "ItemCode":
                        return query.Where(x => x.RawFishGRNAllocationSub
                            .Any(s => s.Item.ItemCode.Contains(val)));

                    case "LotNo":
                        {
                            return query.Where(x => x.LotNo.Contains(val));
                        }

                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(val));

                    case "ModifiedBy":
                        return query.Where(x => x.ModifiedBy.Contains(val));



                    case "GRNDate":
                        return query.Where(x => x.GRNDate <= DateTime.Parse(value.ToString()));

                    //case "Status":
                    //    return ApplyStatusFilter(query, val);

                }

                return query;
            }



        }

        //private static IQueryable<RawFishGRNAllocation> ApplyStatusFilter(
        //      IQueryable<RawFishGRNAllocation> query, string status)
        //{
        //    return status switch
        //    {
        //        "Completed" => query.Where(x => x.GRNTally == true),
        //        "Short Closed" => query.Where(x => x.ShortClose == true),
        //        "Cancelled" => query.Where(x => x.GRNCancel == true),
        //        "Pending" => query.Where(x => x.GRNTally == false && x.GRNCancel == false && x.ShortClose == false),
        //        _ => query
        //    };
        //}

        public async Task<List<RawFishGRNVM>> GetPendingGRNsAsync()
        {
            return await _unitOfWork.RawFishGRNRepositorys
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.GRNTally == false)
                .Select(x => new RawFishGRNVM
                {
                    RawFishGRNCode = x.RawFishGRNCode,
                    GRNNo = x.GRNNo,
                    VehicleNo = x.VehicleNo,
                    VendorCategoryCode= x.VendorCategoryCode,
                    SupplierId = x.SupplierId.Value,
                    Plant = x.Plant,
                    Address = x.Address,
                })
                .ToListAsync();
        }

       
    }
}
