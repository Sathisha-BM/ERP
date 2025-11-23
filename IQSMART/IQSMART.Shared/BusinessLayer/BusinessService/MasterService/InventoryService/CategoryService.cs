using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CategoryService(IUnitOfWork unitOfWork, ILoggingService loggingService, CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<Category?> GetCategoryAsync(int categoryCode)
        {
            try
            {
                return await _unitOfWork.Categories.GetAsync(categoryCode);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get category with code {categoryCode}");
                throw;
            }
        }

        public async Task<bool> IsDuplicateCategoryNameAsync(string categoryName, int? categoryCode = null)
        {
            try
            {
                return await _unitOfWork.Categories.ExistsByNameAsync(
                  "CategoryName",
                  categoryName?.Trim(),
                  "CategoryCode",
                  categoryCode);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error checking duplicate category name");
                throw;
            }
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            try
            {
                // Move duplicate check to the service for full encapsulation
                if (await IsDuplicateCategoryNameAsync(category.CategoryName))
                {
                    await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), _currentUserService.MachineName, _currentUserService.IpAddress, "Category", $"Failed to create duplicate category: {category.CategoryName}", "");
                    throw new InvalidOperationException("Category name already exists.");
                }

                category.CategoryName = category.CategoryName?.Trim();
                category.CategoryDesc = category.CategoryDesc?.Trim();
                category.CreatedBy = await _currentUserService.GetUsernameAsync();
                category.CreatedDate = DateTime.Now;

                await _unitOfWork.Categories.CreateAsync(category);
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), Environment.MachineName, _currentUserService.IpAddress, "Category", $"Created category: {category.CategoryName}", "");
                return category;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to create category: {category.CategoryName}");
                throw;
            }
        }

        public async Task<Category> UpdateCategoryAsync(Category category)
        {
            try
            {
                if (category.IsSystemDefined)
                    throw new InvalidOperationException("Cannot modify a system-defined category.");

                category.CategoryName = category.CategoryName?.Trim();
                category.CategoryDesc = category.CategoryDesc?.Trim();
                category.ModifiedBy = await _currentUserService.GetUsernameAsync();
                category.ModifiedDate = DateTime.Now;

                await _unitOfWork.Categories.UpdateAsync(category); // Corrected: Added await
                await _unitOfWork.SaveAsync();

                await _loggingService.LogUserAction(await _currentUserService.GetUsernameAsync(), Environment.MachineName, _currentUserService.IpAddress, "Category", $"Updated category: {category.CategoryName}", "");
                return category;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to update category: {category.CategoryName}");
                throw;
            }
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(string? keyword = null)
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetAllAsync();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim().ToLower();
                    categories = categories.Where(c =>
                      (!string.IsNullOrEmpty(c.CategoryName) && c.CategoryName.ToLower().Contains(keyword)) ||
                      (!string.IsNullOrEmpty(c.CategoryDesc) && c.CategoryDesc.ToLower().Contains(keyword))
                    );
                }

                return categories.OrderByDescending(c => c.CreatedDate).ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error fetching categories");
                return Enumerable.Empty<Category>();
            }
        }



        public async Task<(List<Category> Categories, int TotalCount)>
            SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
            Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.Categories.GetQueryable().AsQueryable();

            if (filters != null)
            {
                foreach (var f in filters)
                {
                    query = DynamicWhereBuilder.ApplyFilter(query, f.Key, f.Value);
                }
            }

            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.CategoryCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (list, total);
        }

        public static class DynamicWhereBuilder
        {
            public static IQueryable<Category> ApplyFilter(
                IQueryable<Category> query, string field, object value)
            {
                if (value == null) return query;

                switch (field)
                {
                    case "CategoryName":
                        return query.Where(x => x.CategoryName.Contains(value.ToString()));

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



        public async Task<bool> DeleteCategoryAsync(int categoryCode)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetAsync(categoryCode);
                if (category == null || category.IsSystemDefined)
                    return false;

                var deleted = await _unitOfWork.Categories.DeleteAsync(categoryCode);
                if (deleted)
                {
                    await _unitOfWork.SaveAsync();

                    await _loggingService.LogUserAction(
                      UserName: await _currentUserService.GetUsernameAsync(),
                      Machine: _currentUserService.MachineName,
                      IP_Address: _currentUserService.IpAddress,
                      screen: "CategoryList",
                      action: $"Deleted category: {category.CategoryName}",
                      additionalInfo: $"CategoryCode: {category.CategoryCode}"
                    );

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error deleting category with code {categoryCode}");
                return false;
            }
        }
    }
}
