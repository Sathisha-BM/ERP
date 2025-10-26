using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IMaterialRequisitionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.OutSourcing;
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
        private readonly IMaterialReqService _materialReqService;
        private readonly ILoggingService _loggingService;

        public MaterialReqAnalysisService(IUnitOfWork unitOfWork, ILoggingService loggingService, ICommonService commonService, 
            IStockManagerService stockManagerService, IMaterialReqService materialReqService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _commonService = commonService;
            _stockManagerService = stockManagerService;
            _materialReqService = materialReqService;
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
                    .Include(p => p.MfgPoSubs)
                    .Where(p =>
                        p.CustId == custId &&
                        p.PoTally == false &&
                        p.MfgPoSubs.Any(ps => ps.IndentBalQty > 0))
                    .Select(p => new MfgPo
                    {
                        PoId = p.PoId,
                        PONo = p.PONo +""+ p.Suffix,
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
                                .Where(sub => poIds.Contains(sub.PoId)  && sub.IndentBalQty > 0)
                                .Select(sub => new MRAPoItems
                                {
                                    IsSelected = false,
                                    CategoryName = sub.Item.Category.CategoryName,
                                    ItemCode = sub.Item.ItemCode,
                                    ItemName = sub.Item.ItemName,
                                    POQty = sub.Qty,
                                    IndentBalQty = sub.IndentBalQty,
                                    RequiredQty = sub.IndentBalQty,
                                    Type = "",
                                    ItemId = sub.ItemId,
                                    RefPoSubId = sub.PoSubId,
                                    // Fields from parent MfgPo
                                    RefPoId = sub.PoId,
                                    RefPoNo = sub.MfgPo.PONo + "" + sub.MfgPo.Suffix,
                                    RefPoDate = sub.MfgPo.PODate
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
                        RMCode = r.RawMaterial.ItemCode,
                        Weight = r.Weight,
                        IsDefaultRM = r.IsDefaultRM
                    })
                    .ToListAsync();

                if (result.Count > 0)
                {
                    var defaultRm = result.FirstOrDefault(r => r.IsDefaultRM);
                    if (defaultRm != null)
                        return new List<CompMasterVM> { defaultRm };

                    return new List<CompMasterVM> { result.First() };
                }

                return new List<CompMasterVM>();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetRawMaterialsForComponentAsync");
                return new List<CompMasterVM>();
            }
        }


        /// <summary>
        /// Auto-generate and save Material Requisition with transaction
        /// </summary>
        public async Task<MaterialReq> AutoGenerateMaterialReqAsync(
                     string selectedFilter,
                     CustomerVM selectedCustomer,
                     List<MRAPoItems> poItems,
                     List<MRAPoSubItemsVM> mraPOSubItems)
        {
            if (selectedCustomer == null)
                throw new ArgumentNullException(nameof(selectedCustomer));

            var suffix = FinancialYearHelper.GetFinancialYearSuffix(DateTime.Now);
            var mreqNo = await _unitOfWork.MaterialReqs.GetLastMReqNoAsync(suffix);

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Step 1: Create the main MaterialReq
                var materialReq = new MaterialReq
                {
                    MReqNo = mreqNo,
                    Suffix = suffix,
                    MreqDate = DateTime.Now,
                    MreqDateNow = DateTime.Now,
                    IsManual = false,
                    IsPurchOrSubCon = true,
                    NoOfItems = 0,
                    StoreId = 1,
                    CustId = selectedCustomer.CustId,
                    Department = "",
                    MaterialReqSubs = new List<MaterialReqSub>()
                };

                // Step 2: Collect all valid item IDs for price lookup
                var itemIds = mraPOSubItems
                    .Select(i => i.RMItemId ?? i.AssyCompItemId)
                    .Distinct()
                    .ToList();

                var unitPrices = await _materialReqService.GetBulkLastUnitPricesAsync(itemIds, selectedCustomer.CustId);

                // Step 3: Build subitems for MaterialReq
                foreach (var subItem in mraPOSubItems)
                {
                    int itemId;
                    decimal qtyReq;
                    decimal purchQty;

                    if (subItem.RMItemId.HasValue && subItem.RMItemId.Value > 0)
                    {
                        itemId = subItem.RMItemId.Value;
                        qtyReq = subItem.RMReqQty.GetValueOrDefault();
                        purchQty = selectedFilter == "PendingPO"
                            ? subItem.RMReqQty.GetValueOrDefault()
                            : subItem.RMDiffQty.GetValueOrDefault();
                    }
                    else
                    {
                        itemId = subItem.AssyCompItemId;
                        qtyReq = subItem.AssyCompReqQty.GetValueOrDefault();
                        purchQty = selectedFilter == "PendingPO"
                            ? subItem.AssyCompReqQty.GetValueOrDefault()
                            : subItem.AssyCompDiffQty.GetValueOrDefault();
                    }

                    // Step 3a: Get Unit Price
                    var unitPrice = unitPrices.TryGetValue(itemId, out var price) ? price : 0;

                    // Step 3b: Map to its parent PO line (for IndentQty tracking)
                    var parentPo = poItems.FirstOrDefault(p => p.RefPoSubId == subItem.RefPoSubId);

                    materialReq.MaterialReqSubs.Add(new MaterialReqSub
                    {
                        ItemId = itemId,
                        SlNo = materialReq.MaterialReqSubs.Count + 1,
                        QtyReq = qtyReq,
                        PurchQty = purchQty,
                        BalQty = purchQty,
                        UnitPrice = unitPrice,
                        TotalGross = purchQty * unitPrice,
                        DueDate = DateTime.Now.AddDays(5),
                        RefPoSubId = subItem.RefPoSubId,
                        RefPoId = subItem.RefPoId,
                        MainAssyId = parentPo.ItemId, // Safe navigation
                        MfgPoIndentQty = parentPo?.RequiredQty ?? 0
                    });
                }

                // Step 4: Update total item count
                materialReq.NoOfItems = materialReq.MaterialReqSubs.Count;

                // Step 5: Save MaterialReq
                await _unitOfWork.MaterialReqs.CreateAsync(materialReq);
                await _unitOfWork.SaveAsync();

                // Step 6: Update Indent Balance Qty for PO
                await UpdatePoIndentBalanceQtyAsync(poItems);

                await transaction.CommitAsync();
                return materialReq;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("Failed to auto-generate Material Requisition", ex);
            }
        }


        private async Task UpdatePoIndentBalanceQtyAsync(List<MRAPoItems> poItems)
        {
            foreach (var item in poItems.Where(x => x.IsSelected))
            {
                var poSub = await _unitOfWork.MfgPoSubs
                    .FirstOrDefaultAsync(p => p.PoSubId == item.RefPoSubId);

                if (poSub != null)
                {
                    poSub.IndentBalQty -= item.RequiredQty.GetValueOrDefault();

                    if (poSub.IndentBalQty < 0)
                        poSub.IndentBalQty = 0;

                    await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                }
            }
            await _unitOfWork.SaveAsync();
        }


    }
}
