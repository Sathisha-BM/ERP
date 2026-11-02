using AutoMapper;
using DocumentFormat.OpenXml.InkML;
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
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class RawFishGRNService : IRawFishGRNService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public RawFishGRNService(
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

        // =====================================================
        // GET BY CODE
        // =====================================================

        public async Task<RawFishGRNVM?> GetRawFishGRNAsync(
            int code)
        {
            try
            {
                var entity = await _unitOfWork
                    .RawFishGRNRepositorys
                    .GetQueryable()
                    .FirstOrDefaultAsync(x =>
                        x.RawFishGRNCode == code);

                if (entity == null)
                {
                    return null;
                }

                return _mapper.Map<RawFishGRNVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to get Raw Fish GRN. Code={code}");

                throw;
            }
        }


        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<List<RawFishGRNVM>>
            GetAllRawFishGRNAsync()
        {
            try
            {
                var entities = await _unitOfWork
                    .RawFishGRNRepositorys
                    .GetQueryable()
                    .OrderByDescending(x =>
                        x.RawFishGRNCode)
                    .ToListAsync();

                return _mapper.Map<List<RawFishGRNVM>>(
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
        // CREATE
        // =====================================================

        //public async Task<RawFishGRNVM>CreateRawFishGRNAsync(RawFishGRNVM model)
        //{
        //    try
        //    {
        //        // ------------------------------------------------
        //        // Validate duplicate bill
        //        // ------------------------------------------------

        //        if (!string.IsNullOrWhiteSpace(model.BillNo))
        //        {
        //            var duplicate =await IsDuplicateBillNoAsync(model.BillNo);

        //            if (duplicate)
        //            {
        //                throw new Exception("Bill No already exists.");
        //            }
        //        }


        //        // ------------------------------------------------
        //        // Generate GRN number
        //        // ------------------------------------------------

        //        model.GRNNo =await GenerateGRNNoAsync();


        //        // ------------------------------------------------
        //        // GRN Date
        //        // ------------------------------------------------

        //        if (model.GRNDate == default)
        //        {
        //            model.GRNDate =DateTime.Today;
        //        }


        //        // ------------------------------------------------
        //        // Map
        //        // ------------------------------------------------

        //        var entity =_mapper.Map<RawFishGRN>(model);


        //        // ------------------------------------------------
        //        // Audit
        //        // ------------------------------------------------

        //        entity.CreatedDate= DateTime.Now;


        //        // If you have current logged-in username,
        //        // assign it here.
        //        //
        //        // entity.CreatedBy = currentUser;


        //        // ------------------------------------------------
        //        // Save
        //        // ------------------------------------------------



        //        await _unitOfWork.SaveAsync();


        //        // ------------------------------------------------
        //        // Return created object
        //        // ------------------------------------------------

        //        return _mapper.Map<RawFishGRNVM>(
        //            entity);
        //    }
        //    catch (Exception ex)
        //    {
        //        await _loggingService.LogDeveloperError(
        //            ex,
        //            "Failed to create Raw Fish GRN.");

        //        throw;
        //    }
        //}


        public async Task<RawFishGRNVM> CreateRawFishGRNAsync(RawFishGRNVM model)
        {
            try
            {


                // ------------------------------------------------
                // Validate duplicate Bill No
                // ------------------------------------------------
                if (!string.IsNullOrWhiteSpace(model.BillNo))
                {
                    var duplicate = await IsDuplicateBillNoAsync(model.BillNo);

                    if (duplicate)
                    {
                        throw new Exception("Bill No already exists.");
                    }
                }

                // ------------------------------------------------
                // Generate GRN Number
                // ------------------------------------------------
              //  model.GRNNo = await GenerateGRNNoAsync();


                // ------------------------------------------------
                // GRN Date
                // ------------------------------------------------
                if (model.GRNDate == default)
                {
                    model.GRNDate = DateTime.Today;
                }

                // ------------------------------------------------
                // Map VM -> Entity
                // ------------------------------------------------
                var entity = _mapper.Map<RawFishGRN>(model);

                // ------------------------------------------------
                // Audit
                // ------------------------------------------------
                var currentUser = await _currentUserService.GetUsernameAsync();
                entity.CreatedDate = DateTime.Now;
                entity.CreatedBy = currentUser;
                

                // If required:
                // entity.CreatedBy = currentUser;

                // ------------------------------------------------
                // ADD ENTITY
                // ------------------------------------------------
                await _unitOfWork.RawFishGRNRepositorys.CreateAsync(entity);

                // ------------------------------------------------
                // SAVE
                // ------------------------------------------------
                await _unitOfWork.SaveAsync();

                // ------------------------------------------------
                // Return created VM
                // ------------------------------------------------
                return _mapper.Map<RawFishGRNVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Failed to create Raw Fish GRN.");

                throw;
            }
        }



        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<RawFishGRNVM>
            UpdateRawFishGRNAsync(
                RawFishGRNVM model)
        {
            try
            {
                if (model.RawFishGRNCode <= 0)
                {
                    throw new Exception(
                        "Invalid Raw Fish GRN code.");
                }


                // ------------------------------------------------
                // Duplicate Bill Check
                // ------------------------------------------------

                if (!string.IsNullOrWhiteSpace(model.BillNo))
                {
                    var duplicate =
                        await IsDuplicateBillNoAsync(
                            model.BillNo,
                            model.RawFishGRNCode);

                    if (duplicate)
                    {
                        throw new Exception(
                            "Bill No already exists.");
                    }
                }


                // ------------------------------------------------
                // Find Existing
                // ------------------------------------------------

                var entity =
                    await _unitOfWork
                        .RawFishGRNRepositorys
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.RawFishGRNCode ==
                            model.RawFishGRNCode);


                if (entity == null)
                {
                    throw new Exception(
                        "Raw Fish GRN not found.");
                }


                // ------------------------------------------------
                // Preserve GRN No
                // ------------------------------------------------

                var existingGRNNo =
                    entity.GRNNo;


                // ------------------------------------------------
                // Map
                // ------------------------------------------------

                _mapper.Map(
                    model,
                    entity);


                // Never change GRN number during update
                entity.GRNNo =
                    existingGRNNo;


                // ------------------------------------------------
                // Audit
                // ------------------------------------------------

               

                var currentUser = await _currentUserService.GetUsernameAsync();
                entity.ModifiedDate =DateTime.Now;
                entity.ModifiedBy = currentUser;


                // entity.ModifiedBy = currentUser;


                // ------------------------------------------------
                // Save
                // ------------------------------------------------

                _unitOfWork.RawFishGRNRepositorys.UpdateAsync(entity);

                await _unitOfWork.SaveAsync();


                return _mapper.Map<RawFishGRNVM>(
                    entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to update Raw Fish GRN. " +
                    $"Code={model.RawFishGRNCode}");

                throw;
            }
        }


        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteRawFishGRNAsync(
            int code)
        {
            try
            {
                var entity =
                    await _unitOfWork
                        .RawFishGRNRepositorys
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.RawFishGRNCode == code);

                if (entity == null)
                {
                    return false;
                }

                var isAllocated = await _unitOfWork
                  .RawFishGRNAllocationRepositorys
                  .GetQueryable()
                  .AnyAsync(x => x.RefFishGRNCode == code);

                if (isAllocated)
                {
                    // Do not delete a GRN that is already allocated
                    return false;
                }



                _unitOfWork.RawFishGRNRepositorys.DeleteAsync(entity);


                await _unitOfWork.SaveAsync();

                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to delete Raw Fish GRN. Code={code}");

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
                        .RawFishGRNRepositorys
                        .GetQueryable()
                        .Where(x =>
                            x.BillNo != null &&
                            x.BillNo.Trim() == billNo);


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


        // =====================================================
        // GENERATE GRN NUMBER
        // =====================================================

        //public async Task<string>
        //    GenerateGRNNoAsync()
        //{
        //    try
        //    {
        //        var lastGRN =
        //            await _unitOfWork .RawFishGRNRepositorys.GetQueryable().OrderByDescending(x =>x.RawFishGRNCode) .Select(x => x.GRNNo).FirstOrDefaultAsync();


        //        int nextNumber = 1;


        //        if (!string.IsNullOrWhiteSpace(
        //            lastGRN))
        //        {
        //            // Expected format:
        //            //
        //            // GRN000001
        //            //
        //            // Extract numeric part

        //            var numericPart =
        //                new string(
        //                    lastGRN
        //                        .Where(char.IsDigit)
        //                        .ToArray());


        //            if (int.TryParse(
        //                numericPart,
        //                out int lastNumber))
        //            {
        //                nextNumber =
        //                    lastNumber + 1;
        //            }
        //        }


        //        return $"GRN{nextNumber:D6}";
        //    }
        //    catch (Exception ex)
        //    {
        //        await _loggingService.LogDeveloperError(
        //            ex,
        //            "Failed to generate GRN number.");

        //        throw;
        //    }
        //}


        public async Task<List<VendorVM>> GetVendorsBySupplierCategoryAsync(
        int vendorCategoryCode)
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



        public async Task<string> GenerateRawFishGRNNoAsync()
        {
            var lastGRN = await _unitOfWork.RawFishGRNRepositorys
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

        public async Task<List<RawFishGRN>> GetCheckUsersAsync()
        {
            var data = await _unitOfWork.RawFishGRNRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.CheckedBy))
                .GroupBy(x => x.CheckedBy)
                .Select(x => x.First())
                .OrderBy(x => x.CheckedBy)
                .ToList();
        }

        public async Task<List<RawFishGRN>> GetVerifyUsersAsync()
        {
            var data = await _unitOfWork.RawFishGRNRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.VerifiedBy))
                .GroupBy(x => x.VerifiedBy)
                .Select(x => x.First())
                .OrderBy(x => x.VerifiedBy)
                .ToList();
        }
        public async Task<List<RawFishGRN>> GetVechicleAsync()
        {
            var data = await _unitOfWork.RawFishGRNRepositorys.GetAllAsync();

            return data
                .Where(x => !string.IsNullOrWhiteSpace(x.VehicleNo))
                .GroupBy(x => x.VehicleNo)
                .Select(x => x.First())
                .OrderBy(x => x.VehicleNo)
                .ToList();
        }
        


        public async Task<List<RawFishGRNVM>> GetAllAsync()
        {
            var data = await _unitOfWork.RawFishGRNRepositorys.GetAllAsync();

            return _mapper.Map<List<RawFishGRNVM>>(data);
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode)
        {
            try
            {
                var grn = await _unitOfWork.RawFishGRNRepositorys
                                .GetQueryable()
                                .Include(e => e.RawFishGRNAllocations)
                                .Where(e => e.RawFishGRNCode == grnId).FirstOrDefaultAsync();

                if (grn == null)
                    return (true, "Purchase GRN can be safely deleted.");


                bool hasSCN = await _unitOfWork.RawFishGRNAllocationRepositorys.GetQueryable()
                    .AnyAsync(qs => qs.RefFishGRNCode == grnId);

                if (hasSCN)
                    return (false, "Cannot delete this Purchase GRN as a SCN transaction exists.");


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
                var allocation = await _unitOfWork.RawFishGRNRepositorys.GetQueryable()
                    .FirstOrDefaultAsync(x => x.RawFishGRNCode == GRNId);

                if (allocation == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

               

                // Delete allocation record
                await _unitOfWork.RawFishGRNRepositorys.DeleteAsync(allocation);

              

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


        public async Task<(List<RawFishGRNVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.RawFishGRNRepositorys
                         .GetQueryable()
                         .AsSplitQuery()
                         .Include(e => e.Vendor)
                        //.Include(e => e.RawFishGRNAllocationSub)
                        //     .ThenInclude(s => s.Item)
                        // .Include(e => e.RawFishGRNAllocationSub)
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
            var vmList = _mapper.Map<List<RawFishGRNVM>>(list);

            return (vmList, total);
        }





        public static class PurchaseGRNFilterBuilder
        {
            public static IQueryable<RawFishGRN> ApplyFilter(
                IQueryable<RawFishGRN> query, string field, object value)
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

                   

                    case "BillNo":
                        {
                            return query.Where(x => x.BillNo.Contains(val));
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



    }
}

