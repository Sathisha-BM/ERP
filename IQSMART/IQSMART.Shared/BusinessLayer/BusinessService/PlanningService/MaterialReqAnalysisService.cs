using DocumentFormat.OpenXml.Spreadsheet;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.MaterialReqAnalysisVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.PlanningService
{
    public class MaterialReqAnalysisService: IMaterialReqAnalysisService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly IStockManagerService _stockManagerService;
        private readonly ILoggingService _loggingService;

        public MaterialReqAnalysisService(IUnitOfWork unitOfWork, ILoggingService loggingService, ICommonService commonService, IStockManagerService stockManagerService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _commonService = commonService;
            _stockManagerService = stockManagerService;
        }

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            try
            {
                return await _commonService.SearchCustomersAsync(searchText);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in SearchCustomersAsync");
                return Enumerable.Empty<CustomerVM>();
            }
        }

        // Get stock balances with logging
        public async Task<Dictionary<int, decimal>> GetStockForItemsAsync(IEnumerable<int> itemIds, int? storeId)
        {
            try
            {
                return await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetStockForItemsAsync");
                return new Dictionary<int, decimal>();
            }
        }

        // Get pending POs with proper safety
        public async Task<List<MfgPo>> GetPendingPOsAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgPos.GetQueryable()
                    .Where(p => p.CustId == custId && p.PoTally == false)
                    .Select(p => new MfgPo
                    {
                        PoId = p.PoId,
                        PONo = p.PONo
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetPendingPOsAsync");
                return new List<MfgPo>();
            }
        }

        // Get PO Items with stock data safely
        public async Task<List<MRAPoItems>> GetPOItemsAsync(List<int> poIds, int? storeId = null)
        {
            try
            {
                // Step 1: Get PO items
                var poItems = await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(p => poIds.Contains(p.PoId))
                    .Select(p => new MRAPoItems
                    {
                        IsSelected = false,
                        CategoryName = p.Item.Category.CategoryName,
                        ItemCode = p.Item.ItemCode,
                        ItemName = p.Item.ItemName,
                        POQty = p.Qty,
                        IndentBalQty = p.IndentBalQty,
                        RequiredQty = p.IndentBalQty,
                        Type = "",
                        ItemId = p.ItemId,
                        RefPoSubId = p.PoSubId
                    })
                    .ToListAsync();

                if (!poItems.Any())
                    return new List<MRAPoItems>();

                // Step 2: Load stock balances
                var itemIds = poItems.Select(x => x.ItemId).Distinct().ToList();
                var stockBalances = await _stockManagerService.GetStockForItemsAsync(itemIds, storeId);

                foreach (var item in poItems)
                {
                    stockBalances.TryGetValue(item.ItemId, out var stockQty);
                    item.StockQty = stockQty;
                    decimal indentBalQty = item.IndentBalQty ?? 0; // in case of null
                }

                return poItems;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetPOItemsAsync");
                return new List<MRAPoItems>();
            }
        }

        // Get full BOM hierarchy safely (recursive)
        public async Task<List<BOMItem>> GetBOMHierarchyAsync(int assyId)
        {
            var result = new List<BOMItem>();

            try
            {
                async Task AddChildrenAsync(int parentId)
                {
                    var children = await _unitOfWork.AssmblyDefs.GetQueryable()
                        .Include(a => a.PartItem)
                        .Where(a => a.AssmblyID == parentId && a.PartItem != null)
                        .Select(a => new BOMItem
                        {
                            Id = a.Id,
                            AssmblyID = a.AssmblyID,
                            ItemID = a.ItemId,
                            UtilQty = a.UtilQty,
                            ItemCode = a.PartItem!.ItemCode,
                            ItemName = a.PartItem.ItemName,
                            categoryCode = a.PartItem.CategoryCode
                        })
                        .ToListAsync();

                    foreach (var child in children)
                    {
                        result.Add(child);
                        await AddChildrenAsync(child.ItemID);
                    }
                }

                await AddChildrenAsync(assyId);

                var finalResult = result
                    .Where(r => r.categoryCode != 3 && r.categoryCode != 7)
                    .ToList();

                return finalResult;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetBOMHierarchyAsync");
                return new List<BOMItem>();
            }
        }

        public async Task<List<CompMasterVM>> GetRawMaterialsForComponentAsync(int componentItemId)
        {
            try
            {
                var result = await _unitOfWork.CompMasters.GetQueryable()
                    .Where(r => r.ItemId == componentItemId)
                    .Select(r => new CompMasterVM
                    {
                        RMId = r.RMId,
                        RMCode  = r.RawMaterial.ItemCode,
                        Weight = r.Weight
                    })
                    .ToListAsync();

                return result ?? new List<CompMasterVM>();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetRawMaterialsForComponentAsync");
                return new List<CompMasterVM>();
            }
        }


    }
}
