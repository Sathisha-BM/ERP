using AutoMapper;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.Production.ProductionSCNAssembly;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionSCNAssyViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.ProductionService
{
    public class ProductionSCNAssyService :IProductionSCNAssyservice
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public ProductionSCNAssyService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
        }



        // 🔹 Customers
        public async Task<List<CustomerVM>> GetCustomersAsync(int? custId = null)
        {
            if (custId.HasValue && custId.Value > 0)
            {
                var customer = await _commonService.GetCustomerByIdAsync(custId.Value);
                return customer != null ? new List<CustomerVM> { customer } : new List<CustomerVM>();
            }
            return await _commonService.GetAllActiveCustomersAsync();
        }

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        // 🔹 Items
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        // 🔹 Terms
        public async Task<List<TermsAndConditions>> GetTermsAsync()
            => await _commonService.GetAllActiveTermsAsync();

        // 🔹 Currency
        public async Task<List<Currency>> GetCurrenciesAsync()
            => (await _commonService.GetCurrenciesAsync()).ToList();

        public async Task<Currency?> GetCurrencyByIdAsync(int currId)
            => (await _commonService.GetCurrencyByIdAsync(currId));

        // 🔹 Get latest currency rate (from CurrencyToday Service)
        public async Task<decimal?> GetLatestCurrencyValueAsync(int currId)
            => await _commonService.GetLatestCurrencyValueAsync(currId);

        // 🔹 Decimal places
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        // 🔹 Contacts
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);


        // 🔹 Consignee addresses
        public async Task<List<CustomerIndirect>> GetConsigneeAddressesAsync(int custId)
            => await _commonService.GetConsigneeAddressesAsync(custId);

        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();
        //Stores
        public async Task<List<Store>> GetAllIssueStoresAsync()
        {
            var result = await _commonService.GetAllIssueStoresAsync();
            return result.ToList();
        }

        public async Task<List<Store>> GetAllAddStoresAsync()
        {
            var result = await _commonService.GetAllAddStoresAsync();
            return result.ToList();
        }

        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);


        // 🔹 Production Assembly SCN operations


        public async Task<ProductionSCNAssyVM?> GetProductionSCNByScnIdAsync(int scnId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionSCNAssys.GetQueryable()
                    .Include(q => q.ProductionSCNAssySubs)
                    .Include(q => q.ProductionSCNAssySubs).ThenInclude(s => s.Item)
                    .Include(q => q.ProductionSCNAssySubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.AddStore)
                    .Include(q => q.IssueStore)
                    .FirstOrDefaultAsync(q => q.SCNId == scnId);

                return _mapper.Map<ProductionSCNAssyVM?>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetProductionSCNByScnIdAsync({scnId})");
                return null;
            }
        }

        public async Task<List<ProductionSCNAssySubVM>> GetProdSCNSubBySCNIdAsync(int scnId)
        {
            try
            {
                var subs = await _unitOfWork.ProductionSCNAssySubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.SCNId == scnId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ProductionSCNAssySubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching ProductionSCNSub items for SCNId: {scnId}");
                throw new InvalidOperationException("Failed to retrieve Production SCN sub-items. Please try again.");
            }
        }


        public async Task<int> GetPendingEnquiryCountAsync(int custId)
        {
            return await _unitOfWork.EnquirySaless
                .GetQueryable()
                .Where(e => e.CustId == custId && e.EnquiryTally == false)
                .CountAsync();
        }

        

        public async Task<IEnumerable<MfgQuoteVM>> GetAllQuoteAsync()
        {
            try
            {
                var quotes = await _unitOfWork.MfgQuotes.GetQueryable()
                    .Include(q => q.Customer)
                    .AsNoTracking()
                    .ToListAsync();

                var quoteIds = quotes.Select(q => q.QuoteId).ToList();

                var subItems = await _unitOfWork.MfgQuoteSubs.GetQueryable()
                    .Where(s => quoteIds.Contains(s.QuoteId))
                    .AsNoTracking()
                    .ToListAsync();

                var quoteVMs = _mapper.Map<IEnumerable<MfgQuoteVM>>(quotes);

                foreach (var quoteVM in quoteVMs)
                {
                    quoteVM.MfgQuoteSubVM = subItems
                        .Where(s => s.QuoteId == quoteVM.QuoteId)
                        .Select(s => _mapper.Map<MfgQuoteSubVM>(s))
                        .ToList();
                }

                return quoteVMs;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllQuoteAsync");
                return Enumerable.Empty<MfgQuoteVM>();
            }
        }


        public async Task<MfgQuote?> GetLastQuoteAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgQuotes.GetLatestAsync(
                    q => q.CustId == custId,
                    q => q.QuoteId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastQuoteAsync for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve last quotation. Please try again.");
            }
        }

        public async Task<string> GetSCNNumberAsync(string suffix)
        {
            try
            {
                var lastQuote = await _unitOfWork.ProductionSCNAssys
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.SCNNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastQuote != null)
                {
                    var parts = lastQuote.SCNNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Production Assy SCN number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Production SCN number.");
            }
        }



        public async Task<ProductionSCNAssyVM> UpsertproductionSCNAsync(ProductionSCNAssyVM prodAssyVM)
        {
            if (prodAssyVM == null)
                throw new ArgumentNullException(nameof(prodAssyVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionSCNAssy entity;

                if (prodAssyVM.SCNId == 0)
                {
                    entity = _mapper.Map<ProductionSCNAssy>(prodAssyVM);


                    // 🔹 Get last number with locking from repository
                    var NextNumber = await _unitOfWork.ProductionSCNAssys.GetLastSCNNoAsync(entity.Suffix);
                    entity.SCNNo = NextNumber;


                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.ProductionSCNAssySubs = prodAssyVM.ProductionSCNAssySubVMs.Select(s => _mapper.Map<ProductionSCNAssySub>(s)).ToList();

                    await _unitOfWork.ProductionSCNAssys.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var subVM in prodAssyVM.ProductionSCNAssySubVMs)
                    {
                        //if (subVM.RefEnqSubId > 0)
                        //    await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, 0, subVM.Qty ?? 0, "Quote Creation");
                    }

                    changes.AppendLine("Production SCN Created.");
                }
                else
                {
                    entity = await _unitOfWork.ProductionSCNAssys.GetQueryable()
                        .Include(q => q.ProductionSCNAssySubs)
                        .FirstOrDefaultAsync(q => q.SCNId == prodAssyVM.SCNId)
                        ?? throw new InvalidOperationException("production SCN not found.");

                    var parentChanges = GetPropertyChanges(entity, prodAssyVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(prodAssyVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, prodAssyVM.ProductionSCNAssySubVMs, changes);

                    changes.AppendLine("Quotation Updated.");
                }

                await _unitOfWork.SaveAsync();

               // await UpdateQuotationTallyStatusAsync(quoteVM.QuoteId);

                await transaction.CommitAsync();

                await LogChangesAsync(changes, prodAssyVM.SCNId == 0 ? "Production SCN Created" : "Production SCN Updated");

                var savedEntity = await _unitOfWork.ProductionSCNAssys.GetQueryable()
                    .Include(q => q.ProductionSCNAssySubs).ThenInclude(s => s.Item)
                    .Include(q => q.AddStore)
                    .Include(q => q.IssueStore)
                    .Include(q => q.ProductionSCNAssySubs).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.SCNId == entity.SCNId);

                return _mapper.Map<ProductionSCNAssyVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Production Assy SCN: {prodAssyVM.SCNNo}");
                throw new InvalidOperationException("Failed to save Production Assy SCN. Please try again.");
            }
        }

        private async Task HandleChildUpdatesAsync(ProductionSCNAssy existingProdScn, List<ProductionSCNAssySubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingProdScn.ProductionSCNAssySubs.Select(s => s.SCNSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.SCNSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingProdScn.ProductionSCNAssySubs.Where(s => !incomingSubIds.Contains(s.SCNSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - ScnScubId: {sub.SCNSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.ProductionSCNAssySubs.DeleteAsync(sub.SCNSubId);
                await _unitOfWork.SaveAsync();

                //if (sub.RefReturnId > 0)
                //    await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Quote Deletion");

            }

            // ADD or UPDATE children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.SCNSubId == 0)
                {
                    var newSub = _mapper.Map<ProductionSCNAssySub>(subVM);
                    newSub.SCNId = existingProdScn.SCNId;
                    await _unitOfWork.ProductionSCNAssySubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.AccQty}");

                    //if (subVM.RefEnqSubId > 0)
                    //    await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, 0, subVM.Qty ?? 0, "Quote Creation");
                }
                else
                {
                    var existingSub = existingProdScn.ProductionSCNAssySubs.FirstOrDefault(s => s.SCNSubId == subVM.SCNSubId);
                    if (existingSub != null)
                    {
                        //if (subVM.RefEnqSubId > 0)
                        //    await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, existingSub.Qty, subVM.Qty ?? 0, "Quote Update");

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        // CostCenter update helper
        private async Task UpdateCostCenterAsync(int? costCenterId, bool assign, StringBuilder changes)
        {
            if (!costCenterId.HasValue || costCenterId == 0) return;

            var cost = await _unitOfWork.CostCenters.GetAsync(costCenterId.Value);
            if (cost != null && cost.AssToQuote != assign)
            {
                cost.AssToQuote = assign;
                await _unitOfWork.CostCenters.UpdateAsync(cost);
                await _unitOfWork.SaveAsync();
                changes.AppendLine($"CostCenter Updated - ProjectNo {cost.ProjectNo}: AssToQuote set to '{assign}'");
            }
        }

        private async Task AdjustEnquiryBalanceAsync(int? refEnqSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refEnqSubId.HasValue || refEnqSubId == 0) return;

                var enqSub = await _unitOfWork.EnquirySalesSubs.GetAsync(refEnqSubId.Value);
                if (enqSub == null) return;

                if (oldQty > 0)
                    enqSub.BalQty += oldQty;

                if (newQty > enqSub.BalQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Enquiry BalQty.");

                if (newQty > 0)
                    enqSub.BalQty -= newQty;

                await _unitOfWork.EnquirySalesSubs.UpdateAsync(enqSub);
                await _unitOfWork.SaveAsync();

                var totalBalQty = await _unitOfWork.EnquirySalesSubs
                    .GetQueryable()
                    .Where(e => e.EnquiryId == enqSub.EnquiryId && enqSub.ItemCancel)
                    .SumAsync(e => e.BalQty);

                var Enquiry = await _unitOfWork.EnquirySaless.GetAsync(enqSub.EnquiryId);
                if (Enquiry != null)
                {
                    Enquiry.EnquiryTally = (totalBalQty == 0);
                    await _unitOfWork.EnquirySaless.UpdateAsync(Enquiry);
                    await _unitOfWork.SaveAsync();
                }
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustEnquiryBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustQuoteBalance] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to Adjust Enquiry Balance. Please contact support.");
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

        public async Task<int> GetReturnPendingCountAsync()
        {
            try
            {
                var count = await _unitOfWork.ProductionReturnAssys.GetQueryable()
                    .Where(x => x.ReturnTally == false)
                    .CountAsync();

                return count;
            }
            catch (Exception ex)
            {
                // optional: log or handle
                throw new Exception("Error fetching pending return count", ex);
            }
        }

        public async Task<bool> HasAnyPOTransactionMadeAsync(int quoteId)
        {
            try
            {
                var quoteSubIds = await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .Where(s => s.QuoteId == quoteId)
                    .Select(s => s.QuoteSubId)
                    .ToListAsync();

                if (!quoteSubIds.Any())
                    return false;

                return await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefQuoteSubId.HasValue && quoteSubIds.Contains(qs.RefQuoteSubId.Value));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyPOTransactionMadeAsync for QuoteId: {quoteId}");
                throw;
            }
        }

        public async Task<bool> HasAnyItemOrQuoteCancelAsync(int quoteId)
        {
            try
            {
                var isQuoteCancelled = await _unitOfWork.MfgQuotes
                    .AnyAsync(q => q.QuoteId == quoteId && q.IsCancel == true);

                var isItemCancelled = await _unitOfWork.MfgQuoteSubs
                    .AnyAsync(i => i.QuoteId == quoteId && i.ItemCancel == true);

                return isQuoteCancelled || isItemCancelled;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyItemOrQuoteCancelAsync for QuoteId: {quoteId}");
                throw;
            }
        }


        public async Task DeleteAndResequenceAsync(ProductionSCNAssySubVM subitem, ProductionSCNAssyVM prodScn)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.SCNSubId > 0)
                {
                    var entity = await _unitOfWork.ProductionSCNAssySubs.GetAsync(subitem.SCNSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    //if (entity.RefEnqSubId > 0)
                    //{
                    //    await AdjustEnquiryBalanceAsync(subitem.RefEnqSubId, entity.Qty, 0, "Quote Deletion");
                    //}

                    await _unitOfWork.ProductionSCNAssySubs.DeleteAsync(entity.SCNSubId);
                    await _unitOfWork.SaveAsync();

                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Production SCN",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"SCN No: {prodScn?.SCNNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    prodScn.ProductionSCNAssySubVMs.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.ProductionSCNAssySubs
                    .GetQueryable()
                    .Where(x => x.SCNId == prodScn.SCNId)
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
        public async Task<bool> DeleteQuotationByQuoteIdAsync(int QuoteId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Get the quotation with its sub-items
                var quotation = await _unitOfWork.MfgQuotes
                    .GetQueryable()
                    .Include(e => e.MfgQuoteSub)
                    .FirstOrDefaultAsync(e => e.QuoteId == QuoteId);

                if (quotation == null)
                {
                    // Quotation not found
                    return false;
                }

                var changes = new StringBuilder();

                foreach (var sub in quotation.MfgQuoteSub)
                {
                    if (sub.RefEnqSubId > 0)
                    {
                        await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Quote Deletion");
                    }
                    else
                    {
                        await UpdateCostCenterAsync(sub.CostId, false, changes);
                    }
                }

                // Delete the quotation
                var deleted = await _unitOfWork.MfgQuotes.DeleteAsync(QuoteId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Log the user action
                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Quotation List",
                    action: $"Deleted Quotation: {quotation.QuoteNo}",
                    additionalInfo: $"Quotation Id: {quotation.QuoteId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Quotation: {QuoteId}");
                throw;
            }
        }
       
        public async Task<List<Dictionary<string, object>>> GetProductionAssyReturnDetails()
        {
            try
            {
                var result = await (from e in _unitOfWork.ProductionReturnAssys.GetQueryable()
                                    join es in _unitOfWork.ProductionReturnAssySubs.GetQueryable()
                                        on e.ReturnId equals es.ReturnId
                                    where !e.ReturnTally && es.BalQty > 0
                                    select new
                                    {
                                        es.ReturnSubId,
                                        e.ReturnNo,
                                        e.ReturnDate,
                                        es.ItemId,
                                        es.Item.ItemCode,
                                        es.Item.ItemName,
                                        es.Item.MeasureUnit,
                                        es.QtyReturned,
                                        es.BalQty,
                                        CostCenterId = es.CostId == 0 ? (int?)null : es.CostId,
                                        es.CostCenter.ProjectNo
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["RefReturnSubId"] = r.ReturnSubId,
                    ["ReturnNo"] = r.ReturnNo,
                    ["ReturnDate"] = r.ReturnDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["MeasureUnit"] = r.MeasureUnit ?? string.Empty,
                    ["Qty"] = r.QtyReturned,
                    ["BalQty"] = r.BalQty,
                    ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production Assy Return details");
                throw new InvalidOperationException("Failed to retrieve Production return details. Please try again.");
            }
        }
        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int custId)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                  join q in _unitOfWork.MfgQuotes.GetQueryable() on qs.QuoteId equals q.QuoteId
                                  where qs.ItemId == itemId && q.CustId == custId
                                  orderby q.QuoteId descending
                                  select qs.UnitPrice)
                                 .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.QuoteSubId descending
                                      select qs.UnitPrice)
                                     .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.CustomerId == custId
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
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for CustId: {custId}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }
        public async Task<string> GetPrefixFromDb()
        {
            try
            {
                var prefix = await _unitOfWork.MfgQuotes.GetQueryable()
                            .AsNoTracking()
                            .OrderByDescending(q => q.QuoteId)
                            .Select(q => q.Prefix)
                            .FirstOrDefaultAsync();

                return prefix ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in GetPrefixFromDb()");
                return string.Empty;
            }
        }
        
        public async Task<decimal> GetProdReturnItemBalQtyFromReturnSubId(int returnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionReturnAssySubs.GetQueryable()
                    .Where(e => e.ReturnSubId == returnSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for Production ReturnSubId: {returnSubId}");
                throw new InvalidOperationException("Failed to retrieve Production Return balance quantity.");
            }
        }
        public async Task<ProductionSCNAssySubVM?> GetProdScnSubItemDetailByScnSubIdAsync(int scnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionSCNAssySubs
                    .GetQueryable()
                    .Where(q => q.SCNSubId == scnSubId)
                    .Select(q => new ProductionSCNAssySubVM
                    {
                        AccQty = q.AccQty,
                        RejQty = q.RejQty,
                        RewQty = q.RewQty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production SCN sub item detail for SCNSubId: {scnSubId}");
                throw new InvalidOperationException("Failed to retrieve Production SCN sub-item details.");
            }
        }
        public async Task<List<MfgQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId)
        {
            return await _unitOfWork.MfgQuoteSubs
                .GetQueryable()
                .Where(s => s.QuoteId == quoteId)
                .GroupBy(s => new { s.RefEnqNo, s.RefEnqDate })
                .Select(g => new MfgQuoteSubVM
                {
                    RefEnqNo = g.Key.RefEnqNo,
                    RefEnqDate = g.Key.RefEnqDate
                })
                .ToListAsync();
        }

        public async Task UpdateItemCancelAndAddorRevertAsync(MfgQuoteSubVM subItem, int quoteId)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var subEntity = await _unitOfWork.MfgQuoteSubs.GetQueryable().Where
                                (x => x.QuoteSubId == subItem.QuoteSubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with QuoteSubId {subItem.QuoteSubId} not found.");

                if (!subItem.ItemCancel)
                {
                    await ValidateEnquiryBalanceBeforeRevertAsync(subEntity);
                }

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.ItemCancelReason = subItem.ItemCancelReason;
                await _unitOfWork.MfgQuoteSubs.UpdateAsync(subEntity);
                await _unitOfWork.SaveAsync();

                if (subItem.ItemCancel)
                {
                    await AdjustEnquiryBalanceAsync(
                        subEntity.RefEnqSubId,
                        subEntity.Qty,
                        0,
                        $"Quotation Item Cancel - {subItem.ItemCode}"
                    );
                }
                else
                {
                    await AdjustEnquiryBalanceAsync(
                        subEntity.RefEnqSubId,
                        0,
                        subEntity.Qty,
                        $"Quotation Item Revert Cancel - {subItem.ItemCode}"
                    );
                }

                await UpdateQuotationTallyStatusAsync(quoteId);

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



        public async Task UpdateQuotationTallyStatusAsync(int quoteId)
        {
            try
            {
                decimal totalBalQty = await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .Where(x => x.QuoteId == quoteId && !x.ItemCancel)
                    .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                var quotation = await _unitOfWork.MfgQuotes.GetAsync(quoteId);
                if (quotation == null)
                    return;

                quotation.QuotationTally = (totalBalQty == 0);

                await _unitOfWork.MfgQuotes.UpdateAsync(quotation);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[UpdateQuotationTallyStatusAsync] Error updating QuoteId {quoteId}");
                throw new InvalidOperationException("Failed to update Quotation Tally status. Please contact support.");
            }
        }

        public async Task UpdatedCancelStatusAndAddOrRevertQty(MfgQuoteVM quoteVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var existingQuote = await _unitOfWork.MfgQuotes.GetAsync(quoteVM.QuoteId);
                if (existingQuote == null)
                    throw new InvalidOperationException("Manufacturing Quotation not found.");

                var subs = await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .Where(s => s.QuoteId == quoteVM.QuoteId)
                    .ToListAsync();

                if (!quoteVM.IsCancel)
                {
                    foreach (var sub in subs)
                    {
                        await ValidateEnquiryBalanceBeforeRevertAsync(sub);
                    }
                }

                existingQuote.IsCancel = quoteVM.IsCancel;
                existingQuote.CancelReason = quoteVM.CancelReason;
                await _unitOfWork.MfgQuotes.UpdateAsync(existingQuote);
                await _unitOfWork.SaveAsync();

                foreach (var sub in subs)
                {
                    if (existingQuote.IsCancel)
                    {
                        if (sub.RefEnqSubId.GetValueOrDefault() > 0)
                        {
                            await AdjustEnquiryBalanceAsync(
                                sub.RefEnqSubId.Value,
                                sub.Qty,
                                0,
                                $"Manufacturing Quotation Cancelled - {existingQuote.QuoteNo}"
                            );
                        }
                    }
                    else
                    {
                        if (sub.RefEnqSubId.GetValueOrDefault() > 0)
                        {
                            await AdjustEnquiryBalanceAsync(
                                sub.RefEnqSubId.Value,
                                0,
                                sub.Qty,
                                $"Manufacturing Quotation Reverted - {existingQuote.QuoteNo}"
                            );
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

        private async Task ValidateEnquiryBalanceBeforeRevertAsync(MfgQuoteSub sub)
        {
            if (sub.RefEnqSubId.GetValueOrDefault() <= 0)
                return;

            var entity = await _unitOfWork.EnquirySalesSubs.GetAsync(sub.RefEnqSubId.Value);
            if (entity == null)
                throw new InvalidOperationException($"enquiry not found for RefEnqSubId: {sub.RefEnqSubId}");

            if (entity.BalQty < sub.Qty)
            {
                throw new InvalidOperationException(
                    $"Cannot revert because Enquiry balance ({entity.BalQty}) is less than required quantity ({sub.Qty})."
                );
            }
        }

    }
}
