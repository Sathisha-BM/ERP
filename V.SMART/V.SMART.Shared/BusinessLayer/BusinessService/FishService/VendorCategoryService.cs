using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.FishService
{
    public class VendorCategoryService : IVendorCategorySerivce
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public VendorCategoryService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService currentUserService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }
        public async Task<VendorCategoryVM?> GetCategoryAsync(int categoryCode)
        {
            try
            {
                var entity = await _unitOfWork.VendorCategories.GetAsync(categoryCode);

                if (entity == null)
                    return null;

                return _mapper.Map<VendorCategoryVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get category with code {categoryCode}");
                throw;
            }
        }


        public async Task<bool> IsDuplicateCategoryNameAsync(
        string categoryName,
        int? categoryCode = null)
        {
            try
            {
                return await _unitOfWork.VendorCategories.ExistsByNameAsync(
                        "VendorCategoryName",
                        categoryName?.Trim(),
                        "VendorCategoryCode",
                        categoryCode);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Error checking duplicate category name");

                throw;
            }
        }

        public async Task<VendorCategoryVM> CreateCategoryAsync(VendorCategoryVM vm)
        {
            try
            {
                if (await IsDuplicateCategoryNameAsync(vm.VendorCategoryName))
                {
                    await _loggingService.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Category",
                        $"Failed to create duplicate category: {vm.VendorCategoryName}", "");

                    throw new InvalidOperationException("Category name already exists.");
                }

                vm.VendorCategoryName = vm.VendorCategoryName?.Trim();
                vm.CategoryDesc = vm.CategoryDesc?.Trim();

                var entity = _mapper.Map<VendorCategory>(vm);

                entity.CreatedBy = await _currentUserService.GetUsernameAsync();
                entity.CreatedDate = DateTime.Now;

                await _unitOfWork.VendorCategories.CreateAsync(entity);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    entity.CreatedBy,
                    Environment.MachineName,
                    _currentUserService.IpAddress,
                    "Category",
                    $"Created category: {entity.VendorCategoryName}", "");

                return _mapper.Map<VendorCategoryVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to create category: {vm.VendorCategoryName}");
                throw;
            }
        }

        public async Task<VendorCategoryVM> UpdateCategoryAsync(VendorCategoryVM vm)
        {
            try
            {
                var entity = await _unitOfWork.VendorCategories.GetAsync(vm.VendorCategoryCode);

                if (entity == null)
                    throw new Exception("Category not found");

                if (entity.IsSystemDefined)
                    throw new InvalidOperationException("Cannot modify a system-defined category.");

                if (await IsDuplicateCategoryNameAsync(vm.VendorCategoryName, vm.VendorCategoryCode))
                    throw new InvalidOperationException("Category name already exists.");

                vm.VendorCategoryName = vm.VendorCategoryName?.Trim();
                vm.CategoryDesc = vm.CategoryDesc?.Trim();

                // 🔥 THIS LINE FIXES EVERYTHING
                _mapper.Map(vm, entity);

                entity.ModifiedBy = await _currentUserService.GetUsernameAsync();
                entity.ModifiedDate = DateTime.Now;

                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    entity.ModifiedBy,
                    Environment.MachineName,
                    _currentUserService.IpAddress,
                    "Category",
                    $"Updated category: {entity.VendorCategoryName}", "");

                return _mapper.Map<VendorCategoryVM>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to update category: {vm.VendorCategoryName}");
                throw;
            }
        }


        public async Task<(List<VendorCategoryVM> vendorCategories, int TotalCount)>
            SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
            Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.VendorCategories.GetQueryable();

            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = DynamicWhereBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            var total = await query.CountAsync();

            var entities = await query
                .OrderByDescending(x => x.VendorCategoryCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 🔥 Map Entity List -> VM List
            var list = _mapper.Map<List<VendorCategoryVM>>(entities);

            return (list, total);
        }


        public static class DynamicWhereBuilder
        {
            public static IQueryable<VendorCategory> ApplyFilter(
                IQueryable<VendorCategory> query, string field, object value)
            {
                if (value == null) return query;

                switch (field)
                {
                    case "CategoryName":
                        return query.Where(x => x.VendorCategoryName.Contains(value.ToString()));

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


        public async Task<(bool CanDelete, string Message)> CanDeleteCategoryAsync(int categoryId)
        {
            try
            {
                var category = await _unitOfWork.VendorCategories
                    .GetQueryable()
                    .FirstOrDefaultAsync(c => c.VendorCategoryCode == categoryId);

                if (category == null)
                    return (false, "Category not found or already deleted.");

                bool hasItem = await _unitOfWork.Vendors
                    .GetQueryable()
                    .AnyAsync(i => i.VendorCategoryCode == categoryId);

                if (hasItem)
                    return (false, "Cannot delete this category because it is already assigned to an item.");

                if (category.IsSystemDefined)
                    return (false, "System-defined categories cannot be deleted.");

                return (true, "Category can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error while validating delete eligibility for CategoryId: {categoryId}");
                return (false, "An error occurred while validating the category.");
            }
        }


        public async Task<bool> DeleteCategoryAsync(int categoryCode)
        {
            try
            {
                var category = await _unitOfWork.VendorCategories.GetAsync(categoryCode);

                if (category == null || category.IsSystemDefined)
                    return false;

                await _unitOfWork.VendorCategories.DeleteAsync(category);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "CategoryList",
                    action: $"Deleted category: {category.VendorCategoryName}",
                    additionalInfo: $"CategoryCode: {category.VendorCategoryCode}"
                );
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error deleting category with code {categoryCode}");
                return false;
            }
        }
    }
}
