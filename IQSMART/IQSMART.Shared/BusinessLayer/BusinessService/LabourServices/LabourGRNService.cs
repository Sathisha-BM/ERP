using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILabourServices;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchaseSCNService;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.Data.SalesAndLabour.Labour_SCN;
using IQSMART.Shared.Data.SalesAndLabour.LabourDC;
using IQSMART.Shared.Data.SalesAndLabour.LabourGRN;
using IQSMART.Shared.Repository;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using IQSMART.Shared.ViewModels.MasterViewModel.InventoryViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.LabourGRN_VM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseGRNVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.LabourServices
{
    public class LabourGRNService: ILabourGRNService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        private readonly IStockManagerService _stockManagerService;

        public LabourGRNService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            IStockManagerService stockManagerService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _stockManagerService = stockManagerService;
            _logs = logs;
            _mapper = mapper;
        }

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        // 🔹 Customer
        public async Task<CustomerVM?> GetCustomerByIdAsync(int CustId)
           => await _commonService.GetCustomerByIdAsync(CustId);

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }
        // 🔹 ContactPerson
        public async Task<List<ContactPerson>> GetContactPersonsCustomerAsync(int CustId)
            => await _commonService.GetContactPersonsAsync(CustId);

        //Mapped Store
        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);

        public async Task<IEnumerable<Store>> GetAllActiveStoresAsync()
            => await _commonService.GetAllActiveStoresAsync();

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
           => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText, int? custId = null)
            => await _commonService.SearchItemsAsync(searchText, custId);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
           => await _commonService.GetItemByItemIdAsync(itemId);

        //Companydetails
        public async Task<Companydetails> GetCompanyDetailsAsync()
           => await _commonService.GetCompanyDetailsAsync();

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        //--------------------------------GRN List operations--------------------------------
        public async Task<(List<LabourGRNVM> Grns, int TotalCount)>SearchWithDynamicFilterAsync(int pageNumber,int pageSize,Dictionary<string, object>? filters)
        {
            try
            {
                var baseQuery = _unitOfWork.LabourGRNs.GetQueryable().AsNoTracking().AsQueryable();

                if (filters != null)
                {
                    foreach (var f in filters)
                    {
                        baseQuery = DynamicWhereBuilder.ApplyFilter(
                            baseQuery, f.Key, f.Value);
                    }
                }

                var total = await baseQuery.CountAsync();

                if (total == 0)
                    return (new List<LabourGRNVM>(), 0);

                var grnIds = await baseQuery
                    .OrderByDescending(x => x.GRNId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => x.GRNId)
                    .ToListAsync();

                var grnList = await _unitOfWork.LabourGRNs.GetQueryable()
                    .AsNoTracking()
                    .Where(x => grnIds.Contains(x.GRNId))
                    .Include(j => j.LabourGRNSubs)
                        .ThenInclude(s => s.Item)
                    .Include(j => j.LabourGRNSubs)
                        .ThenInclude(s => s.MfgPoSub)
                            .ThenInclude(p => p.MfgPo)
                    .Include(j => j.Customer)
                    .Include(j => j.Store)
                    .OrderByDescending(x => x.GRNId)
                    .ToListAsync();

                
                var vmList = _mapper.Map<List<LabourGRNVM>>(grnList);

                return (vmList, total);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex, "Error in SearchWithDynamicFilterAsync");

                return (new List<LabourGRNVM>(), 0);
            }
        }


        public async Task<bool> HasAnyItemOrLabourGRNCancelAsync(int GRNId)
        {
            try
            {
                var isGRNCancelled = await _unitOfWork.LabourGRNs
                    .AnyAsync(q => q.GRNId == GRNId && q.DcCancel == true);

                var isItemCancelled = await _unitOfWork.LabourGRNSubs
                    .AnyAsync(i => i.GRNId == GRNId && i.ItemCancel == true);

                return isGRNCancelled || isItemCancelled;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyItemOrLabourGRNCancelAsync for GRNId: {GRNId}");
                throw;
            }
        }

        public async Task<(bool CanDelete, string Message)> ToCheckStockQtyIssued(int GRNId, int screenCode, string refNo)
        {
            try
            {
                var GRNSubIds = await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(s => s.GRNId == GRNId)
                    .Select(s => s.GRNSubId)
                    .ToListAsync();

                var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                    .Where(sa =>
                        GRNSubIds.Contains(sa.SubItemRefID) &&
                        sa.ScreenCode == screenCode && sa.RefNo == refNo &&
                        sa.BalQty < sa.AddQty)
                    .AnyAsync();

                if (usedStock)
                    return (false, "Cannot delete Labour GRN. Some sub-items have already been transacted/issued.");

                return (true, "Labour GRN can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in ToCheckStockQtyIssued for GRNId: {GRNId}");
                throw new Exception("Error checking LabourGRN delete eligibility", ex);
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteLabourGRNAsync(int GRNId, int screenCode, string refNo)
        {
            try
            {
                var quote = await _unitOfWork.LabourGRNs
                                .GetQueryable()
                                .Include(e => e.LabourGRNSubs)
                                .Where(e => e.GRNId == GRNId).FirstOrDefaultAsync();

                if (quote == null)
                    return (true, "Labour GRN can be safely deleted.");

                var quoteSubIds = quote.LabourGRNSubs
                    .Select(es => es.GRNSubId)
                    .ToList();

                bool hasPo = await _unitOfWork.LabourSCNSubs
                    .GetQueryable()
                    .AnyAsync(qs =>
                        qs.RefGRNSubId.HasValue &&
                        quoteSubIds.Contains(qs.RefGRNSubId.Value));

                if (hasPo)
                    return (false, "Cannot delete this Labour GRN as a Labour SCN exists.");

                if (quote.DcCancel || quote.ShortClose)
                    return (false, "Cannot delete this Labour GRN as it is Cancelled or Short-Closed.");


                if (quote.LabourGRNSubs.Any(es => es.ItemCancel))
                    return (false, "Cannot delete this Labour GRN as one or more GRN items are cancelled.");


                var GRNSubIds = await _unitOfWork.LabourGRNSubs
                   .GetQueryable()
                   .Where(s => s.GRNId == GRNId)
                   .Select(s => s.GRNSubId)
                   .ToListAsync();

                var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                    .Where(sa =>
                        GRNSubIds.Contains(sa.SubItemRefID) &&
                        sa.ScreenCode == screenCode && sa.RefNo == refNo &&
                        sa.BalQty < sa.AddQty)
                    .AnyAsync();

                if (usedStock)
                    return (false, "Cannot delete Labour GRN. Some sub-items have already been transacted/issued.");

                return (true, "Labour GRN can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteLabourGRNAsync for GRNId: {GRNId}");
                return (false, "Unable to verify item CanDeleteLabourGRNAsync. Please try again or contact support.");
            }
        }
        

        public async Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var grn = await _unitOfWork.LabourGRNs
                    .GetQueryable()
                    .Include(e => e.LabourGRNSubs)
                    .FirstOrDefaultAsync(e => e.GRNId == GRNId);

                if (grn == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in grn.LabourGRNSubs)
                {
                    if (sub.TransType == "In")
                    {
                        await DeleteStockAddAsync(sub.GRNSubId, sub.ItemId.Value, screenCode, grn.GRNNo);
                    }
                   
                }

                var deleted = await _unitOfWork.LabourGRNs.DeleteAsync(GRNId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Purchase GRN",
                    action: $"Deleted GRN: {grn.GRNNo}",
                    additionalInfo: $"GRN Id: {grn.GRNId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete GRN: {GRNId}");
                throw;
            }
        }

        private async Task AdjustPoSubBalanceAsync(int? refPoSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refPoSubId.HasValue || refPoSubId == 0) return;

                var isOpenPo = await _unitOfWork.MfgPoSubs
                                .GetQueryable()
                                .Where(s => s.PoSubId == refPoSubId)
                                .Join(_unitOfWork.MfgPos.GetQueryable(),
                                        sub => sub.PoId,
                                        po => po.PoId,
                                        (sub, po) => po.IsOpenPO)
                                .FirstOrDefaultAsync();

                if (!isOpenPo)
                {
                    var poSub = await _unitOfWork.MfgPoSubs.GetAsync(refPoSubId.Value);
                    if (poSub == null) return;

                    if (oldQty > 0)
                        poSub.BalQty += oldQty;

                    if (newQty > poSub.BalQty)
                        throw new InvalidOperationException($"{context}: Qty cannot exceed Quote BalQty.");

                    if (newQty > 0)
                        poSub.BalQty -= newQty;

                    await _unitOfWork.MfgPoSubs.UpdateAsync(poSub);
                    await _unitOfWork.SaveAsync();

                    
                    var totalBalQty = await _unitOfWork.MfgPoSubs
                        .GetQueryable()
                        .Where(e => e.PoId == poSub.PoId)
                        .SumAsync(e => e.BalQty);

                    var po = await _unitOfWork.MfgPos.GetAsync(poSub.PoId);
                    if (po != null)
                    {
                        po.PoTally = (totalBalQty == 0); 
                        await _unitOfWork.MfgPos.UpdateAsync(po);
                        await _unitOfWork.SaveAsync();
                    }
                }

            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustPOBalance] Validation failed in {context}");
                throw; 
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustPoBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to adjust Po balance. Please contact support.");
            }
        }

        private async Task DeleteStockAddAsync(int GRNSubId, int itemId, int screenCode, string refNo)
        {
            var addIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == GRNSubId && s.ItemId == itemId && s.ScreenCode == screenCode && s.RefNo == refNo)
                .Select(s => s.AddId)
                .ToListAsync();

            foreach (var addId in addIds)
            {
                if (addId > 0)
                    await _stockManagerService.DeleteStockAddAsync(addId);
            }
        }
        //-------------------------------------------------------------------------------------------
        public async Task<string> GetLastGRNNumberAsync(string suffix)
        {
            try
            {
                var lastGrn = await _unitOfWork.LabourGRNs
                            .GetQueryable()
                            .Where(q => q.Suffix == suffix)
                            .OrderByDescending(q => q.GRNNo)
                            .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastGrn != null)
                {
                    var parts = lastGrn.GRNNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Labour GRN number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Labour number.");
            }
        }

        public async Task<int> GetPendingPoCountAsync(int CustId)
        {
            return await _unitOfWork.MfgPos
                         .GetQueryable()
                         .Where(p =>
                             p.CustId == CustId &&
                             p.PoTally == false &&
                             (p.PoCancl == false || p.PoCancl == null) &&
                             p.MfgORLab == false &&
                             p.IsOpenPO == false && 
                             p.MfgPoSubs.Any(ps =>
                                 (ps.ItemCancel == false || ps.ItemCancel == null) &&
                                 ps.BalQty > 0
                             )
                         )
                         .CountAsync();

        }

        public async Task<bool> GetLabourGRNByIdIsCancelAsync(int GRNId)
        {
            return await _unitOfWork.LabourGRNs
                .GetQueryable()
                .Where(e => e.GRNId == GRNId)
                .AnyAsync(e =>
                    e.DcCancel == true ||
                    e.LabourGRNSubs.Any(s => s.ItemCancel == true)
                );
        }

        public async Task<bool> IsLabourGRNTransactionsMatchedAsync(int GRNId, LabourGRNVM LabGrn)
        {
            try
            {
                var GrnSubIds = await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(x => x.GRNId == GRNId)
                    .Select(x => x.GRNSubId)
                    .ToListAsync();

                bool hasQuote = GrnSubIds.Any();

                bool hasTransactions = false;

                if (hasQuote)
                {
                    // Check Manufacturing Quotation references
                    hasTransactions = await _unitOfWork.LabourSCNSubs
                        .GetQueryable()
                        .AnyAsync(pqs =>
                            pqs.RefGRNSubId.HasValue &&
                            GrnSubIds.Contains(pqs.RefGRNSubId.Value));
                }

                // Quantity mismatch check
                bool qtyMismatch = false;

                var list = LabGrn?.LabourGRNSubVMs;
                if (list != null && list.Any())
                {
                    decimal totalQty = list.Sum(x => x.Qty ?? 0);
                    decimal totalBalQty = list.Sum(x => x.BalQty ?? 0);

                    qtyMismatch = totalQty != totalBalQty;
                }

                // If either transactions exist OR quantity mismatch → return true
                return hasTransactions || qtyMismatch;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error while checking transactions for GRNID: {GRNId}");
                return false;
            }
        }
        public async Task<LabourGRNVM> GetLabourGRNByIdAsync(int GRNId)
        {
            try
            {
                
                var entity = await _unitOfWork.LabourGRNs.GetQueryable()
                .AsNoTracking()
                .AsSplitQuery()
                .Include(g => g.LabourGRNSubs).ThenInclude(s => s.Item).ThenInclude(i => i.Category)
                .Include(g => g.LabourGRNSubs).ThenInclude(s=>s.MfgPoSub).ThenInclude(m=>m.MfgPo)
                .Include(g => g.Customer)
                .Include(g => g.Store)
                .FirstOrDefaultAsync(g => g.GRNId == GRNId);

                return _mapper.Map<LabourGRNVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetLabourGRNByIdAsync({GRNId})");
                return null;
            }
        }

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int CustId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                  join q in _unitOfWork.MfgPos.GetQueryable() on qs.PoId equals q.PoId
                                  where qs.ItemId == itemId && q.CustId == CustId
                                  orderby q.PoId descending
                                  select qs.UnitPrice)
                                    .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MfgPoSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.PoSubId descending
                                      select qs.UnitPrice)
                                        .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.VendorId == CustId
                                      select isub.Rate)
                                        .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from i in _unitOfWork.ItemRepositories.GetQueryable()
                                      where i.ItemId == itemId
                                      select i.Rate)
                                        .FirstOrDefaultAsync();
                    }

                    result[itemId] = rate;
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for CustId: {CustId}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }

        public async Task<bool> IsOpenPoAsync(int poSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs
                .GetQueryable()
                .Where(s => s.PoSubId == poSubId)
                .Join(_unitOfWork.MfgPos.GetQueryable(),
                      sub => sub.PoId,
                      po => po.PoId,
                      (sub, po) => po.IsOpenPO)
                .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }

        }

        public async Task<decimal> GetPoItemBalQtyFromPoSubId(int poSubId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(e => e.PoSubId == poSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for MfgPoSubId: {poSubId} in labour grn");
                throw new InvalidOperationException("Failed to retrieve PO balance quantity. in labour grn");
            }
        }

        public async Task<LabourGRNSubVM?> GetDcSubItemDetailByDcSubIdAsync(int dcSubId)
        {
            try
            {
                return await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(q => q.GRNSubId == dcSubId)
                    .Select(q => new LabourGRNSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Dc sub item detail for DcSubId: {dcSubId}");
                throw new InvalidOperationException("Failed to retrieve DC sub-item details.");
            }
        }

        public async Task UpdateItemCancelAndAddorRevertAsync(LabourGRNSubVM subItem, int screenCode, string GRNNo, int AddStoreId, DateTime GRNDate)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var subEntity = await _unitOfWork.LabourGRNSubs.GetQueryable().Where
                                (x => x.GRNSubId == subItem.GRNSubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with GRNSubId {subItem.GRNSubId} not found.");

                if (!subItem.ItemCancel)
                {
                   // await ValidateMfgPoBalanceBeforeRevertAsync(subEntity);
                }

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.CancelItemReason = subItem.CancelItemReason;
                await _unitOfWork.LabourGRNSubs.UpdateAsync(subEntity);
                await _unitOfWork.SaveAsync();

                if (subItem.ItemCancel && subItem.TransType=="In")
                {
                    await DeleteStockAddAsync(subItem.GRNSubId, subItem.ItemId.Value, screenCode, GRNNo);
                }
                else
                {
                    if (subItem.TransType=="In")
                    {
                        await _stockManagerService.AddOrUpdateStockAsync(subItem.ItemId.Value, AddStoreId, subItem.Qty.Value, subItem.UnitPrice.Value,
                                                                        subItem.BatchNo, screenCode, subItem.GRNSubId, GRNNo, GRNDate, subItem.RowRemarks);
                    }
                    
                }

                await UpdateGRNTallyStatusAsync(subItem.GRNId);

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdateItemCancelAndAddorRevertAsync] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAndAddorRevertAsync for ItemCode {subItem.ItemCode}");
                throw new InvalidOperationException("Failed to update Item cancel/revert status. Please contact support.");
            }
        }

        private async Task ValidateMfgPoBalanceBeforeRevertAsync(LabourGRNSub sub)
        {
            if (sub.RefPoSubId.GetValueOrDefault() <= 0)
                return;

            var entity = await _unitOfWork.MfgPoSubs.GetAsync(sub.RefPoSubId.Value);
            if (entity == null)
                throw new InvalidOperationException($"Po not found for RefPoSubId: {sub.RefPoSubId}");

            if (entity.BalQty < sub.Qty)
            {
                throw new InvalidOperationException(
                    $"Cannot revert because PO balance ({entity.BalQty}) is less than required quantity ({sub.Qty})."
                );
            }
        }

        public async Task UpdateGRNTallyStatusAsync(int grnId)
        {
            try
            {


                var labourGRN = await _unitOfWork.LabourGRNs.GetAsync(grnId);
                if (labourGRN == null)
                    return;

                decimal totalBalQty = 0;
                if (labourGRN.WithoutPoGRN)
                {
                    totalBalQty = await _unitOfWork.LabourGRNSubs
                                  .GetQueryable()
                                  .Where(x => x.GRNId == grnId && !x.ItemCancel && x.TransType == "Out")
                                  .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                }
                else
                {
                    totalBalQty = await _unitOfWork.LabourGRNSubs
                                 .GetQueryable()
                                 .Where(x => x.GRNId == grnId && !x.ItemCancel && x.TransType == "In")
                                 .SumAsync(x => (decimal?)x.BalQty) ?? 0;
                }



                    labourGRN.DcTally = (totalBalQty == 0);

                await _unitOfWork.LabourGRNs.UpdateAsync(labourGRN);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[UpdateGRNTallyStatusAsync] Error updating GRN:- {grnId}");
                throw new InvalidOperationException("Failed to update labour GRN Tally status. Please contact support.");
            }
        }

        public async Task<List<LabourGRNSubVM>> GetGRNSubByGRNIdAsync(int grnId)
        {
            try
            {
                var subs = await _unitOfWork.LabourGRNSubs
                                .GetQueryable()
                                .Where(s => s.GRNId == grnId)
                                .OrderBy(s => s.SlNo)
                                .ProjectTo<LabourGRNSubVM>(_mapper.ConfigurationProvider)
                                .AsNoTracking()
                                .ToListAsync();

                return subs;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching labour GRN items for GRNId: {grnId}");
                throw new InvalidOperationException("Failed to retrieve labour GRN sub-items. Please try again.");
            }
        }

        public async Task UpdatedCancelStatusAndAddOrRevertQty(LabourGRNVM grnVM, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var existingGRN = await _unitOfWork.LabourGRNs.GetAsync(grnVM.GRNId);
                if (existingGRN == null)
                    throw new InvalidOperationException("Labour GRN not found.");

                var subs = await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(s => s.GRNId == grnVM.GRNId)
                    .ToListAsync();

                if (!grnVM.DcCancel)
                {
                    foreach (var sub in subs)
                    {
                       // await ValidateMfgPoBalanceBeforeRevertAsync(sub);
                    }
                }

                existingGRN.DcCancel = grnVM.DcCancel;
                existingGRN.CancelReason = grnVM.CancelReason;
                await _unitOfWork.LabourGRNs.UpdateAsync(existingGRN);
                await _unitOfWork.SaveAsync();

                foreach (var sub in subs)
                {
                    if (existingGRN.DcCancel && sub.TransType=="In")
                    {
                        await DeleteStockAddAsync(sub.GRNSubId, sub.ItemId.Value, screenCode, existingGRN.GRNNo);
                    }
                    else
                    {
                        if (sub.TransType=="In")
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, existingGRN.AddStoreId, sub.Qty, sub.UnitPrice.Value,
                                sub.BatchNo, screenCode, sub.GRNSubId, existingGRN.GRNNo, existingGRN.GRNDate, sub.RowRemarks);
                        }
                        
                    }
                }

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Unexpected error");
                throw new InvalidOperationException("Failed to update cancel/revert status. Please contact support.");
            }
        }

        public async Task DeleteAndResequenceAsync(LabourGRNSubVM subitem, LabourGRNVM dcVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.GRNSubId > 0) 
                {
                    var entity = await _unitOfWork.LabourGRNSubs.GetAsync(subitem.GRNSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    await _unitOfWork.LabourGRNSubs.DeleteAsync(entity.GRNSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Labour GRN",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"GRN No: {dcVM?.GRNNo}"
                    );
                }
                else
                {
                    
                    dcVM.LabourGRNSubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(x => x.GRNId == dcVM.GRNId)
                    .OrderBy(x => x.SlNo)
                    .ToListAsync();

                int slno = 1;
                foreach (var item in remaining)
                {
                    item.SlNo = slno++;
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<LabourGRNSubVM?> GetGRNSubItemDetailByGRNSubIdAsync(int GRNSubId)
        {
            try
            {
                return await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Where(q => q.GRNSubId == GRNSubId)
                    .Select(q => new LabourGRNSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Dc sub item detail for DcSubId: {GRNSubId}");
                throw new InvalidOperationException("Failed to retrieve DC sub-item details.");
            }
        }

        public async Task<bool> IsDuplicateDcNoAsync(int CustId, string dcNo, string suffix)
        {
            try
            {
                return await _unitOfWork.LabourGRNs
                .GetQueryable()
                .AnyAsync(x => x.CustId == CustId && x.RefDcNo == dcNo && x.Suffix == suffix);
            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, $"Failed to check duplicate in Labour GRN Dc No '{dcNo}'");
                return false;
            }
        }

        public async Task<LabourGRNVM> UpsertGRNAsync(LabourGRNVM labourgrnVM, int screenCode)
        {
            if (labourgrnVM == null)
                throw new ArgumentNullException(nameof(labourgrnVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                LabourGRN entity;

                if (labourgrnVM.GRNId == 0)
                {
                    entity = _mapper.Map<LabourGRN>(labourgrnVM);

                    // 🔹 Get last number with locking from repository
                    var NextNumber = await _unitOfWork.LabourGRNs.GetLastGRNNoAsync(entity.Suffix);

                    entity.GRNNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.NoOfItems = labourgrnVM.LabourGRNSubVMs.Count();
                    entity.LabourGRNSubs = labourgrnVM.LabourGRNSubVMs.Select(s => _mapper.Map<LabourGRNSub>(s)).ToList();

                    await _unitOfWork.LabourGRNs.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.LabourGRNSubs)
                    {
                        if (sub.TransType == "In")
                        {
                            //await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, entity.AddStoreId, (sub.Qty), sub.UnitPrice.Value,
                            //                                             sub.BatchNo, screenCode, sub.GRNSubId, entity.GRNNo, entity.GRNDate, null,null,false);

                            await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, entity.AddStoreId, sub.Qty,
                                  sub.UnitPrice ?? 0, sub.BatchNo, screenCode, sub.GRNSubId, entity.GRNNo, entity.GRNDate, null, null);

                        }
                    }
                    
                    changes.AppendLine("Labour GRN Created.");
                }
                else
                {
                    entity = await _unitOfWork.LabourGRNs.GetQueryable()
                        .Include(q => q.LabourGRNSubs)
                        .FirstOrDefaultAsync(q => q.GRNId == labourgrnVM.GRNId)
                        ?? throw new InvalidOperationException("labour GRN found.");

                    var parentChanges = GetPropertyChanges(entity, labourgrnVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(labourgrnVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;
                    entity.NoOfItems = entity.LabourGRNSubs.Count();
                    await HandleChildUpdatesAsync(entity, labourgrnVM.LabourGRNSubVMs, changes, screenCode);

                    changes.AppendLine("Labour GRN Updated.");
                }


                await _unitOfWork.SaveAsync();
                await UpdateGRNTallyStatusAsync(labourgrnVM.GRNId);
                await transaction.CommitAsync();

                await LogChangesAsync(changes, labourgrnVM.GRNId == 0 ? "Labour GRN Created" : "Labour GRN  Updated");

                var savedEntity = await _unitOfWork.LabourGRNs.GetQueryable()
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(q => q.LabourGRNSubs).ThenInclude(s => s.Item).ThenInclude(c => c.Category)
                    .Include(q => q.Customer)
                    .Include(q => q.Store)
                    .FirstOrDefaultAsync(q => q.GRNId == entity.GRNId);

                return _mapper.Map<LabourGRNVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Labour GRN: {labourgrnVM.GRNNo}");
                throw new InvalidOperationException("Failed to save Labour GRN. Please try again.");
            }
        }

        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
        {
            try
            {
                var sb = new StringBuilder();
                foreach (var prop in typeof(TSource).GetProperties())
                {
                    var vmProp = typeof(TTarget).GetProperty(prop.Name);
                    if (vmProp == null) continue;

                    var oldVal = prop.GetValue(entity)?.ToString() ?? "null";
                    var newVal = vmProp.GetValue(vm)?.ToString() ?? "null";

                    if (oldVal != newVal)
                        sb.AppendLine($"{prop.Name}: '{oldVal}' → '{newVal}'");
                }
                return sb.ToString();

            }
            catch (Exception ex)
            {

                _logs.LogDeveloperError(ex, $"Failed to GetPropertyChanges in Purchase GRN");
                return null;
            }
        }

        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            try
            {
                if (changes.Length == 0) return;

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Labour GRN",
                    action: action,
                    additionalInfo: changes.ToString()
                );

            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, $"Failed to LogChangesAsync in Purchase GRN");
            }
        }

        private async Task HandleChildUpdatesAsync(LabourGRN existingGRN, List<LabourGRNSubVM> incomingSubVMs, StringBuilder changes, int screenCode)
        {
            var existingSubIds = existingGRN.LabourGRNSubs.Select(s => s.GRNSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.GRNSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingGRN.LabourGRNSubs.Where(s => !incomingSubIds.Contains(s.GRNSubId)).ToList())
            {
                if (sub.TransType=="In")
                {
                    await DeleteStockAddAsync(sub.GRNSubId, sub.ItemId.Value, screenCode, existingGRN.GRNNo);

                }

                changes.AppendLine($"Child Deleted - GRNSubId: {sub.GRNSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.LabourGRNSubs.DeleteAsync(sub.GRNSubId);
                await _unitOfWork.SaveAsync();

            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                decimal.TryParse((subVM.Qty).ToString(), out decimal qty);
                if (subVM.GRNSubId == 0)
                {
                    var newSub = _mapper.Map<LabourGRNSub>(subVM);
                    newSub.GRNId = existingGRN.GRNId;
                    await _unitOfWork.LabourGRNSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
                    if (subVM.TransType == "In")
                    {
                        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, existingGRN.AddStoreId, qty,
                           subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, screenCode, newSub.GRNSubId, existingGRN.GRNNo, existingGRN.GRNDate, null);
                    }
                        
                }
                else
                {
                    var existingSub = existingGRN.LabourGRNSubs.FirstOrDefault(s => s.GRNSubId == subVM.GRNSubId);
                    if (existingSub != null)
                    {
                        if (subVM.TransType == "In")
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, existingGRN.AddStoreId, qty,
                           subVM.UnitPrice.GetValueOrDefault(), subVM.BatchNo, screenCode, subVM.GRNSubId, existingGRN.GRNNo, existingGRN.GRNDate, null);
                        }
                         
                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        public async Task<List<Dictionary<string, object>>> GetPoDetailsByVendorCode(int CustId)
        {
            try
            {
                var result = await (from p in _unitOfWork.MfgPos.GetQueryable()
                                    join ps in _unitOfWork.MfgPoSubs.GetQueryable()
                                        on p.PoId equals ps.PoId
                                    where p.CustId == CustId
                                          && !p.PoTally && p.MfgORLab==false
                                          && !p.PoCancl && !ps.ItemCancel  && ps.BalQty>0
                                    select new
                                    {
                                        ps.PoSubId,
                                        p.PoId,
                                        p.IsOpenPO,
                                        p.PONo,
                                        p.Suffix,
                                        p.PODate,
                                        ps.LineNo,
                                        ps.ItemId,
                                        ps.Item.ItemCode,
                                        ps.Item.ItemName,
                                        ps.Item.Specification,
                                        ps.Item.MeasureUnit,
                                        ps.Item.HSNCode,
                                        ps.Item.Category.CategoryName,
                                        ps.Item.CategoryCode,
                                        ps.Qty,
                                        ps.BalQty,
                                        ps.UnitPrice,
                                        ps.DueDate,
                                        p.MainRemark,
                                        // Optional cost center
                                        CostCenterId = ps.CostId == 0 ? (int?)null : ps.CostId,
                                        ProjectNo = ps.CostCenter != null ? ps.CostCenter.ProjectNo : string.Empty,

                                        // MAIN PO LEVEL VALUES
                                        p.DiscountPercent,
                                        p.DiscountAmount,
                                        p.PackingPercent,
                                        p.PackingCharges,
                                        p.InsurancePercent,
                                        p.InsuranceCharges,
                                        p.FreightCharges,
                                        p.TodayVal,
                                        p.TotalGrossAmount,
                                        p.TotalBasicAmount,

                                        // SUB ITEM VALUES
                                        ps.LineGross,
                                        ps.LineDiscountPercent,
                                        ps.LineDiscountAmount,
                                        ps.LineBasicAmount,

                                        TotalQty = _unitOfWork.PurchPoSubs.GetQueryable().Where(x => x.PoId == p.PoId).Sum(x => x.Qty)


                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["PoSubId"] = r.PoSubId,
                    ["PoId"] = r.PoId,
                    ["IsOpenPo"] = r.IsOpenPO ? "Yes" : "No",
                    ["PoNo"] = r.PONo,
                    ["Suffix"] = r.Suffix,
                    ["PoDate"] = r.PODate,
                    ["LineId"] = r.LineNo,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["Specification"] = r.Specification ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["HSNCode"] = r.HSNCode ?? string.Empty,
                    ["Category"] = r.CategoryName ?? string.Empty,
                    ["Qty"] = r.BalQty,
                    ["BalQty"] = r.BalQty,
                    ["UnitPrice"] = r.UnitPrice,
                    ["PoDuedate"] = r.DueDate,
                    ["CostCenterId"] = r.CostCenterId,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                    ["Remark"] = r.MainRemark ?? string.Empty,

                    // MAIN PO LEVEL VALUES MAPPED TO UI
                    ["MainDiscPercent"] = r.DiscountPercent,
                    ["MainDiscAmt"] = r.DiscountAmount,
                    ["PackingPercent"] = r.PackingPercent,
                    ["PackingAmt"] = r.PackingCharges,
                    ["InsurancePercent"] = r.InsurancePercent,
                    ["InsuranceAmt"] = r.InsuranceCharges,
                    ["FreightAmt"] = r.FreightCharges,
                    ["TodayVal"] = r.TodayVal,

                    ["TotalGrossAmt"] = r.TotalGrossAmount,
                    ["TotalBasicAmt"] = r.TotalBasicAmount,

                    // SUB ITEM LEVEL VALUES
                    ["LineGross"] = r.LineGross,
                    ["SubDiscPercent"] = r.LineDiscountPercent,
                    ["SubDiscAmt"] = r.LineDiscountAmount,
                    ["LineBasicAmt"] = r.LineBasicAmount,

                    ["TotalQty"] = r.TotalQty,
                    ["CategoryCode"] = r.CategoryCode,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching PO details for CustId: {CustId}");
                throw new InvalidOperationException("Failed to retrieve PO details. Please try again.");
            }
        }

        public async Task<List<AssemblyDefVM>> GetAssemblyItemsAsync(int assemblyId)
        {
            try
            {
                return await _unitOfWork.AssmblyDefs
                    .GetQueryable()
                    .Where(a => a.AssmblyID == assemblyId)
                    .Select(a => new AssemblyDefVM
                    {
                        ItemId = a.PartItem.ItemId,
                        PartItemCode = a.PartItem.ItemCode,
                        PartItemName = a.PartItem.ItemName,
                        UOM = a.PartItem.MeasureUnit,
                        PartSpecification = a.PartItem.Specification,
                        HSNCode = a.PartItem.HSNCode,
                        CategoryName = a.PartItem.Category.CategoryName,
                        UtilQty = a.UtilQty,
                        ReqQty = a.UtilQty
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetAssemblyItemsAsync. AssemblyId: {assemblyId}");
                return new List<AssemblyDefVM>();
            }
        }


        public async Task<List<ItemVM>> GetRawMaterialItemsAsync(int compItemId)
        {
            return await (
                 from i in _unitOfWork.ItemRepositories.GetQueryable().AsNoTracking()
                 join c in _unitOfWork.CompMasters.GetQueryable().AsNoTracking()
                     on i.ItemId equals c.RMId
                 where c.CompItemId == compItemId
                 orderby c.IsDefaultRM descending
                 select new ItemVM
                 {
                     ItemId = c.RMId.Value,
                     ItemCode = i.ItemCode,
                     ItemName = i.ItemName,
                     MeasureUnit = i.MeasureUnit,
                     Specification = i.Specification,
                     CategoryName=i.Category.CategoryName,
                     Weight = c.Weight
                 }).ToListAsync();
        }


        public static class DynamicWhereBuilder
        {
            public static IQueryable<LabourGRN> ApplyFilter(IQueryable<LabourGRN> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString()!.Trim();

                switch (field)
                {

                    case "GRNNo":
                        return query.Where(x => x.GRNNo.Contains(val.ToString()));
                    case "RefDcNo":
                        return query.Where(x => x.RefDcNo.Contains(val.ToString()));
                    case "Customer":
                        return query.Where(x => x.Customer.CustName.Contains(val.ToString()));
                    case "ItemCode":
                        return query.Where(x => x.LabourGRNSubs.Any(s => s.Item.ItemCode.Contains(val.ToString())));
                    case "ItemName":
                        return query.Where(x => x.LabourGRNSubs.Any(s => s.Item.ItemName.Contains(val.ToString())));
                    case "CreatedBy":
                        return query.Where(x => x.CreatedBy.Contains(val.ToString()));

                    case "FromDate":
                        return query.Where(x => x.CreatedDate >= DateTime.Parse(val.ToString()));

                    case "ToDate":
                        return query.Where(x => x.CreatedDate <= DateTime.Parse(val.ToString()));
                    case "Status":
                        return ApplyStatusFilter(query, val.ToString());
                    case "PoNo":
                        {
                            string part1 = val;
                            string part2 = string.Empty;

                            int slashIndex = val.IndexOf('/');
                            if (slashIndex > -1)
                            {
                                part1 = val[..slashIndex].Trim();
                                part2 = val[(slashIndex + 1)..].Trim();
                            }

                            return query.Where(x =>
                                x.LabourGRNSubs.Any(s =>
                                    s.MfgPoSub != null &&
                                    s.MfgPoSub.MfgPo != null &&
                                    (string.IsNullOrEmpty(part1) ||
                                        s.MfgPoSub.MfgPo.PONo.StartsWith(part1)) &&
                                    (string.IsNullOrEmpty(part2) ||
                                        (x.Suffix != null && x.Suffix.Contains(part2)))
                                )
                            );
                        }
                }

                return query;
            }
            private static IQueryable<LabourGRN> ApplyStatusFilter(
             IQueryable<LabourGRN> query, string status)
            {
                try
                {
                    return status switch
                    {
                        "Completed" =>
                            query.Where(x => x.DcTally),

                        "Pending" =>
                            query.Where(x =>
                                !x.DcTally &&
                                !x.DcCancel &&
                                !x.ShortClose),

                        "Cancelled" =>
                            query.Where(x => x.DcCancel),

                        "Short-Closed" =>
                            query.Where(x => x.ShortClose),

                        _ => query
                    };
                }
                catch
                {
                    return query;
                }
            }
        }


        public async Task<(bool CanItemCancel, string Message)> CanLabourGRNItemCancelCheckAsync(LabourGRNSubVM subItem)
        {
            try
            {
                bool hasPo = await _unitOfWork.LabourSCNSubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefGRNSubId.HasValue && qs.RefGRNSubId == subItem.GRNSubId && !qs.ItemCancel);
                if (hasPo)
                    return (false, "Cannot cancel this Item as a Labour SCN transaction exists.");

                return (true, "Item can be safely Cancell.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanLabourGRNItemCancelCheckAsync for GRNSubId: {subItem.GRNSubId}");
                return (false, "Unable to verify item cancellation status. Please try again or contact support.");
            }
        }

        public async Task UpsertlabourGRNShortCloseAsync(LabourGRNVM LabourGRnVms)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingGRN = await _unitOfWork.LabourGRNs.GetAsync(LabourGRnVms.GRNId);
                if (existingGRN == null)
                    throw new InvalidOperationException("Sales Enquiry not found.");

                existingGRN.ShortClose = LabourGRnVms.ShortClose;

                await _unitOfWork.LabourGRNs.UpdateAsync(existingGRN);
                await _unitOfWork.SaveAsync();

                await UpdateLabourGrnTallyStatusAsync(LabourGRnVms.GRNId);

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpsertlabourGRNShortCloseAsync] Validation issue");
               
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "[UpsertlabourGRNShortCloseAsync] Unexpected error");
               
            }
        }
        public async Task UpdateLabourGrnTallyStatusAsync(int GRNId)
        {
            try
            {
                decimal totalBalQty = await _unitOfWork.LabourGRNSubs
                    .GetQueryable()
                    .Where(x => x.GRNId == GRNId && !x.ItemCancel)
                    .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                var gRN = await _unitOfWork.LabourGRNs.GetAsync(GRNId);
                if (gRN == null)
                    return;

                if (gRN.ShortClose || gRN.DcCancel)
                    return;

                gRN.DcTally = (totalBalQty == 0);

                await _unitOfWork.LabourGRNs.UpdateAsync(gRN);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[UpdateLabourGrnTallyStatusAsync] Error updating GRNID {GRNId}");
                
            }
        }

        public async Task<List<LabourGRNSub>> GetlabourGRNSubDetailsByDcIdAsync(int DCID)
        {
            try
            {
                var subs = await _unitOfWork.LabourGRNSubs
                                 .GetQueryable()
                                 .Where(s => s.GRNId == DCID)
                                 .OrderBy(s => s.SlNo)
                                 .AsNoTracking()
                                 .AsSplitQuery()
                                 .ToListAsync();

                return subs;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching GetlabourGRNSubDetailsByDcIdAsync items for DCid: {DCID}");
                return null;
            }
        }


    }



}
