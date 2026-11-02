using AutoMapper;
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

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class UnitAndTankLinkService :IUnitAndTankLinkService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public UnitAndTankLinkService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
             ICommonService commonService,
            CurrentUserService currentUserService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _commonService = commonService;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<UnitAndTankLinkVM?> GetUnitAndTankLinkAsync(int code)
        {
            var tank = await _unitOfWork
                .UnitAndTankLinkRepository
                .GetQueryable()
                .FirstOrDefaultAsync(i =>
                    i.UnitAndTankLinkCode == code);

            if (tank == null)
            {
                return null;
            }

            return _mapper.Map<UnitAndTankLinkVM>(tank);
        }



        public async Task<UnitAndTankLinkVM> CreateUnitAndTankLinkAsync(UnitAndTankLinkVM model)
        {
            try
            {
                var entity = _mapper.Map<UnitAndTankLink>(model);

                entity.CreatedBy =await _currentUserService.GetUsernameAsync();

                entity.CreatedDate = DateTime.Now;

                await _unitOfWork.UnitAndTankLinkRepository.CreateAsync(entity);

                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    entity.CreatedBy,
                    Environment.MachineName,
                    _currentUserService.IpAddress,
                    "UnitAndTankLink",
                    $"Created Unit and Tank Link: " +
                    $"UnitCode={entity.UnitCode}, " +
                    $"TankCode={entity.TankCode}",
                    "");

                return _mapper.Map<UnitAndTankLinkVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to create Unit and Tank Link: " +
                    $"UnitCode={model.UnitCode}, " +
                    $"TankCode={model.TankCode}");

                throw;
            }
        }



        public async Task<UnitAndTankLinkVM> UpdateUnitAndTankLinkAsync(UnitAndTankLinkVM model)
        {
            try
            {
                var entity = await _unitOfWork.UnitAndTankLinkRepository.GetAsync(model.UnitAndTankLinkCode);

                if (entity == null)
                    throw new Exception("Unit and Tank Link not found");

                if (entity.IsSystemDefined)
                    throw new InvalidOperationException(
                        "Cannot modify a system-defined Unit and Tank Link.");

                if (await IsDuplicateUnitAndTankLinkAsync(
                        model.UnitCode,
                        model.TankCode,
                        model.UnitAndTankLinkCode))
                {
                    throw new InvalidOperationException(
                        "This Unit and Tank Link already exists.");
                }

                // Trim values if required
                model.UnitCode = model.UnitCode?.Trim();
                model.TankCode = model.TankCode?.Trim();

                // Map VM values onto existing entity
                _mapper.Map(model, entity);

                entity.ModifiedBy =
                    await _currentUserService.GetUsernameAsync();

                entity.ModifiedDate = DateTime.Now;

                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    entity.ModifiedBy,
                    Environment.MachineName,
                    _currentUserService.IpAddress,
                    "UnitAndTankLink",
                    $"Updated Unit and Tank Link: " +
                    $"UnitCode={entity.UnitCode}, TankCode={entity.TankCode}",
                    "");

                return _mapper.Map<UnitAndTankLinkVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to update Unit and Tank Link: " +
                    $"UnitCode={model.UnitCode}, TankCode={model.TankCode}");

                throw;
            }
        }
        public async Task<bool> IsDuplicateUnitAndTankLinkAsync(
        string unitCode,
        string tankCode,
        int? excludeCode = null)
        {
            try
            {
                unitCode = unitCode?.Trim() ?? string.Empty;
                tankCode = tankCode?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(unitCode) ||
                    string.IsNullOrWhiteSpace(tankCode))
                {
                    return false;
                }

                var query = _unitOfWork
                    .UnitAndTankLinkRepository
                    .GetQueryable()
                    .Where(x =>
                        x.UnitCode != null &&
                        x.TankCode != null &&
                        x.TankCode == tankCode);

                if (excludeCode.HasValue)
                {
                    query = query.Where(x =>
                        x.UnitAndTankLinkCode != excludeCode.Value);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to check duplicate Unit and Tank Link: " +$"UnitCode={unitCode}, TankCode={tankCode}");

                throw;
            }
        }


        public async Task DeleteUnitAndTankLinkAsync(int unitAndTankLinkCode)
        {
            try
            {
                var entity = await _unitOfWork.UnitAndTankLinkRepository
                    .GetAsync(unitAndTankLinkCode);

                if (entity == null)
                {
                    throw new InvalidOperationException(
                        "Unit and Tank Link not found.");
                }

                if (entity.IsSystemDefined)
                {
                    throw new InvalidOperationException(
                        "System-defined Unit and Tank Link cannot be deleted.");
                }

                await _unitOfWork.UnitAndTankLinkRepository
                    .DeleteAsync(entity);

                await _unitOfWork.SaveAsync();

                var username =
                    await _currentUserService.GetUsernameAsync();

                await _loggingService.LogUserAction(
                    username,
                    Environment.MachineName,
                    _currentUserService.IpAddress,
                    "UnitAndTankLink",
                    $"Deleted Unit and Tank Link: " +
                    $"UnitCode={entity.UnitCode}, " +
                    $"TankCode={entity.TankCode}",
                    "");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Failed to delete Unit and Tank Link: " +
                    $"Code={unitAndTankLinkCode}");

                throw;
            }
        }

        public async Task<List<UnitAndTankLinkVM>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.UnitAndTankLinkRepository
                    .GetAllAsync();

                return _mapper.Map<List<UnitAndTankLinkVM>>(entities);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Failed to load Unit and Tank Links.");

                throw;
            }
        }



        public async Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode)
        {
            try
            {
                var grn = await _unitOfWork.UnitAndTankLinkRepository
                                .GetQueryable()
                                .Where(e => e.UnitAndTankLinkCode == grnId).FirstOrDefaultAsync();

                               
                if (grn == null)
                    return (true, "Purchase GRN can be safely deleted.");


                bool hasSCN = await _unitOfWork.RawFishGRNRepositorys.GetQueryable().AnyAsync(qs => qs.Plant == grn.UnitCode);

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
                var allocation = await _unitOfWork.UnitAndTankLinkRepository.GetQueryable()
                    .FirstOrDefaultAsync(x => x.UnitAndTankLinkCode == GRNId);

                if (allocation == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }



                // Delete allocation record
                await _unitOfWork.UnitAndTankLinkRepository.DeleteAsync(allocation);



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


        public async Task<(List<UnitAndTankLinkVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.UnitAndTankLinkRepository
                         .GetQueryable()
                         .AsSplitQuery()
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
                .OrderByDescending(x => x.UnitAndTankLinkCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Use AutoMapper
            var vmList = _mapper.Map<List<UnitAndTankLinkVM>>(list);

            return (vmList, total);
        }





        public static class PurchaseGRNFilterBuilder
        {
            public static IQueryable<UnitAndTankLink> ApplyFilter(
                IQueryable<UnitAndTankLink> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "UnitCode":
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
                                (string.IsNullOrEmpty(part1) || x.UnitCode.StartsWith(part1))
                            //(string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }

                    case "TankCode":
                        return query.Where(x => x.TankCode.Contains(val));


                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(val));

                    case "ModifiedBy":
                        return query.Where(x => x.ModifiedBy.Contains(val));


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
