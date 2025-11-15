using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.Data.Inventory_Stock_.ToolCrib;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.ToolCribViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.BusinessLayer.BusinessService.InventoryService
{
    public class ToolCribReturnService : IToolCribReturnService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IStockManagerService _stockManagerService;
        public ToolCribReturnService(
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


        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);
        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);
        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();


        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);

        public async Task<int> GetPendingToolCribIssueCountAsync(int tcId)
        {
            return await _unitOfWork.ToolCribIssues
                .GetQueryable()
                .Where(e => e.TCIssueId == tcId && e.TCIssueTally == false)
                .CountAsync();
        }

        public async Task<ToolCribReturnVM?> GetToolCribReturnByDcIdAsync(int tcReturnId)
        {
            try
            {
                var entity = await _unitOfWork.ToolCribReturns.GetQueryable()
                            .Include(q => q.ToolCribReturnSubs)
                            .ThenInclude(s => s.Item)
                            .Include(q => q.ToolCribReturnSubs)
                            .ThenInclude(s => s.ToolCribIssueSub)
                            .Include(q => q.ToolCribReturnSubs)
                            .ThenInclude(s => s.ToolCribIssueSub.ToolCribIssue)
                            .FirstOrDefaultAsync(q => q.TCReturnId == tcReturnId);


                return _mapper.Map<ToolCribReturnVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetToolCribReturnByDcIdAsync({tcReturnId})");
                return null;
            }
        }


        public async Task<decimal> GetTCIssueItemBalQtyFromTCIssueSubId(int tcIssueSubId)
        {
            try
            {
                return await _unitOfWork.ToolCribIssueSubs.GetQueryable()
                    .Where(e => e.TCIssueSubId == tcIssueSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for TCIssueSubId: {tcIssueSubId}");
                throw new InvalidOperationException("Failed to retrieve Tool Crib Issue balance quantity.");
            }
        }

        public async Task<ToolCribReturnSubVM?> GetTCReturnSubItemDetailByTCReturnSubIdAsync(int tcReturnSubId)
        {
            try
            {
                return await _unitOfWork.ToolCribReturnSubs
                    .GetQueryable()
                    .Where(q => q.TCReturnSubId == tcReturnSubId)
                    .Select(q => new ToolCribReturnSubVM
                    {
                        AccpQty = q.AccpQty,
                        RejQty = q.RejQty,
                        RewQty = q.RewQty,
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching ToolCrib Return sub item detail for TCReturnSubId: {tcReturnSubId}");
                throw new InvalidOperationException("Failed to retrieve ToolCrib Return sub-item details.");
            }
        }

        public async Task<IEnumerable<ToolCribReturnVM>> GetAllToolCribReturnAsync()
        {
            try
            {
                var entities = await _unitOfWork.ToolCribReturns.GetAllWithIncludeAsync(q => true,
                     q => q.ToolCribReturnSubs);
                return _mapper.Map<IEnumerable<ToolCribReturnVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllToolCribReturnAsync");
                return Enumerable.Empty<ToolCribReturnVM>();
            }
        }

        public async Task<ToolCribReturn?> GetLastToolCribReturnAsync(int tcReturnId)
        {
            try
            {
                return await _unitOfWork.ToolCribReturns.GetLatestAsync(
                    q => q.TCReturnId == tcReturnId,
                    q => q.TCReturnId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastToolCribReturnAsync for TCReturnId: {tcReturnId}");
                throw new InvalidOperationException("Failed to retrieve last return. Please try again.");
            }
        }

        public async Task<ToolCribReturnVM> UpsertToolCribReturnAsync(ToolCribReturnVM tcReturnVM, int screenCode)
        {
            if (tcReturnVM == null)
                throw new ArgumentNullException(nameof(tcReturnVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            try
            {
                ToolCribReturn entity;

                if (tcReturnVM.TCReturnId == 0)
                {
                    entity = _mapper.Map<ToolCribReturn>(tcReturnVM);

                    var NextNumber = await _unitOfWork.ToolCribReturns.GetLastReturnNoAsync(entity.Suffix);
                    entity.TCReturnNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.ToolCribReturnSubs = tcReturnVM.ToolCribReturnSubVMs.Select(s => _mapper.Map<ToolCribReturnSub>(s)).ToList();

                    await _unitOfWork.ToolCribReturns.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var sub in entity.ToolCribReturnSubs)
                    {
                        if (sub.RefTCIssueSubId > 0)
                        {
                            var totQty = sub.AccpQty + sub.RejQty + sub.RewQty;

                            await AdjustToolCribIssueBalanceAsync(
                                sub.RefTCIssueSubId,
                                0,
                                totQty,
                                "Tool Crib return Creation"
                            );
                        }

                        await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, entity.StoreId.Value, sub.AccpQty,
                            1, null, screenCode, sub.TCReturnSubId, entity.TCReturnNo, entity.TCReturnDate, sub.Remark);

                        if(sub.RejQty >0)
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, 6, sub.RejQty,
                                1, null, screenCode, sub.TCReturnSubId, entity.TCReturnNo, entity.TCReturnDate,sub.RejRemark);
                        }

                        if(sub.RewQty >0)
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(sub.ItemId.Value, 7, sub.RewQty,
                                1, null, screenCode, sub.TCReturnSubId, entity.TCReturnNo, entity.TCReturnDate,sub.RewRemark);
                        }
                    }

                    changes.AppendLine("Tool-Crib Return Created.");
                }
                else
                {
                    entity = await _unitOfWork.ToolCribReturns.GetQueryable()
                        .Include(q => q.ToolCribReturnSubs)
                        .FirstOrDefaultAsync(q => q.TCReturnId == tcReturnVM.TCReturnId)
                        ?? throw new InvalidOperationException("Tool Crib Return not found.");

                    var parentChanges = GetPropertyChanges(entity, tcReturnVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(tcReturnVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, tcReturnVM.ToolCribReturnSubVMs, changes, screenCode);

                    changes.AppendLine("Tool-Crib Return Updated.");
                }

                await _unitOfWork.SaveAsync();

                await LogChangesAsync(changes, tcReturnVM.TCReturnId == 0 ? "Tool Crib Return Created" : "Tool Crib Return Updated");

                var savedEntity = await _unitOfWork.ToolCribReturns.GetQueryable()
                    .Include(q => q.ToolCribReturnSubs).ThenInclude(s => s.Item)
                    .Include (q => q.Store)
                    .FirstOrDefaultAsync(q => q.TCReturnId == entity.TCReturnId);

                return _mapper.Map<ToolCribReturnVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to upsert Tool Crib Return: {tcReturnVM.TCReturnNo}");
                throw new InvalidOperationException("Failed to save Tool Crib Return. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(ToolCribReturn existingtcr, List<ToolCribReturnSubVM> incomingSubVMs, StringBuilder changes, int screenCode)
        {
            var existingSubIds = existingtcr.ToolCribReturnSubs.Select(s => s.TCReturnSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.TCReturnSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingtcr.ToolCribReturnSubs.Where(s => !incomingSubIds.Contains(s.TCReturnSubId)).ToList())
            {
                if (sub.RefTCIssueSubId > 0)
                {
                    var totQty = sub.AccpQty + sub.RejQty + sub.RewQty;

                    await AdjustToolCribIssueBalanceAsync(
                        sub.RefTCIssueSubId,
                        totQty,
                        0,
                        "Tool Crib return Delete"
                    );
                }

                await DeleteStockAddAsync(sub.TCReturnSubId, sub.ItemId.Value, screenCode);

                changes.AppendLine($"Child Deleted - TCReturnSubId: {sub.TCReturnSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.ToolCribReturnSubs.DeleteAsync(sub.TCReturnSubId);
                await _unitOfWork.SaveAsync();
            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.TCReturnSubId == 0)
                {
                    var newSub = _mapper.Map<ToolCribReturnSub>(subVM);
                    newSub.TCReturnId = existingtcr.TCReturnId;
                    await _unitOfWork.ToolCribReturnSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.AccpQty}");

                    if (subVM.RefTCIssueSubId > 0)
                    {
                        var totQty = subVM.AccpQty.GetValueOrDefault() + subVM.RejQty.GetValueOrDefault() + subVM.RewQty.GetValueOrDefault();

                        await AdjustToolCribIssueBalanceAsync(
                            subVM.RefTCIssueSubId,
                            0,
                            totQty,
                            "Tool Crib return Creation"
                        );
                    }

                    await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, existingtcr.StoreId.Value, newSub.AccpQty,
                            1, null, screenCode, newSub.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.Remark);

                    if (subVM.RejQty > 0)
                    {
                        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, 6, newSub.RejQty,
                            1, null, screenCode, newSub.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.RejRemark);
                    }

                    if (subVM.RewQty > 0)
                    {
                        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, 7, newSub.RewQty,
                            1, null, screenCode, newSub.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.RewRemark);
                    }

                }
                else
                {
                    var existingSub = existingtcr.ToolCribReturnSubs.FirstOrDefault(s => s.TCReturnSubId == subVM.TCReturnSubId);
                    if (existingSub != null)
                    {

                        if (subVM.RefTCIssueSubId > 0)
                        {
                            var totQty = subVM.AccpQty.GetValueOrDefault() + subVM.RejQty.GetValueOrDefault() + subVM.RewQty.GetValueOrDefault();

                            await AdjustToolCribIssueBalanceAsync(
                                subVM.RefTCIssueSubId,
                                existingSub.AccpQty + existingSub.RejQty + existingSub.RewQty,
                                totQty,
                                "Tool Crib return Update"
                            );
                        }

                        await DeleteStockAddAsync(subVM.TCReturnSubId, subVM.ItemId.Value, screenCode);

                        await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, existingtcr.StoreId.Value , subVM.AccpQty.GetValueOrDefault(),
                           1, null, screenCode, subVM.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.Remark);

                        if (subVM.RejQty > 0)
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, 6, subVM.RejQty.GetValueOrDefault(),
                                1, null, screenCode, subVM.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.RejRemark);
                        }

                        if (subVM.RewQty > 0)
                        {
                            await _stockManagerService.AddOrUpdateStockAsync(subVM.ItemId.Value, 7, subVM.RewQty.GetValueOrDefault(),
                                1, null, screenCode, subVM.TCReturnSubId, existingtcr.TCReturnNo, existingtcr.TCReturnDate,subVM.RewRemark);
                        }

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }


        private async Task DeleteStockAddAsync(int tcReturnSubId, int itemId, int screenCode)
        {
            var addIds = await _unitOfWork.StockAdds
                .GetQueryable()
                .Where(s => s.SubItemRefID == tcReturnSubId
                            && s.ItemId == itemId
                            && s.ScreenCode == screenCode)
                .Select(s => s.AddId)
                .ToListAsync();

            if (addIds?.Any() != true)
                return;

            foreach (var addId in addIds.Where(x => x > 0))
                await _stockManagerService.DeleteStockAddAsync(addId);

            await _unitOfWork.SaveAsync();
        }



        private async Task AdjustToolCribIssueBalanceAsync(int? refTciSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refTciSubId.HasValue || refTciSubId == 0) return;

                var issueSub = await _unitOfWork.ToolCribIssueSubs.GetAsync(refTciSubId.Value);
                if (issueSub == null) return;

                if (oldQty > 0)
                    issueSub.BalQty += oldQty;

                if (newQty > issueSub.BalQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Tool Crib Issue BalQty.");

                if (newQty > 0)
                    issueSub.BalQty -= newQty;

                await _unitOfWork.ToolCribIssueSubs.UpdateAsync(issueSub);
                await _unitOfWork.SaveAsync();

                var totalBalQty = await _unitOfWork.ToolCribIssueSubs
                    .GetQueryable()
                    .Where(e => e.TCIssueId == issueSub.TCIssueId)
                    .SumAsync(e => e.BalQty);

                var Issue = await _unitOfWork.ToolCribIssues.GetAsync(issueSub.TCIssueId);
                if (Issue != null)
                {
                    Issue.TCIssueTally = (totalBalQty == 0);
                    await _unitOfWork.ToolCribIssues.UpdateAsync(Issue);
                    await _unitOfWork.SaveAsync();
                }
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustToolCribIssueBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustToolCribIssueBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to Adjust Issue Balance. Please contact support.");
            }
        }

        // Get property changes for logging
        private string GetPropertyChanges<TSource, TTarget>(TSource entity, TTarget vm)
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

        // Logging
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Enquiry Sales",
                action: action,
                additionalInfo: changes.ToString()
            );
        }

        public async Task<(decimal AddQty, decimal BalQty)> GetQtyBalQtyByStockAddAsync(
                        int screenCode,
                        int storeId,
                        int itemId,
                        int subItemRefId)
        {
            try
            {
                return await _stockManagerService.GetQtyBalQtyByStockAddAsync(
                    screenCode,
                    storeId,
                    itemId,
                    subItemRefId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching stock details for Screen Code: {screenCode}, SubItemRefId: {subItemRefId}");
                throw new InvalidOperationException("Failed to retrieve SCNGen sub-item stock details.");
            }
        }


        public async Task DeleteAndResequenceAsync(ToolCribReturnSubVM subitem, ToolCribReturnVM tcrVM, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.TCReturnSubId > 0)
                {
                    var entity = await _unitOfWork.ToolCribReturnSubs.GetAsync(subitem.TCReturnSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    if (entity.RefTCIssueSubId > 0)
                    {
                        var TotQty = entity.AccpQty + entity.RejQty + entity.RewQty;
                        await AdjustToolCribIssueBalanceAsync(subitem.RefTCIssueSubId, TotQty, 0, "ToolCribReturn Deletion");
                    }

                    await DeleteStockAddAsync(subitem.TCReturnSubId, subitem.ItemId.Value, screenCode);

                    await _unitOfWork.ToolCribReturnSubs.DeleteAsync(entity.TCReturnSubId);
                    await _unitOfWork.SaveAsync();

                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Inv ToolCribReturn",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"ToolCribReturn No: {tcrVM?.TCReturnNo}"
                    );
                }
                else
                {
                    tcrVM.ToolCribReturnSubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.ToolCribReturnSubs
                    .GetQueryable()
                    .Where(x => x.TCReturnId == tcrVM.TCReturnId)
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

        public async Task<(bool CanDelete, string Message)> CanDeleteToolCribReturnByDcIdAsync(int tcReturnId, int screenCode)
        {
            try
            {
                //var scnGenSubIds = await _unitOfWork.ToolCribIssueSubs
                //    .GetQueryable()
                //    .Where(s => s.TCIssueId == tcIssueId)
                //    .Select(s => s.TCIssueSubId)
                //    .ToListAsync();

                //if (!scnGenSubIds.Any())
                //    return (true, "Tool-Crib Issue can be safely deleted (no sub-items found).");

                //var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                //    .Where(sa =>
                //        scnGenSubIds.Contains(sa.SubItemRefID) &&
                //        sa.ScreenCode == screenCode &&
                //        sa.BalQty < sa.AddQty)
                //    .AnyAsync();

                //if (usedStock)
                //    return (false, "Cannot delete Tool-Crib Issue. Some sub-items have already been transacted.");

                return (true, "Tool-Crib Issue can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteToolCribIssueAsync for TCReturnId: {tcReturnId}");
                throw new Exception("Error checking Tool-Crib Issue delete eligibility", ex);
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteToolCribReturnAsync(int tcReturnId, int screenCode)
        {
            try
            {
                var scnGenSubIds = await _unitOfWork.ToolCribReturnSubs
                    .GetQueryable()
                    .Where(s => s.TCReturnId == tcReturnId)
                    .Select(s => s.TCReturnSubId)
                    .ToListAsync();

                if (!scnGenSubIds.Any())
                    return (true, "Tool Crib Return can be safely deleted (no sub-items found).");

                var usedStock = await _unitOfWork.StockAdds.GetQueryable()
                    .Where(sa =>
                        scnGenSubIds.Contains(sa.SubItemRefID) &&
                        sa.ScreenCode == screenCode &&
                        sa.BalQty < sa.AddQty)
                    .AnyAsync();

                if (usedStock)
                    return (false, "Cannot delete Tool Crib Return. Some sub-items have already been transacted/issued.");

                return (true, "Tool Crib Return can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteToolCribReturnAsync for TcReturnId: {tcReturnId}");
                throw new Exception("Error checking Tool Crib Return delete eligibility", ex);
            }
        }

        public async Task<bool> DeleteToolCribReturnByDcIdAsync(int tcReturnId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var toolcribreturn = await _unitOfWork.ToolCribReturns
                    .GetQueryable()
                    .Include(e => e.ToolCribReturnSubs)
                    .FirstOrDefaultAsync(e => e.TCReturnId == tcReturnId);

                if (toolcribreturn == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in toolcribreturn.ToolCribReturnSubs)
                {
                    if (sub.RefTCIssueSubId > 0)
                    {
                        var TotalQty = sub.AccpQty + sub.RejQty + sub.RewQty;
                        await AdjustToolCribIssueBalanceAsync(sub.RefTCIssueSubId, TotalQty, 0, "ToolCribReturn Deletion");
                    }

                    await DeleteStockAddAsync(sub.TCReturnSubId, sub.ItemId.Value, screenCode);
                }

                var deleted = await _unitOfWork.ToolCribReturns.DeleteAsync(tcReturnId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "ToolCribReturn List",
                    action: $"Deleted ToolCribReturn: {toolcribreturn.TCReturnNo}",
                    additionalInfo: $"Tc Id: {toolcribreturn.TCReturnId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete ToolCribReturn: {tcReturnId}");
                throw;
            }
        }

        public async Task<List<ToolCribReturnSubVM>> GetToolCribReturnSubByDcIdAsync(int tcReturnId)
        {
            try
            {
                var subs = await _unitOfWork.ToolCribReturnSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.ToolCribIssueSub.ToolCribIssue)
                    .Where(s => s.TCReturnId == tcReturnId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ToolCribReturnSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Inventory ToolCribReturn items for TCReturnId: {tcReturnId}");
                throw new InvalidOperationException("Failed to retrieve ToolCribReturn sub-items. Please try again.");
            }
        }

        public async Task<List<Dictionary<string, object>>> GetToolCribIssueDetailsByTCId(int tcId)
        {
            try
            {
                var query = _unitOfWork.ToolCribIssues.GetQueryable()
                    .Include(e => e.ToolCribIssueSubs)
                        .ThenInclude(es => es.Item)
                    .Where(e => e.TCIssueId == tcId
                                && e.IsReturn == true)
                    .SelectMany(e => e.ToolCribIssueSubs
                        .Select(sub => new
                        {
                            e.TCIssueId,
                            RefTCIssueSubId = sub.TCIssueSubId,
                            e.TCIssueNo,
                            e.TCIssueDate,
                            sub.ItemId,
                            ItemCode = sub.Item != null ? sub.Item.ItemCode : "",
                            ItemName = sub.Item != null ? sub.Item.ItemName : "",
                            UOM = sub.Item != null ? sub.Item.MeasureUnit : "",
                            Qty = sub.BalQty,
                            TCRowRemarks = sub.Remark ?? "",
                            BalQty = sub.BalQty
                        }));

                var result = await query.ToListAsync();

               
                if (!result.Any())
                {
                    return new List<Dictionary<string, object>>();
                }

                return result.Select(r => new Dictionary<string, object>
                {
                    ["TcIssueId"] = r.TCIssueId,
                    ["TciSubId"] = r.RefTCIssueSubId,
                    ["TCNo"] = r.TCIssueNo,
                    ["TCDate"] = r.TCIssueDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? "",
                    ["ItemName"] = r.ItemName ?? "",
                    ["MeasureUnit"] = r.UOM ?? "",
                    ["QtyOut"] = r.BalQty,
                    ["BalQty"] = r.BalQty,
                    ["TCRowRemarks"] = r.TCRowRemarks ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching issue details for TcIssueId: {tcId}");
                throw new InvalidOperationException("Failed to retrieve issue details. Please try again.");
            }
        }




        public async Task<string> GetToolCribReturnNumberAsync(string suffix)
        {
            try
            {
                var lastReturn = await _unitOfWork.ToolCribReturns
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.TCReturnNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastReturn != null)
                {
                    var parts = lastReturn.TCReturnNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating toolcribreturn number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate toolcribreturn number.");
            }
        }


        public async Task<List<ToolCribReturnSubVM>> GetDistinctRefToolCribIssuesByDcIdAsync(int tcReturnId)
        {
            return await _unitOfWork.ToolCribReturns
                .GetQueryable()
                .Where(s => s.TCReturnId == tcReturnId)
                .GroupBy(s => new { s.TCReturnNo ,s.TCReturnDate})
                .Select(g => new ToolCribReturnSubVM
                {
                    RefTCIssueNo = g.Key.TCReturnNo,
                    RefTCIssueDate = g.Key.TCReturnDate
                })
                .ToListAsync();
        }

        public async Task<decimal> GetToolCribIssueItemBalQtyFromTCSubId(int tcSubId)
        {
            try
            {
                return await _unitOfWork.ToolCribIssueSubs.GetQueryable()
                    .Where(e => e.TCIssueSubId == tcSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for TCSubId: {tcSubId}");
                throw new InvalidOperationException("Failed to retrieve issue balance quantity.");
            }
        }

        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.ToolCribIssueSubs.GetQueryable()
                                    where qs.ItemId == itemId
                                    orderby qs.TCIssueSubId descending
                                    select qs.UnitPrice)
                                    .FirstOrDefaultAsync();
                    

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId 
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
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }


        public async Task<bool> GetAutoGenerateToolCribReturnFlagAsync()
        {
            try
            {
                var screenSetting = await _unitOfWork.ScreenManagements.GetQueryable()
                    .Where(s => s.ScreenName == "ToolCribReturn" && s.Display == "Auto Generate ToolCribReturn No.")
                    .Select(s => s.Required)
                    .FirstOrDefaultAsync();

                return screenSetting;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAutoGenerateToolCribReturnFlagAsync");
                return false;
            }
        }

        public async Task<IEnumerable<ToolCribReturnVM>> GetAllToolCribReturnDetailsAsync()
        {
            try
            {
                var entities = await _unitOfWork.ToolCribReturns.GetAllWithIncludeAsync(q => true,
                    //q => q.User,
                    q => q.ToolCribReturnSubs);
                return _mapper.Map<IEnumerable<ToolCribReturnVM>>(entities);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllToolCribReturnDetailsAsync");
                return Enumerable.Empty<ToolCribReturnVM>();
            }
        }

        public async Task<List<Dictionary<string, object>>> GetAllOpenToolCribIssuesAsync()
        {
            try
            {

                var result = await (from e in _unitOfWork.ToolCribIssues.GetQueryable()
                                    join es in _unitOfWork.ToolCribIssueSubs.GetQueryable()
                                        on e.TCIssueId equals es.TCIssueId
                                    where  !e.TCIssueTally && es.BalQty > 0 && e.IsReturn 
                                    select new
                                    {
                                        es.TCIssueSubId,
                                        e.TCIssueNo,
                                        e.Suffix,
                                        e.TCIssueDate,
                                        es.ItemId,
                                        es.Item.ItemCode,
                                        es.Item.ItemName,
                                        es.Item.MeasureUnit,
                                        es.QtyOut,
                                        es.BalQty,
                                        es.UnitPrice,
                                        es.Remark
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["RefTCIssueSubId"] = r.TCIssueSubId,
                    ["TCIssueNo"] = $"{r.TCIssueNo}{r.Suffix}",
                    ["TCIssueDate"] = r.TCIssueDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["MeasureUnit"] = r.MeasureUnit ?? string.Empty,
                    ["Qty"] = r.QtyOut,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = r.UnitPrice,
                    ["Remarks"] = r.Remark
                }).ToList();

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching open ToolCribIssues");
                throw new InvalidOperationException("Failed to retrieve open ToolCribIssues. Please try again.");
            }
        }

        public async Task<bool> IsDuplicateToolCribReturnAsync(string dcNo, string suffix, int? currentDcId = null)
        {
            if (string.IsNullOrWhiteSpace(dcNo))
                return false;

            try
            {
                return await _unitOfWork.ToolCribReturns
                    .GetQueryable()
                    .AnyAsync(x => x.TCReturnNo == dcNo
                                && x.Suffix == suffix
                                //&& x.UserId == userId
                                && (currentDcId == null || x.TCReturnId != currentDcId));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in IsDuplicateToolCribReturnAsync for DcNO: {dcNo}");
                throw new InvalidOperationException("Failed to check duplicate TCR.");
            }
        }

        public async Task<IEnumerable<Store?>> GetAllReturnStoresAsync()
        {
            try
            {
                return await _unitOfWork.Stores.GetQueryable()
                    .Where(s => s.CanIssue)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching issue stores");
                return Enumerable.Empty<Store?>();
            }
        }


        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);

        public async Task<int> GetPendingIssueCountAsync()
        {
            return await _unitOfWork.ToolCribIssues
                .GetQueryable()
                .Where(e => e.TCIssueTally == false && e.IsReturn)
                .CountAsync();
        }

        public async Task<(List<ToolCribReturnVM> toolCribReturnVMs, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize)
        {
            var query = _unitOfWork.ToolCribReturns.GetQueryable()
                .Include(x => x.Store)
                .Include(x => x.ToolCribReturnSubs)
                .AsNoTracking();

            int TotalCount = await query.CountAsync();

            var tcReturnVMs = await query
                .OrderByDescending(x => x.TCReturnId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ToolCribReturnVM>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return (tcReturnVMs, TotalCount);
        }

        public async Task<IEnumerable<ToolCribIssue>> GetAllToolCribIssueNosAsync()
        {
            try
            {
                return await _unitOfWork.ToolCribIssues.GetQueryable()
                    .Where(s => s.IsReturn == true)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching issue stores");
                return Enumerable.Empty<ToolCribIssue>();
            }
        }

        public async Task<List<ToolCribIssueSub>> GetToolCribIssueSubByTCIdAsync(int tcId)
        {
            try
            {
                var subs = await _unitOfWork.ToolCribIssueSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.TCIssueId == tcId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ToolCribIssueSub>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Inventory ToolCribReturn items for TcIssueId: {tcId}");
                throw new InvalidOperationException("Failed to retrieve Tool Crib Return sub-items. Please try again.");
            }
        }

    }

}
