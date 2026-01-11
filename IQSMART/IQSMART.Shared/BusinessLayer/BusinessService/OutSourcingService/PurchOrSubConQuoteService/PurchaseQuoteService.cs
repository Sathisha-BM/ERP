using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPurchaseService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Data.OutSourcing.PurchasePo;
using IQSMART.Shared.Data.PurchaseAndSubcontract.Purchase_Quote;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchPoVM;
using IQSMART.Shared.ViewModels.PurchAndSubConViewModel.Purch_QuotationVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.PurchaseService
{
    public class PurchaseQuoteService : IPurchaseQuoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public PurchaseQuoteService(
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


        // 🔹 Vendors
        public async Task<List<VendorVM>> GetVendorAsync(int? VendorCode = null)
        {
            if (VendorCode.HasValue && VendorCode.Value > 0)
            {
                var vendor = await _commonService.GetVendorByVenerCodeAsync(VendorCode.Value);
                return vendor != null ? new List<VendorVM> { vendor } : new List<VendorVM>();
            }
            return await _commonService.GetAllActiveVendorsAsync();
        }

        public async Task<IEnumerable<VendorVM>> SearchVendorAsync(string searchText)
        {
            return await _commonService.SearchVendorsAsync(searchText);
        }

        public async Task<VendorVM?> GetVendorByIdAsync(int vendorCode)
            => await _commonService.GetVendorByVenerCodeAsync(vendorCode);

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
        public async Task<List<VendorContact>> GetVenorContactPersonsAsync(int VenoderCode)
           => await _commonService.GetContactPersonsVendorAsync(VenoderCode);

        // 🔹 Consignee addresses
        public async Task<List<VendorInDirect>> GetConsigneeAddressesAsync(int VenoderCode)
            => await _commonService.GetConsigneeAddressesVendorAsync(VenoderCode);


        // CostCeneter
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        // 🔹 Item Attachment details
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
           => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        // 🔹 MyCompanyDetails
        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();

        // 🔹 Quotation operations

        public async Task<int> GetPendingEnquiryCountAsync(int vendorCode)
        {
            return await (
                            from ev in _unitOfWork.EnquiryPurchaseVendors.GetQueryable()
                            join e in _unitOfWork.EnquiryPurchases.GetQueryable()
                                on ev.EnquiryId equals e.EnquiryId
                            where ev.VendorCode == vendorCode
                                  && e.EnquiryTally == false
                                  && (ev.EnquiryShortClose == false || ev.EnquiryShortClose == null)
                            select ev
                        ).CountAsync();
        }

        public async Task<PurchaseQuoteVM> GetQuotationByQuoteIdAsync(int quoteId)
        {
            try
            {
                var entity = await _unitOfWork.PurchaseQuotes.GetQueryable()
                    .Include(q => q.PurchaseQuoteSub)
                    .Include(q => q.PurchaseQuoteSub).ThenInclude(s => s.Item)
                    .Include(q => q.PurchaseQuoteSub).ThenInclude(s => s.CostCenter)
                    .Include(q => q.Vendor).ThenInclude(c => c.VendorInDirects)
                    .Include(q => q.Currency)
                    .FirstOrDefaultAsync(q => q.QuoteId == quoteId);

                return _mapper.Map<PurchaseQuoteVM>(entity);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetQuotationAsync({quoteId})");
                return null;
            }
        }
        public async Task<PurchaseQuote?> GetLastQuoteAsync(int VendorCode)
        {
            try
            {
                return await _unitOfWork.PurchaseQuotes.GetLatestAsync(
                    q => q.VendorCode == VendorCode,
                    q => q.QuoteId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastQuoteAsync for VendorCode: {VendorCode}");
                throw new InvalidOperationException("Failed to retrieve last purchase quotation. Please try again.");
            }
        }
        public async Task<IEnumerable<PurchaseQuoteVM>> GetAllQuoteAsync()
        {
            try
            {
                var entities = await _unitOfWork.PurchaseQuotes.GetAllWithIncludeAsync(q => true,
                    q => q.Vendor, q => q.PurchaseQuoteSub);
              
                var vmList = _mapper.Map<IEnumerable<PurchaseQuoteVM>>(entities);

                foreach (var vm in vmList)
                {
                    var pendingExists = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .AnyAsync(s => s.QuoteId == vm.QuoteId && ( s.ItemStatus.Contains("PO")));

                    vm.ItemStatus = pendingExists ? "Completed" : "Pending";

                }

                return vmList;  // ✔ IEnumerable
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllQuoteAsync");
                return Enumerable.Empty<PurchaseQuoteVM>();
            }
        }

        public async Task<bool> IsDuplicateQuoteAsync(string quoteNo, string suffix, int VendorCode, int? quotId = null)
        {
            try
            {
                return await _unitOfWork.PurchaseQuotes
                    .AnyAsync(e =>
                        e.QuoteNo == quoteNo && e.Suffix == suffix &&
                        (!quotId.HasValue || e.QuoteId != quotId) &&
                        (e.VendorCode == VendorCode));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to check duplicate Quotation No '{quoteNo}'");
                throw;
            }
        }
        public async Task<PurchaseQuoteVM> UpsertQuoteAsync(PurchaseQuoteVM quoteVM,string topic)
        {
            if (quoteVM == null)
                throw new ArgumentNullException(nameof(quoteVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                PurchaseQuote entity;

                if (quoteVM.QuoteId == 0)
                {
                    entity = _mapper.Map<PurchaseQuote>(quoteVM);

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.PurchaseQuoteSub = quoteVM.PurchaseQuoteSubVM.Select(s => _mapper.Map<PurchaseQuoteSub>(s)).ToList();

                    await _unitOfWork.PurchaseQuotes.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var subVM in quoteVM.PurchaseQuoteSubVM)
                    {
                        if (subVM.RefEnqSubId > 0)
                        {
                            await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, 0, subVM.Qty ?? 0, "Quote Creation" , quoteVM.VendorCode, topic);
                        }
                        else
                        {
                            await UpdateCostCenterAsync(subVM.CostId, true, changes);
                        }

                    }

                    changes.AppendLine("Quotation Created.");
                }
                else
                {
                    entity = await _unitOfWork.PurchaseQuotes.GetQueryable()
                        .Include(q => q.PurchaseQuoteSub)
                        .FirstOrDefaultAsync(q => q.QuoteId == quoteVM.QuoteId)
                        ?? throw new InvalidOperationException("Quotation not found.");

                    var parentChanges = GetPropertyChanges(entity, quoteVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(quoteVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, quoteVM.PurchaseQuoteSubVM, changes, quoteVM.VendorCode, topic);

                    var sums = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(x => x.QuoteId == entity.QuoteId)
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        TotalBalQty = g.Sum(s => s.BalQty)
                    })
                    .FirstOrDefaultAsync();

                    entity.QuotationTally = sums == null && sums.TotalBalQty == 0;


                    changes.AppendLine("Quotation Updated.");
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, quoteVM.QuoteId == 0 ? "Quotation Created" : "Quotation Updated");

                var savedEntity = await _unitOfWork.PurchaseQuotes.GetQueryable()
                    .Include(q => q.PurchaseQuoteSub).ThenInclude(s => s.Item)
                    .Include(q => q.Vendor)
                    .Include(q => q.Currency)
                    .Include(q => q.PurchaseQuoteSub).ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.QuoteId == entity.QuoteId);

                return _mapper.Map<PurchaseQuoteVM>(savedEntity!);
                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert quotation: {quoteVM.QuoteNo}");
                throw new InvalidOperationException("Failed to save quotation. Please try again.");
            }
        }
        private async Task HandleChildUpdatesAsync(PurchaseQuote existingQuote, List<PurchaseQuoteSubVM> incomingSubVMs, StringBuilder changes,int VendorCode,string topic)
        {
            try
            {
                var existingSubIds = existingQuote.PurchaseQuoteSub.Select(s => s.QuoteSubId).ToHashSet();
                var incomingSubIds = incomingSubVMs.Select(s => s.QuoteSubId).ToHashSet();

                // DELETE removed children
                foreach (var sub in existingQuote.PurchaseQuoteSub.Where(s => !incomingSubIds.Contains(s.QuoteSubId)).ToList())
                {
                    changes.AppendLine($"Child Deleted - QuoteSubId: {sub.QuoteSubId}, Item: {sub.Item?.ItemCode}");
                    await _unitOfWork.PurchaseQuotesSubs.DeleteAsync(sub.QuoteSubId);
                    await _unitOfWork.SaveAsync();

                    if (sub.RefEnqSubId > 0)
                        await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Quote Deletion", VendorCode, topic);
                    
                    else
                        await UpdateCostCenterAsync(sub.CostId, false, changes);
                }

                // ADD or UPDATE children
                foreach (var subVM in incomingSubVMs)
                {
                    if (subVM.QuoteSubId == 0)
                    {
                        var newSub = _mapper.Map<PurchaseQuoteSub>(subVM);
                        newSub.QuoteId = existingQuote.QuoteId;
                        await _unitOfWork.PurchaseQuotesSubs.CreateAsync(newSub);
                        await _unitOfWork.SaveAsync();

                        changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");

                        if (subVM.RefEnqSubId > 0)
                        {
                            await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, 0, subVM.Qty ?? 0, "Quote Creation", VendorCode, topic);
                        }
                        else
                        {
                            await UpdateCostCenterAsync(subVM.CostId, true, changes);
                        }

                    }
                    else
                    {
                        var existingSub = existingQuote.PurchaseQuoteSub.FirstOrDefault(s => s.QuoteSubId == subVM.QuoteSubId);
                        if (existingSub != null)
                        {
                            
                            if ((existingSub.CostId != subVM.CostId) && (existingSub.RefEnqSubId == null || existingSub.RefEnqSubId == 0))
                                await UpdateCostCenterAsync(existingSub.CostId, false, changes);

                           
                            if (subVM.RefEnqSubId > 0)
                                await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, existingSub.Qty, subVM.Qty ?? 0, "Quote Update", VendorCode, topic);
                           
                            if ((subVM.CostId > 0) && (subVM.RefEnqSubId == null || subVM.RefEnqSubId == 0))
                                await UpdateCostCenterAsync(subVM.CostId, true, changes);

                            var subChanges = GetPropertyChanges(existingSub, subVM);
                            if (!string.IsNullOrEmpty(subChanges))
                                changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                            _mapper.Map(subVM, existingSub);
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, $"Failed to upsert quotation:HandleChildUpdatesAsync ");
                throw new InvalidOperationException("Failed to save quotation. Please try again.");
            }
        }

        // CostCenter update helper
        private async Task UpdateCostCenterAsync(int? costCenterId, bool assign, StringBuilder changes)
        {
            if (!costCenterId.HasValue || costCenterId == 0) return;

            var cost = await _unitOfWork.CostCenters.GetAsync(costCenterId.Value);
            if (cost != null && cost.AssToEnq != assign)
            {
                cost.AssToEnq = assign;
                await _unitOfWork.CostCenters.UpdateAsync(cost);
                await _unitOfWork.SaveAsync();
                changes.AppendLine($"CostCenter Updated - ProjectNo {cost.ProjectNo}: AssToEnq set to '{assign}'");
            }
        }

        private async Task AdjustEnquiryBalanceAsync(int? refEnqSubId, decimal oldQty, decimal newQty, string context ,int VendorCode,string Topic)
        {
            try
            {
                if (!refEnqSubId.HasValue || refEnqSubId == 0) return;

                var enqSub = await _unitOfWork.EnquiryPurchaseSubs.GetAsync(refEnqSubId.Value);
                if (enqSub == null) return;

                int vendorCount = await _unitOfWork.EnquiryPurchaseVendors
                                  .GetQueryable()
                                  .CountAsync(x => x.EnquiryId == enqSub.EnquiryId);
                
                    var enquiryVendor = await _unitOfWork.EnquiryPurchaseVendors
                            .GetQueryable()
                            .FirstOrDefaultAsync(x => x.EnquiryId == enqSub.EnquiryId && x.VendorCode == VendorCode);
                    if (enquiryVendor != null)
                    { 
                   
                        var enqSubvendList = await _unitOfWork.EnquiryPurchaseVendorSubs
                            .GetQueryable()
                            .Where(x => x.EnquirySubId == refEnqSubId.Value && x.VendorCode == VendorCode)
                            .ToListAsync();

                        if (enqSubvendList == null || !enqSubvendList.Any())
                            return;

                        foreach (var enqSubvend in enqSubvendList)
                        {
                            if (oldQty > 0)
                                enqSubvend.BalQty += oldQty;

                           
                            if (newQty > enqSubvend.BalQty)
                                throw new InvalidOperationException($"{context}: Qty cannot exceed Enquiry BalQty.");

                            
                            if (newQty > 0)
                                enqSubvend.BalQty -= newQty;

                            if (enqSubvend.BalQty <= 0)
                            {
                                enqSubvend.ItemStatus = "Quote";
                            }
                            else
                            {
                                enqSubvend.ItemStatus = "Partial";
                            }
                            await _unitOfWork.EnquiryPurchaseVendorSubs.UpdateAsync(enqSubvend);
                           await _unitOfWork.SaveAsync();
                         }

                        await _unitOfWork.SaveAsync();
                    }

                var totalBalQty = await _unitOfWork.EnquiryPurchaseVendorSubs
                    .GetQueryable()
                    .Where(e => e.EnquiryId == enqSub.EnquiryId)
                    .SumAsync(e => e.BalQty);

                var Enquiry = await _unitOfWork.EnquiryPurchases.GetAsync(enqSub.EnquiryId);
                if (Enquiry != null)
                {
                    Enquiry.EnquiryTally = (totalBalQty == 0);
                    await _unitOfWork.EnquiryPurchases.UpdateAsync(Enquiry);
                    await _unitOfWork.SaveAsync();

                    if (enquiryVendor != null && totalBalQty == 0)
                    {
                        enquiryVendor.Status = "Sent";
                        _unitOfWork.EnquiryPurchaseVendors.UpdateAsync(enquiryVendor);
                        await _unitOfWork.SaveAsync();
                    }
                    else
                    {
                        enquiryVendor.Status = "Assigned";
                        _unitOfWork.EnquiryPurchaseVendors.UpdateAsync(enquiryVendor);
                        await _unitOfWork.SaveAsync();
                    }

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
        public async Task DeleteAndResequenceAsync(PurchaseQuoteSubVM subitem, PurchaseQuoteVM quote)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.QuoteSubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.PurchaseQuotesSubs.GetAsync(subitem.QuoteSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    if (entity.RefEnqSubId > 0)
                    {
                        await AdjustEnquiryBalanceAsync(subitem.RefEnqSubId, entity.Qty, 0, "Quote Deletion", quote.VendorCode,"");
                    }
                    else
                    {
                        await UpdateCostCenterAsync(subitem.CostId, false, changes);
                    }

                    // Delete from DB
                    await _unitOfWork.PurchaseQuotesSubs.DeleteAsync(entity.QuoteSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Purchase Quote",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Quotation No: {quote?.QuoteNo}"
                    );
                }
                else
                {
                    // Not yet persisted → just remove from VM
                    quote.PurchaseQuoteSubVM.Remove(subitem);
                    return;
                }

                // Resequence persisted subitems
                var remaining = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(x => x.QuoteId == quote.QuoteId)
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
                var quotation = await _unitOfWork.PurchaseQuotes
                    .GetQueryable()
                    .Include(e => e.PurchaseQuoteSub)
                    .FirstOrDefaultAsync(e => e.QuoteId == QuoteId);

                if (quotation == null)
                {
                    // Quotation not found
                    return false;
                }

                var changes = new StringBuilder();

                foreach (var sub in quotation.PurchaseQuoteSub)
                {
                    if (sub.RefEnqSubId > 0)
                    {
                        await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Quote Deletion", quotation.VendorCode??0,"");

                    }
                    else
                    {
                        await UpdateCostCenterAsync(sub.CostId, false, changes);
                    }
                }

                // Delete the quotation
                var deleted = await _unitOfWork.PurchaseQuotes.DeleteAsync(QuoteId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Log the user action
                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Purchase Quotation List",
                    action: $"Deleted purchase Quotation: {quotation.QuoteNo}",
                    additionalInfo: $"Quotation Id: {quotation.QuoteId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Purchase Quotation: {QuoteId}");
                throw;
            }
        }
        public async Task<List<PurchaseQuoteSubVM>> GetQuoteSubByQuoteIdAsync(int quoteId)
        {
            try
            {
                var subs = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.QuoteId == quoteId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<PurchaseQuoteSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching QuoteSub items for QuoteId: {quoteId}");
                throw new InvalidOperationException("Failed to retrieve quote sub-items. Please try again.");
            }
        }
        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByVendorCode(int VendorCode)
        {
            try
            {
                                        var result = await (
                            from evs in _unitOfWork.EnquiryPurchaseVendorSubs.GetQueryable()
                            join es in _unitOfWork.EnquiryPurchaseSubs.GetQueryable()
                                on evs.EnquirySubId equals es.EnquirySubId
                            join e in _unitOfWork.EnquiryPurchases.GetQueryable()
                                on es.EnquiryId equals e.EnquiryId
                            where evs.VendorCode == VendorCode
                                  && !e.EnquiryTally
                                  && !e.Cancel
                                  && (evs.ItemStatus != "PO" && evs.ItemStatus != "ShortClose" && evs.ItemStatus != "Quote")
                                  && evs.BalQty > 0
                            select new
                            {
                                es.EnquirySubId,
                                e.EnquiryNo,
                                e.EnquiryDate,
                                es.ItemId,
                                ItemCode = es.Item.ItemCode,
                                ItemName = es.Item.ItemName,
                                MeasureUnit = es.Item.MeasureUnit,
                                es.Qty,
                                evs.BalQty,
                                es.UnitPrice,
                                es.CostCenterId,
                                ProjectNo = es.CostCenter.ProjectNo
                            }
                        ).ToListAsync();

                // ✅ Convert to dictionary list
                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["RefEnqSubId"] = r.EnquirySubId,
                    ["EnquiryNo"] = r.EnquiryNo,
                    ["EnquiryDate"] = r.EnquiryDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = r.UnitPrice,
                    ["CostCenterId"] = r.CostCenterId == 0 ? (int?)null : r.CostCenterId,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty
                }).ToList();


            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching purchase enquiry details in Purchase Quoatation for VendorCode: {VendorCode}");
                throw new InvalidOperationException("Failed to retrieve purchase enquiry details. Please try again.");
            }
        }
        public async Task<Dictionary<int, decimal>> GetBulkLastUnitPricesAsync(List<int> itemIds, int VendorCode)
        {
            var result = new Dictionary<int, decimal>();

            try
            {
                foreach (var itemId in itemIds.Distinct())
                {
                    decimal rate = 0;

                    rate = await (from qs in _unitOfWork.PurchaseQuotesSubs.GetQueryable()
                                  join q in _unitOfWork.PurchaseQuotes.GetQueryable() on qs.QuoteId equals q.QuoteId
                                  where qs.ItemId == itemId && q.VendorCode == VendorCode
                                  orderby q.QuoteId descending
                                  select qs.UnitPrice)
                                 .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.PurchaseQuotesSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.QuoteSubId descending
                                      select qs.UnitPrice)
                                     .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.CustomerId == VendorCode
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
                await _logs.LogDeveloperError(ex, $"Error fetching bulk last unit prices for Vendor: {VendorCode}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }
        public async Task<string> GetQuotationNumberAsync(string suffix)
        {
            try
            {
                var lastQuote = await _unitOfWork.PurchaseQuotes
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.QuoteNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastQuote != null)
                {
                    var parts = lastQuote.QuoteNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating purchase quotation number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate purchase quotation number.");
            }
        }
        public async Task<decimal> GetEnquiryItemBalQtyFromEnqSubId(int enqSubId,int vendorCode)
        {
            try
            {

                return await _unitOfWork.EnquiryPurchaseVendorSubs.GetQueryable()
               .Where(e => e.EnquirySubId == enqSubId && e.VendorCode == vendorCode)
               .Select(e => e.BalQty)
               .FirstOrDefaultAsync() ?? 0;

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for EnqSubId: {enqSubId}");
                throw new InvalidOperationException("Failed to retrieve enquiry balance quantity.");
            }
        }
        public async Task<PurchaseQuoteSubVM?> GetQuoteSubItemDetailByQuoteSubIdAsync(int quoteSubId)
        {
            try
            {
                return await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(q => q.QuoteSubId == quoteSubId)
                    .Select(q => new PurchaseQuoteSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching quote sub item detail for QuoteSubId: {quoteSubId}");
                throw new InvalidOperationException("Failed to retrieve quote sub-item details.");
            }
        }
        public async Task<List<PurchaseQuoteSubVM>> GetDistinctRefEnquiriesByQuoteIdAsync(int quoteId)
        {
            return await _unitOfWork.PurchaseQuotesSubs
                .GetQueryable()
                .Where(s => s.QuoteId == quoteId)
                .GroupBy(s => new { s.RefEnqNo, s.RefEnqDate })
                .Select(g => new PurchaseQuoteSubVM
                {
                    RefEnqNo = g.Key.RefEnqNo,
                    RefEnqDate = g.Key.RefEnqDate
                })
                .ToListAsync();
        }
        public async Task<(bool CanDelete, string Message)> CanDeletePurchaseQuote(int QuoteId)
        {
            try
            {
                var PurchaseQuoteSubIds = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(s => s.QuoteId == QuoteId)
                    .Select(s => s.QuoteSubId)
                    .ToListAsync();

                if (!PurchaseQuoteSubIds.Any())
                    return (true, "Purchase Enquiry can be safely deleted.");

                var PoSubs = await _unitOfWork.PurchPoSubs.GetQueryable()
                            .Where(p => p.RefQuoteSubId.HasValue && PurchaseQuoteSubIds.Contains(p.RefQuoteSubId.Value))
                           .ToListAsync();

                if (PoSubs.Any())
                {
                    return (false, "Purchase Order already created. You cannot delete this quotation.");
                }

                var sums = await (from sub in _unitOfWork.PurchaseQuotesSubs.GetQueryable()
                                  join enq in _unitOfWork.PurchaseQuotes.GetQueryable()
                                      on sub.QuoteId equals enq.QuoteId
                                  where enq.QuoteId == QuoteId
                                  group sub by 1 into g
                                  select new
                                  {
                                      TotalQty = g.Sum(s => s.Qty),
                                      TotalBalQty = g.Sum(s => s.BalQty)
                                  })
                   .FirstOrDefaultAsync();


                bool hasPurchPo = sums != null && sums.TotalQty == sums.TotalBalQty;
                if (!hasPurchPo)
                    return (false, "Cannot delete this Purchase Quote  as a some transaction Made.");

                
                var Quote = await _unitOfWork.PurchaseQuotes
                              .GetQueryable()
                              .Where(e => e.QuoteId == QuoteId)
                              .Select(e => new
                              {
                                  e.QuoteId,
                                  e.IsCancel, // Assuming "IsCancelled" or "Cancel" flag exists on main Enquiry
                                  SubItems = e.PurchaseQuoteSub.Select(s => new
                                  {
                                      s.QuoteSubId,
                                      s.ItemCancel // Assuming cancel flag exists on sub-items too
                                  }).ToList()
                              })
                              .FirstOrDefaultAsync();

            
                if (Quote == null)
                    return (false, "Quotation not found.");

                if (Quote.IsCancel)
                    return (false, "Main Quotation is already cancelled and cannot be deleted.");

                if (Quote.SubItems.Any(s => s.ItemCancel))
                    return (false, "Some Quotation items are cancelled and cannot be deleted.");

                bool QuoteShortClose = await _unitOfWork.PurchaseQuotes.GetQueryable()
                   .Where(qs => qs.QuoteId == QuoteId)
                   .Select(q => q.QuoteShortClose)
                   .FirstOrDefaultAsync();

                if (QuoteShortClose)
                    return (false, "Purchase quotation is short closed. You cannot delete it.");

                if (Quote.SubItems.Any())
                    return (true, "Purchase Quotation can be safely deleted (no sub-items).");


                 return (true, "Purchase Quote can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeletePurchaseQuote for QuoteId: {QuoteId}");
                throw new Exception("Error checking PurchaseQuote delete eligibility", ex);
            }
        }

        public async Task<(bool CanDelete, string Message)> CanRemoveQuoteAsync(int QuoteId, int QuoteSubId)
        {
            try
            {
                var QuoteSubIds = await _unitOfWork.PurchaseQuotes
                                     .GetQueryable()
                                     .Where(s => s.QuoteId == QuoteId)
                                     .SelectMany(s => s.PurchaseQuoteSub.Select(sub => sub.QuoteSubId))
                                     .ToListAsync();

                if (!QuoteSubIds.Any())
                    return (true, "Purchase Quotation can be safely deleted.");


                bool Quotation = await _unitOfWork.PurchPoSubs
                    .GetQueryable()
                    .AnyAsync(qs => QuoteSubIds.Contains(qs.RefQuoteSubId.Value));

                if (Quotation)
                    return (false, "Cannot delete this Quotation  as a some transaction Made.");

                var sums = await (
                                 from sub in _unitOfWork.PurchaseQuotesSubs.GetQueryable()
                                 where sub.QuoteSubId == QuoteSubId
                                 group sub by 1 into g
                                 select new
                                 {
                                     TotalQty = g.Sum(s => (decimal?)s.Qty) ?? 0,
                                     TotalBalQty = g.Sum(s => (decimal?)s.BalQty) ?? 0
                                 }
                             ).FirstOrDefaultAsync();

                bool hasPurchPo = sums != null && sums.TotalQty == sums.TotalBalQty;

                if (!hasPurchPo)
                    return (false, "Cannot delete this Quotation as some transactions have been made.");

                var Quote = await _unitOfWork.PurchaseQuotes
                               .GetQueryable()
                               .Where(e => e.QuoteId == QuoteId)
                               .Select(e => new
                               {
                                   e.QuoteId,
                                   e.IsCancel,
                                   e.QuoteShortClose,
                                   SubItems = e.PurchaseQuoteSub.Select(s => new
                                   {
                                       s.QuoteSubId,
                                       s.ItemCancel
                                   }).ToList()
                               })
                               .FirstOrDefaultAsync();


                if (Quote == null)
                    return (false, "Quotation not found.");


                if (Quote.IsCancel || Quote.QuoteShortClose)
                    return (false, "Main Quotation is already cancelled Or Short Close and cannot be deleted.");

                if (Quote.SubItems.Any(s => s.ItemCancel))
                    return (false, "Some Quotation items are cancelled and cannot be deleted.");


                if (Quote.SubItems.Any())
                    return (true, "Purchase Quotation can be safely deleted (no sub-items).");


                return (true, "Quotation can be safely deleted.");

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteEnquiryAsync for Quoteid: {QuoteId}");
                throw new Exception("Error checking Purchase Quotation delete eligibility", ex);
            }
        }
        public async Task UpdateItemCancelAndAddorRevertAsync(PurchaseQuoteSubVM subItem, int QuoteId, int VendorCode)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var subEntity = await _unitOfWork.PurchaseQuotesSubs.GetQueryable().Where
                                (x => x.QuoteSubId == subItem.QuoteSubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with QuoteSubId {subItem.QuoteSubId} not found.");

                if (!subItem.ItemCancel)
                {
                    await ValidatePurchaseEnquiryBalanceBeforeRevertAsync(subEntity);
                }

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.ItemCancelReason = subItem.ItemCancelReason;
                await _unitOfWork.PurchaseQuotesSubs.UpdateAsync(subEntity);
                await _unitOfWork.SaveAsync();

                if (subItem.ItemCancel)
                {
                    await AdjustEnquiryBalanceAsync(subEntity.RefEnqSubId, subEntity.Qty, 0, $"Purchase Quote Item Cancel - {subItem.ItemCode}", VendorCode, "Cancelled");
                }
                else
                {
                    await AdjustEnquiryBalanceAsync(subEntity.RefEnqSubId, 0, subEntity.Qty, $"Purchase Quote Revert Cancel - {subItem.ItemCode}", VendorCode, "");
                }

                await UpdateQuoteTallyStatusAsync(QuoteId);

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
        private async Task ValidatePurchaseEnquiryBalanceBeforeRevertAsync(PurchaseQuoteSub sub)
        {
            if (sub.RefEnqSubId <= 0)
                return;

            var entity = await _unitOfWork.EnquiryPurchaseSubs.GetAsync(sub.RefEnqSubId);
            if (entity == null)
                throw new InvalidOperationException($"Quote not found for RefEnqSubId: {sub.RefEnqSubId}");

            if (entity.BalQty < sub.Qty)
            {
                throw new InvalidOperationException(
                    $"Cannot revert because Enquiry balance ({entity.BalQty}) is less than required quantity ({sub.Qty})."
                );
            }
        }
        public async Task UpdatedCancelStatusAndAddOrRevertQty(PurchaseQuoteVM quoteVM, string topic)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var existingQuote = await _unitOfWork.PurchaseQuotes.GetAsync(quoteVM.QuoteId);
                if (existingQuote == null)
                    throw new InvalidOperationException("Purchase Quote not found.");

                var subs = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(s => s.QuoteId == quoteVM.QuoteId)
                    .ToListAsync();

                if (!quoteVM.IsCancel)
                {
                    foreach (var sub in subs)
                    {
                        await ValidatePurchaseEnquiryBalanceBeforeRevertAsync(sub);
                    }
                }

                existingQuote.IsCancel = quoteVM.IsCancel;
                existingQuote.CancelReason = quoteVM.CancelReason;
                await _unitOfWork.PurchaseQuotes.UpdateAsync(existingQuote);
                await _unitOfWork.SaveAsync();

                foreach (var sub in subs)
                {
                    if (existingQuote.IsCancel)
                    {
                        if (sub.RefEnqSubId > 0)
                        {
                            await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, $"Purchase Quote Cancelled - {existingQuote.QuoteId}", quoteVM.VendorCode, topic);
                        }
                    }
                    else
                    {
                        if (sub.RefEnqSubId > 0)
                        {
                            await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, 0, sub.Qty, $"Purchase Quote Reverted - {existingQuote.QuoteNo}", quoteVM.VendorCode, topic);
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
        public async Task UpdateQuoteTallyStatusAsync(int QuoteId)
        {
            try
            {
                decimal totalBalQty = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(x => x.QuoteId == QuoteId && !x.ItemCancel)
                    .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                var quotation = await _unitOfWork.PurchaseQuotes.GetAsync(QuoteId);
                if (quotation == null)
                    return;

                quotation.QuotationTally = (totalBalQty == 0);

                await _unitOfWork.PurchaseQuotes.UpdateAsync(quotation);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[UpdateGRNTallyStatusAsync] Error updating QuoteId:- {QuoteId}");
                throw new InvalidOperationException("Failed to update Purchase Quote Tally status. Please contact support.");
            }
        }

        public async Task<PurchaseQuote> UpsertPurchaseQuoteShortCloseAsync(PurchaseQuoteVM PurchQuote)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                PurchaseQuote entity;

                entity = await _unitOfWork.PurchaseQuotes
                             .GetQueryable()
                             .Include(e => e.PurchaseQuoteSub)
                             .FirstOrDefaultAsync(e => e.QuoteId == PurchQuote.QuoteId)
                             ?? throw new InvalidOperationException("Purchase Order not found.");

                _mapper.Map(PurchQuote, entity);

                var parentChanges = GetPropertyChanges(entity, PurchQuote);
                if (!string.IsNullOrEmpty(parentChanges))
                    changes.AppendLine("Parent Changes:\n" + parentChanges);

                _mapper.Map(PurchQuote, entity);
                entity.ModifiedBy = currentUser;
                entity.ModifiedDate = now;

                await _unitOfWork.PurchaseQuotes.UpdateAsync(entity);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
                await LogChangesAsync(changes, PurchQuote.QuoteId == 0 ? "Short Close purchase Quotation Created" : "ReOpen the purchase quotation");

                // Return updated entity
                var savedEntity = await _unitOfWork.PurchaseQuotes
                    .GetQueryable()
                    .Include(e => e.PurchaseQuoteSub).ThenInclude(s => s.Item)
                    .Include(e => e.PurchaseQuoteSub).ThenInclude(s => s.CostCenter)
                    .Include(e => e.Vendor)
                    .FirstOrDefaultAsync(e => e.QuoteId == entity.QuoteId);

                return _mapper.Map<PurchaseQuote>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Error in UpsertPurchaseOrderShortCloseAsync for QuoteId: {PurchQuote.QuoteId}");
                throw;
            }

        }

        public async Task<(List<PurchaseQuoteVM> purchaseQuotes, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.PurchaseQuotes
                         .GetQueryable()
                         .AsSplitQuery()
                         .Include(e => e.Vendor)
                         .Include(e => e.PurchaseQuoteSub)
                             .ThenInclude(s => s.Item)
                         .AsQueryable();

            string? status = null;
            // Apply Dynamic Filters
            if (filters != null)
            {
                foreach (var f in filters)
                {
                    if (f.Key == "Status")
                    {
                        status = f.Value?.ToString();
                    }
                    else
                    {
                        query = PurchaseQuoteFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                    }
                }
            }

            if (!string.IsNullOrEmpty(status))
            {
                
                var completedIds = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .Where(s => s.ItemStatus.Contains("PO"))
                    .Select(s => s.QuoteId)
                    .Distinct()
                    .ToListAsync();

                if (status == "Completed")
                {
                    query = query.Where(x => completedIds.Contains(x.QuoteId));
                }
                else if (status == "Pending")
                {
                    query = query.Where(x =>
                        !completedIds.Contains(x.QuoteId) &&
                        x.IsCancel == false);
                }
                else if (status == "Cancelled")
                {
                    query = query.Where(x => x.IsCancel == true);
                }
                else if(status == "Short Close")
                {
                    query = query.Where(x => x.QuoteShortClose == true);
                }
            }
            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.QuoteId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vmList = _mapper.Map<List<PurchaseQuoteVM>>(list);

            foreach (var vm in vmList)
            {
                var pendingExists = await _unitOfWork.PurchaseQuotesSubs
                .GetQueryable()
                .AnyAsync(s => s.QuoteId == vm.QuoteId && (s.ItemStatus.Contains("PO")));

                vm.ItemStatus = pendingExists ? "Completed" : "Pending";

            }

            return (vmList, total);
        }
        public static class PurchaseQuoteFilterBuilder
        {
            public static IQueryable<PurchaseQuote> ApplyFilter(
                IQueryable<PurchaseQuote> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "QuoteNo":
                        {
                            var input = val.ToString()?.Trim();
                            if (string.IsNullOrEmpty(input))
                                return query;

                            string part1 = input;
                            string part2 = "";

                            int slashIndex = input.IndexOf('/');

                            if (slashIndex > -1)
                            {
                                part1 = input.Substring(0, slashIndex).Trim();
                                part2 = input.Substring(slashIndex).Trim();
                            }

                            return query.Where(x =>
                                (string.IsNullOrEmpty(part1) || x.QuoteNo.StartsWith(part1)) &&
                                (string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }


                    case "VendorName":
                        return query.Where(x => x.Vendor.VendorName.Contains(val));


                    case "ItemName":
                        return query.Where(x => x.PurchaseQuoteSub
                            .Any(s => s.Item.ItemName.Contains(val)));

                    case "ItemCode":
                        return query.Where(x => x.PurchaseQuoteSub
                            .Any(s => s.Item.ItemCode.Contains(val)));

                    case "FromDate":
                        return query.Where(x => x.QuoteDate >= DateTime.Parse(value.ToString()));

                    case "ToDate":
                        return query.Where(x => x.QuoteDate <= DateTime.Parse(value.ToString()));


                    case "Status":
                        return ApplyStatusFilter(query, val);
                }

                return query;
            }

            private static IQueryable<PurchaseQuote> ApplyStatusFilter(IQueryable<PurchaseQuote> query, string status)
            {
                return status switch
                {
                    "Completed" => query.Where(x => x.QuotationTally == true),
                    "Pending" => query.Where(x => x.QuotationTally == false && x.IsCancel == false),
                    "Cancelled" => query.Where(x => x.IsCancel == true),
                    _ => query
                };
            }
        }


    }
}
