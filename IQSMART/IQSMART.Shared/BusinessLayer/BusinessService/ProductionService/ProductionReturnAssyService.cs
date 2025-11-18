using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionReturnAssyViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.ProductionService
{
    public class ProductionReturnAssyService : IProductionReturnAssyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public ProductionReturnAssyService(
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

        //Screen
        public async Task<int> GetScreenCodeByScreenNameAsync(string screenName)
            => await _commonService.GetScreenCodeByScreenNameAsync(screenName);



        // 🔹 Quotation operations

        public async Task<(List<ProductionReturnAssyVM> productionReturnAssyVMs, int TotalCount)> GetPagedItemsAsync(int pageNumber, int pageSize)
        {
            var query = _unitOfWork.ProductionReturnAssys.GetQueryable()
                .Include(x => x.AddStore)
                .AsNoTracking();

            int TotalCount = await query.CountAsync();

            var productionReturnAssyVMs = await query
                .OrderByDescending(x => x.ReturnId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ProductionReturnAssyVM>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return (productionReturnAssyVMs, TotalCount);
        }

        public async Task<bool> HasAnyProdSCNAssyTransactionMadeAsync(int returnId)
        {
            try
            {
                var ReturnSubIds = await _unitOfWork.ProductionReturnAssySubs
                    .GetQueryable()
                    .Where(s => s.ReturnId == returnId)
                    .Select(s => s.ReturnSubId)
                    .ToListAsync();

                if (!ReturnSubIds.Any())
                    return false;

                return await _unitOfWork.ProductionSCNAssySubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefReturnSubId.HasValue && ReturnSubIds.Contains(qs.RefReturnSubId.Value));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyProdSCNAssyTransactionMadeAsync for ReturnId: {returnId}");
                throw;
            }
        }

        public async Task<List<Dictionary<string, object>>> GetAllOpenJobOrdersAsync()
        {
            try
            {
                var result = await _unitOfWork.JobOrders.GetQueryable()
                    .Where(j => !j.Cancel &&
                        j.JobBalQty > 0 
                    )
                    .Select(j => new
                    {
                        j.JobId,
                        j.JobNo,
                        j.Suffix,
                        j.JobDate,
                        j.AssyId,
                        j.AssyItem.ItemCode,
                        j.AssyItem.ItemName,
                        j.AssyItem.MeasureUnit,
                        j.JobBalQty
                    })
                    .ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["RefJobId"] = r.JobId,
                    ["RefJobNo"] = $"{r.JobNo}{r.Suffix}",
                    ["RefJobDate"] = r.JobDate,
                    ["Assy/SubAssyId"] = r.AssyId,
                    ["Assy/SubAssyCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["MeasureUnit"] = r.MeasureUnit ?? string.Empty,
                    ["JobOrderQty"] = r.JobBalQty
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error fetching open JobOrder");
                throw new InvalidOperationException("Failed to retrieve open Job Orders. Please try again.");
            }
        }


        public async Task<bool> DeleteProdAssyReturnByReturnIdAsync(int returnId, int screenCode)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var productionReturnAssy = await _unitOfWork.ProductionReturnAssys
                    .GetQueryable()
                    .Include(e => e.ProductionReturnAssySubs)
                    .FirstOrDefaultAsync(e => e.ReturnId == returnId);

                if (productionReturnAssy == null)
                    return false;

                var changes = new StringBuilder();

                foreach (var sub in productionReturnAssy.ProductionReturnAssySubs)
                {
                    if (sub.RefJobOrderId > 0)
                    {
                        await AdjustJobOrderBalanceAsync(sub.RefJobOrderId, sub.QtyReturned, 0, "Production Return Assembly Deletion");
                    }
                    //await DeleteSt(sub.IssueSubId, sub.ItemId, screenCode);
                }

                var ProductionReturnAssy = await _unitOfWork.ProductionReturnAssys.GetAsync(returnId);
                await _unitOfWork.ProductionReturnAssys.DeleteAsync(ProductionReturnAssy);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Production Return Assembly",
                    action: $"Deleted Return no: {productionReturnAssy.ReturnNo}",
                    additionalInfo: $"Return Id: {productionReturnAssy.ReturnId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Production Return Assy: {returnId}");
                throw;
            }
        }


        public async Task<ProductionReturnAssyVM?> GetProductionByReturnIdAsync(int returnId)
        {
            try
            {
                var entity = await _unitOfWork.ProductionReturnAssys.GetQueryable()
                    .Include(q => q.AddStore)
                    .Include(q => q.ProductionReturnAssySubs)
                    .ThenInclude(s => s.Item)
                    .Include(q => q.ProductionReturnAssySubs)
                    .ThenInclude(s => s.CostCenter)
                    .FirstOrDefaultAsync(q => q.ReturnId  == returnId);

                if (entity == null)
                    return null;

                var vm = _mapper.Map<ProductionReturnAssyVM>(entity);
                return vm;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetProductionByReturnIdAsync({returnId})");
                return null;
            }
        }

        public async Task<string> GetProductionReturnNumberAsync(string suffix)
        {
            try
            {
                var lastProdIssue = await _unitOfWork.ProductionReturnAssys
                    .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.ReturnNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastProdIssue != null)
                {
                    var parts = lastProdIssue.ReturnNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error generating Production Return number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Production Return number.");
            }
        }

        public async Task DeleteAndResequenceAsync(ProductionReturnAssySubVM subitem, ProductionReturnAssyVM productionReturnAssyVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                if (subitem.ReturnSubId > 0)
                {
                    var entity = await _unitOfWork.ProductionReturnAssySubs.GetAsync(subitem.ReturnSubId);
                    if (entity == null)
                        throw new InvalidOperationException("Sub item not found.");

                    // Restore balance qty
                    if (entity.RefJobOrderId > 0)
                    {
                        await AdjustJobOrderBalanceAsync(subitem.RefJobOrderId, entity.QtyReturned, 0, "Production Issue Item Deletion");
                    }

                    // Delete from DB
                    await _unitOfWork.ProductionReturnAssySubs.DeleteAsync(entity.ReturnSubId);
                    await _unitOfWork.SaveAsync();

                    // Log action
                    await _logs.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Production Return Assembly",
                        $"Deleted Item: {subitem.ItemCode}",
                        $"Return No: {productionReturnAssyVM?.ReturnNo}"
                    );
                }
                else
                {
                    productionReturnAssyVM.ProductionReturnAssySubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.ProductionReturnAssySubs
                    .GetQueryable()
                    .Where(x => x.ReturnId == productionReturnAssyVM.ReturnId)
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

        private async Task AdjustJobOrderBalanceAsync(int? refJobOrderId, decimal oldQty, decimal newQty, string context)
        {
            try
            {
                if (!refJobOrderId.HasValue || refJobOrderId == 0) return;

                var job = await _unitOfWork.JobOrders.GetAsync(refJobOrderId.Value);
                if (job == null) return;

                if (oldQty > 0)
                    job.JobOrderQty += oldQty;

                if (newQty > job.JobOrderQty)
                    throw new InvalidOperationException($"{context}: Qty cannot exceed Job Order BalQty.");

                if (newQty > 0)
                    job.JobOrderQty -= newQty;

                await _unitOfWork.JobOrders.UpdateAsync(job);
                await _unitOfWork.SaveAsync();

                var totalBalQty = await _unitOfWork.JobOrders
                    .GetQueryable()
                    .Where(e => e.JobId == job.JobId)
                    .SumAsync(e => e.JobOrderQty);

                //var jobOrder = await _unitOfWork.JobOrders.GetAsync(job.JobId);
                //if (jobOrder != null)
                //{
                //    jobOrder.JobTally = (totalBalQty == 0);
                //    await _unitOfWork.JobOrders.UpdateAsync(jobOrder);
                //    await _unitOfWork.SaveAsync();
                //}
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

        public async Task<List<ProductionReturnAssySubVM>> GetProductionReturnSubByReturnIdAsync(int returnId)
        {
            try
            {
                var subs = await _unitOfWork.ProductionReturnAssySubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Where(s => s.ReturnId == returnId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<ProductionReturnAssySubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production Return sub items for Return: {returnId}");
                throw new InvalidOperationException("Failed to retrieve Production Return sub-items. Please try again.");
            }
        }

        public async Task<decimal> GetJobOrderBalQtyFromJobId(int jobId)
        {
            try
            {
                return await _unitOfWork.JobOrders.GetQueryable()
                    .Where(e => e.JobId == jobId)
                    .Select(e => e.JobOrderQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching BalQty for JobId: {jobId}");
                throw new InvalidOperationException("Failed to retrieve Job Order Balance quantity.");
            }
        }
        public async Task<ProductionReturnAssySubVM?> GetProductionReturnSubItemDetailByReturnSubIdAsync(int returnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionReturnAssySubs
                    .GetQueryable()
                    .Where(q => q.ReturnSubId == returnSubId)
                    .Select(q => new ProductionReturnAssySubVM
                    {
                        QtyReturned = q.QtyReturned,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching production sub item detail for ReturnSubid: {returnSubId}");
                throw new InvalidOperationException("Failed to retrieve production sub-item details.");
            }
        }

        public async Task<ProductionReturnAssyVM> UpsertProductionReturnAsync(ProductionReturnAssyVM prodReturnAssyVM)
        {
            if (prodReturnAssyVM == null)
                throw new ArgumentNullException(nameof(prodReturnAssyVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                ProductionReturnAssy entity;

                if (prodReturnAssyVM.ReturnId == 0)
                {
                    entity = _mapper.Map<ProductionReturnAssy>(prodReturnAssyVM);

                    var nextNumber = await _unitOfWork.ProductionReturnAssys.GetLastReturnNoAsync(entity.Suffix);
                    entity.ReturnNo = nextNumber;
                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.ProductionReturnAssySubs = prodReturnAssyVM.ProductionReturnAssySubVMs
                        .Select(s => _mapper.Map<ProductionReturnAssySub>(s))
                        .ToList();

                    await _unitOfWork.ProductionReturnAssys.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    foreach (var jobId in prodReturnAssyVM.SelectedJobOrderIds)
                    {
                        var issueTracks = await _unitOfWork.ProductionIssueAssySubs.GetQueryable()
                            .Where(t => t.RefJobId == jobId)
                            .Select(t => new
                            {
                                t.IssueId,
                                t.IssueSubId,
                                t.ItemId,
                                t.IssueQty

                            })
                            .Distinct()
                            .ToListAsync();

                        foreach (var issue in issueTracks)
                        {
                            foreach (var sub in entity.ProductionReturnAssySubs)
                            {
                                var track = new ProductionReturnAssyTrack
                                {
                                    RefReturnId = entity.ReturnId,
                                    RefIssueId = issue.IssueId,
                                    RefIssueSubId = issue.IssueSubId,
                                    IssueItemId = issue.ItemId,
                                    IssueQty = issue.IssueQty,

                                    RefJobOrderId = jobId,
                                    ReturnItemId = sub.ItemId,
                                    ReturnQty = sub.QtyReturned,

                                    CreatedBy = currentUser,
                                    CreatedDate = now
                                };

                                await _unitOfWork.ProductionReturnAssyTracks.CreateAsync(track);
                                await _unitOfWork.SaveAsync();

                            }
                        }
                    }


                    changes.AppendLine("Production Return Assembly Created Successfully.");
                }

                else // ===== EXISTING RECORD =====
                {
                    entity = await _unitOfWork.ProductionReturnAssys.GetQueryable()
                        .Include(q => q.ProductionReturnAssySubs)
                        .Include(q => q.ProductionReturnAssyTracks)
                        .FirstOrDefaultAsync(q => q.ReturnId == prodReturnAssyVM.ReturnId)
                        ?? throw new InvalidOperationException("Production Return Assembly not found.");

                    // Parent property changes
                    var parentChanges = GetPropertyChanges(entity, prodReturnAssyVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    // Map parent fields
                    _mapper.Map(prodReturnAssyVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    // Handle child ProductionIssueAssySub updates
                    await HandleChildUpdatesAsync(entity, prodReturnAssyVM.ProductionReturnAssySubVMs, changes);

                    // Handle child ProductionIssueAssyTrack updates
                    await HandleTrackUpdatesAsync(entity, prodReturnAssyVM.SelectedJobOrderIds, changes, currentUser);


                    changes.AppendLine("Production Issue Assembly Updated.");
                }

                // Save changes
                await _unitOfWork.SaveAsync();

               // await UpdateProductionIssueTallyStatusAsync(entity.ReturnId);

                // Commit transaction
                await transaction.CommitAsync();

                // Log changes
                await LogChangesAsync(changes, prodReturnAssyVM.ReturnId == 0 ? "Production Return Assembly Created" : "Production Return Assembly Updated");

                // Reload and return VM
                var savedEntity = await _unitOfWork.ProductionReturnAssys.GetQueryable()
                    .Include(q => q.ProductionReturnAssySubs).ThenInclude(s => s.Item)
                    .Include(q => q.AddStore)
                    .Include(q => q.ProductionReturnAssySubs).ThenInclude(s => s.CostCenter)
                    .Include(q => q.ProductionReturnAssyTracks)
                    .FirstOrDefaultAsync(q => q.ReturnId == entity.ReturnId);

                return _mapper.Map<ProductionReturnAssyVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to upsert Production Return Assembly: {prodReturnAssyVM.ReturnNo}");
                throw new InvalidOperationException("Failed to save Production Return Assembly. Please try again.");
            }
        }

        private async Task HandleTrackUpdatesAsync(
            ProductionReturnAssy entity,
            List<int>? selectedJobOrderIds,
            StringBuilder changes, string currentUser)
        {
            //selectedJobOrderIds ??= new List<int>();

            //// Load existing DB tracks for this Issue
            //var existingTracks = entity.ProductionReturnAssyTracks?.ToList() ?? new List<ProductionReturnAssyTrack>();

            //// 1️⃣ Identify tracks to delete (those no longer selected)
            //var toDelete = existingTracks
            //    .Where(t => !selectedJobOrderIds.Contains(t.RefJobOrderId ?? 0))
            //    .ToList();

            //foreach (var del in toDelete)
            //{
            //    await _unitOfWork.ProductionIssueAssyTracks.DeleteAsync(del);
            //    changes.AppendLine($"Removed Track for JobOrderId {del.RefJobOrderId}");
            //}

            //// 2️⃣ Identify new tracks to add
            //var toAdd = selectedJobOrderIds
            //    .Where(jobId => !existingTracks.Any(t => t.RefJobOrderId == jobId))
            //    .Select(jobId => new ProductionIssueAssyTrack
            //    {
            //        RefIssueId = entity.IssueId,
            //        RefJobOrderId = jobId,
            //        CreatedBy = currentUser,
            //        CreatedDate = DateTime.Now
            //    })
            //    .ToList();

            //foreach (var add in toAdd)
            //{
            //    await _unitOfWork.ProductionIssueAssyTracks.CreateAsync(add);
            //    changes.AppendLine($"Added Track for JobOrderId {add.RefJobOrderId}");
            //}

            //// Update entity’s collection (keep it in sync)
            //entity.ProductionIssueAssyTracks = existingTracks
            //    .Where(t => !toDelete.Contains(t))
            //    .Concat(toAdd)
            //    .ToList();
        }

        public async Task<ProductionReturnAssyVM> GetJobOrderDetailsByIdAsync(int jobId)
        {
            try
            {
                // 1️⃣ Get Job Order with Assembly Item
                var job = await _unitOfWork.JobOrders.GetQueryable()
                    .Include(j => j.AssyItem)
                    .FirstOrDefaultAsync(j => j.JobId == jobId && j.JobBalQty > 0);

                if (job == null)
                    return null;

                // 2️⃣ Get sub-components used for this Job Order
                var jobSubs = await _unitOfWork.JobOrderSubs.GetQueryable()
                    .Include(s => s.CostCenter)
                    .Where(s => !s.ItemCancel && s.JobId == jobId)
                    .ToListAsync();

                if (!jobSubs.Any())
                    return null;

                var subItemIds = jobSubs.Select(s => s.ItemId).ToList();

                // 3️⃣ Get total issued quantity per component
                var issuedData = await _unitOfWork.ProductionIssueAssySubs.GetQueryable()
                    .Where(t => t.RefJobId == jobId && t.ItemId != null && subItemIds.Contains((int)t.ItemId))
                    .GroupBy(t => t.ItemId)
                    .Select(g => new
                    {
                        ItemId = g.Key,
                        TotalIssuedQty = g.Sum(x => x.IssueQty)
                    })
                    .ToListAsync();

                // 4️⃣ Get total assemblies already returned
                var totalReturnedAssemblies = await _unitOfWork.ProductionReturnAssyTracks.GetQueryable()
                    .Where(r => r.RefJobOrderId == jobId)
                    .SumAsync(r => (decimal?)r.ReturnQty) ?? 0;

                // 5️⃣ Calculate assemblies possible based on limiting component
                decimal? minAssembliesPossible = null;

                foreach (var sub in jobSubs)
                {
                    var issued = issuedData.FirstOrDefault(i => i.ItemId == sub.ItemId);
                    decimal totalIssuedQty = issued?.TotalIssuedQty ?? 0;
                    decimal utilQty = sub.UtilQty;

                    if (utilQty > 0)
                    {
                        var assembliesFromComp = totalIssuedQty == 0 ? 0 : totalIssuedQty / utilQty;

                        if (minAssembliesPossible == null || assembliesFromComp < minAssembliesPossible)
                            minAssembliesPossible = assembliesFromComp;
                    }
                }

                // 6️⃣ Remaining assemblies available for return
                decimal possibleAssemblies = minAssembliesPossible ?? 0;
                decimal remainingReturnableAssemblies = possibleAssemblies - totalReturnedAssemblies;

                if (remainingReturnableAssemblies <= 0)
                    return null;

                // 7️⃣ Get CostId and ProjectNo from the first JobOrderSub
                var firstSub = jobSubs.FirstOrDefault();
                var costId = firstSub?.CostId ?? null;
                var projectNo = firstSub?.CostCenter?.ProjectNo ?? string.Empty;

                // 8️⃣ Get ALL IssueIds and IssueSubIds linked with this JobOrder
                var issueTracks = await _unitOfWork.ProductionIssueAssySubs.GetQueryable()
                    .Where(t => t.RefJobId == jobId)
                    .Select(t => new
                    {
                        IssueId = t.IssueId,
                        IssueSubId = t.IssueSubId
                    })
                    .Distinct()
                    .ToListAsync();

                // Extract Issue IDs (only values > 0)
                var issueIds = issueTracks
                    .Where(t => t.IssueId > 0)
                    .Select(t => t.IssueId)
                    .Distinct()
                    .ToList();

                // Extract Issue Sub IDs (only values > 0)
                var issueSubIds = issueTracks
                    .Where(t => t.IssueSubId > 0)
                    .Select(t => t.IssueSubId)
                    .Distinct()
                    .ToList();


                // 9️⃣ Prepare result — only assembly item, not sub-components
                var assemblyItem = job.AssyItem;

                var result = new ProductionReturnAssyVM
                {
                    SelectedIssueIds = issueIds,
                    SelectedIssueSubIds = issueSubIds,
                    SelectedJobOrderIds = new List<int> { jobId },
                    ProductionReturnAssySubVMs = new List<ProductionReturnAssySubVM>
                    {
                        new ProductionReturnAssySubVM
                        {
                            SlNo = 1,
                            RefJobOrderNo = $"{job.JobNo}{job.Suffix}",
                            RefJobOrderDate = job.JobDate,
                            ItemId = assemblyItem?.ItemId ?? 0,
                            ItemCode = assemblyItem?.ItemCode,
                            ItemName = assemblyItem?.ItemName,
                            MeasureUnit = assemblyItem?.MeasureUnit,
                            RefJobOrderId = job.JobId,
                            CostId = costId,
                            ProjectNo = projectNo,
                            QtyReturned = 0,
                            PossibleQty = remainingReturnableAssemblies,
                            BalQty = job.JobBalQty,
                            Remark = string.Empty,
                            IsEditable = true
                        }
                    }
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

        private async Task HandleChildUpdatesAsync(ProductionReturnAssy existingProdReturnAssy, List<ProductionReturnAssySubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingProdReturnAssy.ProductionReturnAssySubs.Select(s => s.ReturnSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.ReturnSubId).ToHashSet();

            // DELETE removed children
            foreach (var sub in existingProdReturnAssy.ProductionReturnAssySubs.Where(s => !incomingSubIds.Contains(s.ReturnSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - ReturnSubId: {sub.ReturnSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.ProductionReturnAssySubs.DeleteAsync(sub.ReturnSubId);
                await _unitOfWork.SaveAsync();

                //if (sub.ReturnSubId > 0)
                //    await AdjustJobOrderBalanceAsync(sub.RefJobOrderSubId, sub.IssueQty, 0, "Production Issue Assembly Deletion");
            }

            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.ReturnSubId == 0)
                {
                    var newSub = _mapper.Map<ProductionReturnAssySub>(subVM);
                    newSub.ReturnId = existingProdReturnAssy.ReturnId;
                    await _unitOfWork.ProductionReturnAssySubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Issue Qty: {subVM.QtyReturned}");

                    //if (subVM.RefJobOrderSubId > 0)
                    //    await AdjustJobOrderBalanceAsync(subVM.RefJobOrderSubId, 0, subVM.IssueQty ?? 0, "Production Issue Assembly Creation");

                }
                else
                {
                    var existingSub = existingProdReturnAssy.ProductionReturnAssySubs.FirstOrDefault(s => s.ReturnSubId == subVM.ReturnSubId);
                    if (existingSub != null)
                    {
                        //if (subVM.RefJobOrderSubId > 0)
                        //    await AdjustJobOrderBalanceAsync(subVM.RefJobOrderSubId, existingSub.IssueQty, subVM.IssueQty ?? 0, "Production Issue Assembly Update");

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub);
                    }
                }
            }
        }

        public async Task<List<ProductionReturnAssyTrackVM>> GetAllExistingJobOrderAsync()
        {
            try
            {
                var jobOrders = await _unitOfWork.JobOrders.GetQueryable()
                    .Where(j => j.JobBalQty > 0 )
                    .Select(j => new
                    {
                        j.JobId,
                        j.JobNo,
                        j.Suffix,
                        ItemCode = j.AssyItem.ItemCode
                    })
                    .ToListAsync();

                var result = jobOrders
                    .Select(j => new ProductionReturnAssyTrackVM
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

        public async Task<ProductionReturnAssySubVM?> GetProdReturnSubItemDetailByReturnSubIdAsync(int returnSubId)
        {
            try
            {
                return await _unitOfWork.ProductionReturnAssySubs
                    .GetQueryable()
                    .Where(q => q.ReturnSubId == returnSubId)
                    .Select(q => new ProductionReturnAssySubVM
                    {
                        QtyReturned = q.QtyReturned,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching Production Return sub item detail for ReturnSubId: {returnSubId}");
                throw new InvalidOperationException("Failed to retrieve Prouction Return sub-item details.");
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
