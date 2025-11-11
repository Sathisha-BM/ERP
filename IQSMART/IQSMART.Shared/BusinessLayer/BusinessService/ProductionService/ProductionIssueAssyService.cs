using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.JobOrderViewModel;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.ProductionService
{
    public class ProductionIssueAssyService : IProductionIssueAssyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public ProductionIssueAssyService(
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
        public async Task<List<Store>> GetAllActiveStoresAsync()
        {
            var result = await _commonService.GetAllIssueStoresAsync();
            return result.ToList();
        }

        public async Task<(int StoreId, string StoreName)> GetMappedStoreForFormAsync(string formName)
            => await _commonService.GetMappedStoreForFormAsync(formName);


        // 🔹 Quotation operations
        public async Task<ProductionIssueAssyVM?> GetProductionByIssueIdAsync(int issueId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionIssueAssys.GetQueryable()
                    .Include(q => q.StoreIssue)
                    .Include(q => q.ProductionIssueAssySubs)
                    .ThenInclude(s => s.Item)
                    .Include(q => q.ProductionIssueAssySubs)
                    .ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.IssueId == issueId);

                if (entity == null)
                    return null;

                var vm = _mapper.Map<ProductionIssueAssyVM>(entity);
                return vm;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetProductionByIssueIdAsync({issueId})");
                return null;
            }
        }

        public async Task DeleteAndResequenceAsync(ProductionIssueAssySubVM subitem, ProductionIssueAssyVM productionIssueAssyVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.IssueSubId > 0)
                {
                    var entity = await _unitOfWork.ProductionIssueAssySubs.GetAsync(subitem.IssueSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    if (entity.RefJobOrderSubId > 0)
                    {
                        await AdjustJobOrderBalanceAsync(subitem.RefJobOrderSubId, entity.IssueQty, 0, "Production Issue Item Deletion");
                    }

                    // Delete from DB
                    await _unitOfWork.ProductionIssueAssySubs.DeleteAsync(entity.IssueSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Job Order",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Issue No: {productionIssueAssyVM?.IssueNo}"
                    );
                }
                else
                {
                    productionIssueAssyVM.ProductionIssueAssySubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.ProductionIssueAssySubs
                    .GetQueryable()
                    .Where(x => x.IssueId == productionIssueAssyVM.IssueId)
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

        private async Task AdjustJobOrderBalanceAsync(int? refJobOrderSubId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refJobOrderSubId.HasValue || refJobOrderSubId == 0) return;

                var jobSub = await _unitOfWork.JobOrderSubs.GetAsync(refJobOrderSubId.Value);
                if (jobSub == null) return;

                if (oldQty > 0)
                    jobSub.BalQty += oldQty;

                if (newQty > jobSub.BalQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Job Order Item BalQty.");

                if (newQty > 0)
                    jobSub.BalQty -= newQty;

                await _unitOfWork.JobOrderSubs.UpdateAsync(jobSub);
                await _unitOfWork.SaveAsync();

                var totalBalQty = await _unitOfWork.JobOrderSubs
                    .GetQueryable()
                    .Where(e => e.JobId == jobSub.JobId)
                    .SumAsync(e => e.BalQty);

                var jobOrder = await _unitOfWork.JobOrders.GetAsync(jobSub.JobId);
                if (jobOrder != null)
                {
                    jobOrder.JobTally = (totalBalQty == 0);
                    await _unitOfWork.JobOrders.UpdateAsync(jobOrder);
                    await _unitOfWork.SaveAsync();
                }
            }
            catch (InvalidOperationException ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustJobOrderBalanceAsync] Validation failed in {context}");
                throw;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[AdjustJobOrderBalanceAsync] Unexpected error in {context}");
                throw new InvalidOperationException("Failed to Adjust Job Order Item Balance. Please contact support.");
            }
        }

        public async Task<List<ProductionIssueAssySubVM>> GetProductionIssueSubByIssueIdAsync(int issueId)
        {
            try
            {
                var subs = await _unitOfWork.ProductionIssueAssySubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.IssueId == issueId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ProductionIssueAssySubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production issue sub items for IssueId: {issueId}");
                throw new InvalidOperationException("Failed to retrieve Production issue sub-items. Please try again.");
            }
        }

        public async Task<decimal> GetJobOrderItemBalQtyFromJobSubId(int jobSubId)
        {
            try
            {
                return await _unitOfWork.JobOrderSubs.GetQueryable()
                    .Where(e => e.JobSubId == jobSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for JobSubId: {jobSubId}");
                throw new InvalidOperationException("Failed to retrieve Job Order balance quantity.");
            }
        }
        public async Task<ProductionIssueAssySubVM?> GetProductionIssueSubItemDetailByIssueSubIdAsync(int issueSubId)
        {
            try
            {
                return await _unitOfWork.ProductionIssueAssySubs
                    .GetQueryable()
                    .Where(q => q.IssueSubId == issueSubId)
                    .Select(q => new ProductionIssueAssySubVM
                    {
                        IssueQty = q.IssueQty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching production sub item detail for IssueSubId: {issueSubId}");
                throw new InvalidOperationException("Failed to retrieve production sub-item details.");
            }
        }

        public async Task<ProductionIssueAssyVM> UpsertProductionIssueAsync(ProductionIssueAssyVM prodIssueAssyVM)
        {
            if (prodIssueAssyVM == null)
                throw new ArgumentNullException(nameof(prodIssueAssyVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionIssueAssy entity;

                if (prodIssueAssyVM.IssueId == 0)
                {
                    // 1️⃣ Map main entity
                    entity = _mapper.Map<ProductionIssueAssy>(prodIssueAssyVM);

                    // 2️⃣ Generate next Issue No
                    var nextNumber = await _unitOfWork.ProductionIssueAssys.GetLastIssueNoAsync(entity.Suffix);
                    entity.IssueNo = nextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    // 3️⃣ Map sub-items
                    entity.ProductionIssueAssySubs = prodIssueAssyVM.ProductionIssueAssySubVMs
                        .Select(s => _mapper.Map<ProductionIssueAssySub>(s))
                        .ToList();

                    await _unitOfWork.ProductionIssueAssys.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();  

                    var tracks = new List<ProductionIssueAssyTrack>();

                    if (prodIssueAssyVM.SelectedJobOrderIds != null && prodIssueAssyVM.SelectedJobOrderIds.Any())
                    {
                        foreach (var sub in entity.ProductionIssueAssySubs)
                        {
                            foreach (var jobId in prodIssueAssyVM.SelectedJobOrderIds)
                            {
                                var track = new ProductionIssueAssyTrack
                                {
                                    RefIssueId = entity.IssueId,
                                    RefIssueSubId = sub.IssueSubId,
                                    RefJobOrderId = jobId,
                                    ItemId = sub.ItemId,
                                    IssuedQty = sub.IssueQty,
                                    CreatedBy = currentUser,
                                    CreatedDate = DateTime.Now
                                };

                                await _unitOfWork.ProductionIssueAssyTracks.CreateAsync(track);
                                tracks.Add(track);
                            }
                        }

                        await _unitOfWork.SaveAsync();
                    }


                    // 6️⃣ Adjust Job Order Balances
                    foreach (var subVM in prodIssueAssyVM.ProductionIssueAssySubVMs)
                    {
                        if (subVM.RefJobOrderSubId > 0)
                        {
                            await AdjustJobOrderBalanceAsync(
                                subVM.RefJobOrderSubId,
                                0,
                                subVM.IssueQty ?? 0,
                                "Production Issue Assembly Creation"
                            );
                        }
                    }

                    changes.AppendLine("Production Issue Assembly Created.");
                }

                else // ===== EXISTING RECORD =====
                {
                    entity = await _unitOfWork.ProductionIssueAssys.GetQueryable()
                        .Include(q => q.ProductionIssueAssySubs)
                        .Include(q => q.ProductionIssueAssyTracks)
                        .FirstOrDefaultAsync(q => q.IssueId == prodIssueAssyVM.IssueId)
                        ?? throw new InvalidOperationException("Production Issue Assembly not found.");

                    // Parent property changes
                    var parentChanges = GetPropertyChanges(entity, prodIssueAssyVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    // Map parent fields
                    _mapper.Map(prodIssueAssyVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    // Handle child ProductionIssueAssySub updates
                    await HandleChildUpdatesAsync(entity, prodIssueAssyVM.ProductionIssueAssySubVMs, changes);

                    // Handle child ProductionIssueAssyTrack updates
                    await HandleTrackUpdatesAsync(entity, prodIssueAssyVM.SelectedJobOrderIds, changes, currentUser);


                    changes.AppendLine("Production Issue Assembly Updated.");
                }

                // Save changes
                await _unitOfWork.SaveAsync();

                // Update tally status if needed
                await UpdateProductionIssueTallyStatusAsync(entity.IssueId);

                // Commit transaction
                await transaction.CommitAsync();

                // Log changes
                await LogChangesAsync(changes, prodIssueAssyVM.IssueId == 0 ? "Production Issue Assembly Created" : "Production Issue Assembly Updated");

                // Reload and return VM
                var savedEntity = await _unitOfWork.ProductionIssueAssys.GetQueryable()
                    .Include(q => q.ProductionIssueAssySubs).ThenInclude(s => s.Item)
                    .Include(q => q.StoreIssue)
                    .Include(q => q.ProductionIssueAssySubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.ProductionIssueAssyTracks)
                    .FirstOrDefaultAsync(q => q.IssueId == entity.IssueId);

                return _mapper.Map<ProductionIssueAssyVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Production Issue Assembly: {prodIssueAssyVM.IssueNo}");
                throw new InvalidOperationException("Failed to save Production Issue Assembly. Please try again.");
            }
        }

        private async Task HandleTrackUpdatesAsync(
            ProductionIssueAssy entity,
            List<int>? selectedJobOrderIds,
            StringBuilder changes, string currentUser)
        {
            selectedJobOrderIds ??= new List<int>();

            // Load existing DB tracks for this Issue
            var existingTracks = entity.ProductionIssueAssyTracks?.ToList() ?? new List<ProductionIssueAssyTrack>();

            // 1️⃣ Identify tracks to delete (those no longer selected)
            var toDelete = existingTracks
                .Where(t => !selectedJobOrderIds.Contains(t.RefJobOrderId ?? 0))
                .ToList();

            foreach (var del in toDelete)
            {
                await _unitOfWork.ProductionIssueAssyTracks.DeleteAsync(del);
                changes.AppendLine($"Removed Track for JobOrderId {del.RefJobOrderId}");
            }

            // 2️⃣ Identify new tracks to add
            var toAdd = selectedJobOrderIds
                .Where(jobId => !existingTracks.Any(t => t.RefJobOrderId == jobId))
                .Select(jobId => new ProductionIssueAssyTrack
                {
                    RefIssueId = entity.IssueId,
                    RefJobOrderId = jobId,
                    CreatedBy = currentUser,
                    CreatedDate = DateTime.Now
                })
                .ToList();

            foreach (var add in toAdd)
            {
                await _unitOfWork.ProductionIssueAssyTracks.CreateAsync(add);
                changes.AppendLine($"Added Track for JobOrderId {add.RefJobOrderId}");
            }

            // Update entity’s collection (keep it in sync)
            entity.ProductionIssueAssyTracks = existingTracks
                .Where(t => !toDelete.Contains(t))
                .Concat(toAdd)
                .ToList();
        }


        public async Task<ProductionIssueAssyVM> GetJobOrderDetailsByIdAsync(int jobId, int storeId)
        {
            try
            {
                var jobSubs = await _unitOfWork.JobOrderSubs.GetQueryable()
                    .Include(i => i.Item)
                    .Include(i => i.CostCenter)
                    .Where(j => j.JobId == jobId)
                    .ToListAsync();

                if (!jobSubs.Any())
                {
                    await _logs.LogDeveloperError(null, $"No JobOrderSubs found for JobId: {jobId}");
                    return null;
                }

                var itemIds = jobSubs
                    .Where(sub => sub.ItemId.HasValue)
                    .Select(sub => sub.ItemId.Value)
                    .Distinct()
                    .ToList();

                var storeStock = await _unitOfWork.StockAdds.GetQueryable()
                    .Where(s => s.StoreId == storeId && itemIds.Contains(s.ItemId))
                    .GroupBy(s => s.ItemId)
                    .Select(g => new
                    {
                        ItemId = g.Key,
                        StockQty = g.Sum(x => x.BalQty)
                    })
                    .ToDictionaryAsync(x => x.ItemId, x => x.StockQty);

                int slno = 1;

                var result = new ProductionIssueAssyVM
                {
                    ProductionIssueAssySubVMs = jobSubs.Select(sub => new ProductionIssueAssySubVM
                    {
                        SlNo = slno++,
                        ItemId = sub.ItemId,
                        ItemCode = sub.Item?.ItemCode,
                        ItemName = sub.Item?.ItemName,
                        MeasureUnit = sub.Item?.MeasureUnit,
                        IssueQty = sub.BalQty,
                        BalQty = sub.BalQty,
                        RefJobOrderSubId = sub.JobSubId,
                        CostId = sub.CostId,
                        ProjectNo = sub.CostCenter?.ProjectNo,
                        StockQty = storeStock.TryGetValue(sub.ItemId ?? 0, out var qty) ? qty : 0
                    }).ToList()
                };

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error loading Job Order details for JobId: {jobId}");
                throw new InvalidOperationException($"Failed to load Job Order details for ID: {jobId}", ex);
            }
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

        private async Task HandleChildUpdatesAsync(ProductionIssueAssy existingProdIssueAssy, List<ProductionIssueAssySubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingProdIssueAssy.ProductionIssueAssySubs.Select(s => s.IssueSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.IssueSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingProdIssueAssy.ProductionIssueAssySubs.Where(s => !incomingSubIds.Contains(s.IssueSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - IssueSubId: {sub.IssueSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.ProductionIssueAssySubs.DeleteAsync(sub.IssueSubId);
                await _unitOfWork.SaveAsync();

                if (sub.IssueSubId > 0)
                    await AdjustJobOrderBalanceAsync(sub.RefJobOrderSubId, sub.IssueQty, 0, "Production Issue Assembly Deletion");
            }

            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.IssueSubId == 0)
                {
                    var newSub = _mapper.Map<ProductionIssueAssySub>(subVM);
                    newSub.IssueId = existingProdIssueAssy.IssueId;
                    await _unitOfWork.ProductionIssueAssySubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Issue Qty: {subVM.IssueQty}");

                    if (subVM.RefJobOrderSubId > 0)
                        await AdjustJobOrderBalanceAsync(subVM.RefJobOrderSubId, 0, subVM.IssueQty ?? 0, "Production Issue Assembly Creation");
                    
                }
                else
                {
                    var existingSub = existingProdIssueAssy.ProductionIssueAssySubs.FirstOrDefault(s => s.IssueSubId == subVM.IssueSubId);
                    if (existingSub != null)
                    {
                        if (subVM.RefJobOrderSubId > 0)
                            await AdjustJobOrderBalanceAsync(subVM.RefJobOrderSubId, existingSub.IssueQty, subVM.IssueQty ?? 0, "Production Issue Assembly Update");

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        public async Task<List<ProductionIssueAssyTrackVM>> GetAllExistingJobOrderAsync()
        {
            try
            {
                var jobOrders = await _unitOfWork.JobOrders.GetQueryable()
                    .Where(j => j.JobTally == false)
                    .Select(j => new
                    {
                        j.JobId,
                        j.JobNo,
                        j.Suffix,
                        ItemCode = j.AssyItem.ItemCode
                    })
                    .ToListAsync(); 

                var result = jobOrders
                    .Select(j => new ProductionIssueAssyTrackVM
                    {
                        RefJobOrderId = j.JobId,
                        RefJobNo = $"{j.JobNo}{j.Suffix} ({j.ItemCode})"
                    })
                    .OrderBy(j => j.RefJobNo)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching Job Orders where JobTally = 0");
                throw;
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
        
        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByCustId(int custId)
        {
            try
            {
                var result = await (from e in _unitOfWork.EnquirySaless.GetQueryable()
                                    join es in _unitOfWork.EnquirySalesSubs.GetQueryable()
                                        on e.EnquiryId equals es.EnquiryId
                                    where e.CustId == custId && !e.EnquiryTally && !e.Cancel && es.BalQty > 0 && !es.ItemCancel
                                    select new
                                    {
                                        es.EnquirySubId,
                                        e.EnquiryNo,
                                        e.EnquiryDate,
                                        es.ItemId,
                                        es.Item.ItemCode,
                                        es.Item.ItemName,
                                        es.UOM,
                                        es.Qty,
                                        es.BalQty,
                                        es.UnitPrice,
                                        CostCenterId = es.CostCenterId == 0 ? (int?)null : es.CostCenterId,
                                        es.CostCenter.ProjectNo
                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["RefEnqSubId"] = r.EnquirySubId,
                    ["EnquiryNo"] = r.EnquiryNo,
                    ["EnquiryDate"] = r.EnquiryDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.UOM ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = r.UnitPrice,
                    ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching enquiry details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve enquiry details. Please try again.");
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
        public async Task<string> GetProductionIssueNumberAsync(string suffix)
        {
            try
            {
                var lastProdIssue = await _unitOfWork.ProductionIssueAssys
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.IssueNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastProdIssue != null)
                {
                    var parts = lastProdIssue.IssueNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Production Issue number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Production Issue number.");
            }
        }
        public async Task<decimal> GetEnquiryItemBalQtyFromEnqSubId(int enqSubId)
        {
            try
            {
                return await _unitOfWork.EnquirySalesSubs.GetQueryable()
                    .Where(e => e.EnquirySubId == enqSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for EnqSubId: {enqSubId}");
                throw new InvalidOperationException("Failed to retrieve enquiry balance quantity.");
            }
        }

        public async Task<MfgQuoteSubVM?> GetQuoteSubItemDetailByQuoteSubIdAsync(int quoteSubId)
        {
            try
            {
                return await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .Where(q => q.QuoteSubId == quoteSubId)
                    .Select(q => new MfgQuoteSubVM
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

                await UpdateProductionIssueTallyStatusAsync(quoteId);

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

        public async Task UpdateProductionIssueTallyStatusAsync(int issueId)
        {
            try
            {
                decimal totalBalQty = await _unitOfWork.ProductionIssueAssys
                    .GetQueryable()
                    .Where(x => x.IssueId == issueId)
                    .SumAsync(x => (decimal?)x.IssueQty) ?? 0;

                var productionIssueAssy = await _unitOfWork.ProductionIssueAssys.GetAsync(issueId);
                if (productionIssueAssy == null)
                    return;

                productionIssueAssy.IssueTally = (totalBalQty == 0);

                await _unitOfWork.ProductionIssueAssys.UpdateAsync(productionIssueAssy);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"[UpdateProductionIssueTallyStatusAsync] Error updating IssueId {issueId}");
                throw new InvalidOperationException("Failed to update Production Tally status. Please contact support.");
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
