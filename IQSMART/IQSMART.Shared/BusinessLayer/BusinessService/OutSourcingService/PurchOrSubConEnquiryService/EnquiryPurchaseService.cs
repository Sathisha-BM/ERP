
using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchOrSubConEnquiryService;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchPoVM;
using IQSMART.Shared.ViewModels.PlanningViewModel.JobOrderViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.PurchOrSubConEnquiryService
{
    public class EnquiryPurchaseService : IEnquiryPurchaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly ICommonService _commonService;
        private readonly IMapper _mapper;

        public EnquiryPurchaseService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService currentUserService,
            ICommonService commonService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _commonService = commonService;
            _mapper = mapper;
        }

        #region Common Services

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        public async Task<Companydetails?> GetCompanyDetailsAsync()
            => await _commonService.GetCompanyDetailsAsync();

        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();
        public async Task<IEnumerable<VendorVM>> SearchVendorsAsync(string searchText)
            => await _commonService.SearchVendorsAsync(searchText);
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<VendorVM?> GetVendorByIdAsync(int VendorCode)
            => await _commonService.GetVendorByVenerCodeAsync(VendorCode);

        public async Task<List<VendorContact>> GetContactPersonsVendorAsync(int VendorCode)
            => await _commonService.GetContactPersonsVendorAsync(VendorCode);

        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        #endregion

        #region Enquiry Operations
        public async Task<List<VendorVM>> GetAssignedVendorsByEnquiryIdAsync(int enquiryId)
        {
         var assignedVendors = await _unitOfWork.EnquiryPurchaseVendors
        .GetQueryable()
        .Where(ev => ev.EnquiryId == enquiryId)
        .Select(ev => ev.VendorCode)
        .ToListAsync();

            if (!assignedVendors.Any())
                return new List<VendorVM>();

            // Step 2: Join with Vendor master to get details
            var vendors = await _unitOfWork.Vendors
                .GetQueryable()
                .Where(v => assignedVendors.Contains(v.VendorCode))
                .Select(v => new VendorVM
                {
                    VendorCode = v.VendorCode,
                    VendorName = v.VendorName,
                    ContactNo = v.ContactNo,
                     GSTNo = v.GSTNo,
                      IsAssigned = true
                })
                .ToListAsync();

            return vendors;
        }

        public async Task<EnquiryPurchaseVM?> GetEnquiryDetailsByEnqIdAsync(int enquiryId)
        {
            try
            {
                var entity = await _unitOfWork.EnquiryPurchases
                            .GetQueryable()
                            .AsNoTracking()
                            .AsSplitQuery()
                            .Include(q => q.EnquiryPurchaseSub)
                                .ThenInclude(s => s.Item)
                            .Include(q => q.EnquiryPurchaseSub)
                                .ThenInclude(s => s.CostCenter)
                            .Include(q => q.EnquiryPurchaseVendor)
                                .ThenInclude(ev => ev.Vendor)
                                    .ThenInclude(v => v.VendorContacts)
                            .Include(q => q.EnquiryPurchaseVendor)
                            .Include(ev => ev.EnquiryPurchaseVendorSubs)
                             .Include(q => q.Vendor)
                                .ThenInclude(v => v.VendorContacts)
                            .FirstOrDefaultAsync(q => q.EnquiryId == enquiryId);
             
                return _mapper.Map<EnquiryPurchaseVM?>(entity);


            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get enquiry details for EnquiryId: {enquiryId}");
                throw;
            }
        }

        public async Task<string> GetPrefixFromDbAsync()
        {
            try
            {
                var prefix = await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .AsNoTracking()
                    .OrderByDescending(q => q.EnquiryId)
                    .Select(q => q.Prefix)
                    .FirstOrDefaultAsync();

                return prefix ?? string.Empty;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GetPrefixFromDbAsync()");
                return string.Empty;
            }
        }

        public async Task<string> GenerateEnquiryNumberAsync()
        {
            try
            {

                var today = DateTime.Today;
                int fyStartYear = (today.Month >= 4) ? today.Year : today.Year - 1;
                var highest = await _unitOfWork.EnquiryPurchases
                           .GetQueryable()
                           .Where(e => e.EnquiryDate >= new DateTime(fyStartYear, 4, 1)
                                    && e.EnquiryDate <= new DateTime(fyStartYear + 1, 3, 31))
                           .OrderByDescending(e => e.EnquiryNo)
                           .Select(e => e.EnquiryNo)
                           .FirstOrDefaultAsync();



                //// Get the highest existing EnquiryNo
                //var highest = await _unitOfWork.EnquiryPurchases
                //    .GetQueryable()
                //    .OrderByDescending(e => e.EnquiryNo)
                //    .Select(e => e.EnquiryNo)
                //    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(highest))
                    return "0001"; // first enquiry number


                if (!int.TryParse(highest, out int numericPart))
                    numericPart = 0;


                return (numericPart + 1).ToString("D4");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in GenerateEnquiryNumberAsync()");
                return string.Empty;
            }
        }

        public async Task UpdateMaterialReqSubBalQty(List<EnquiryPurchaseSubVM> enquirySubItems)
        {
            try
            {

                var matReqSubIds = enquirySubItems
                    .Where(x => x.RefMReqSubId > 0)
                    .Select(x => x.RefMReqSubId)
                    .Distinct()
                    .ToList();

                if (!matReqSubIds.Any())
                    return;

                var materialReqSubs = await _unitOfWork.MaterialReqSubs
                     .GetQueryable()
                     .Where(m => matReqSubIds.Contains(m.MreqSubId))
                     .ToListAsync();
                var affectedMreqIds = new HashSet<int>();


                foreach (var sub in enquirySubItems)
                {
                    var existing = materialReqSubs.FirstOrDefault(m => m.MreqSubId == sub.RefMReqSubId);

                    if (existing != null)
                    {
                        existing.BalQty -= sub.Qty ?? 0;

                        affectedMreqIds.Add(existing.MreqId);

                        if (existing.BalQty < 0)
                            existing.BalQty = 0;


                        await _unitOfWork.MaterialReqSubs.UpdateAsync(existing);

                        await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "EnquiryPurchases List",
                        action: $"Update MaterialReqSubBalQty EnquiryPurchases: {existing.ItemId}",
                        additionalInfo: $"Enquiry Id: {existing.MreqSubId}"
                      );
                    }
                }
                await _unitOfWork.SaveAsync();

                foreach (var mreqId in affectedMreqIds)
                {
                    var totalBalQty = await _unitOfWork.MaterialReqSubs
                        .GetQueryable()
                        .Where(e => e.MreqId == mreqId)
                        .SumAsync(e => e.BalQty);

                    var materialReq = await _unitOfWork.MaterialReqs.GetAsync(mreqId);
                    if (materialReq != null)
                    {
                        materialReq.PRTally = (totalBalQty == 0);
                        await _unitOfWork.MaterialReqs.UpdateAsync(materialReq);
                    }
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in UpdateMaterialReqSubBalQty for EnquiryId: {enquirySubItems}");
                throw;
            }
        }
        public async Task<EnquiryPurchaseVM> UpsertEnquiryPurchaseShortCloseAsync(EnquiryPurchaseVM enquiryPurchaseVM)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                EnquiryPurchase entity;

                entity = await _unitOfWork.EnquiryPurchases
                             .GetQueryable()
                             .Include(e => e.EnquiryPurchaseSub)
                             .FirstOrDefaultAsync(e => e.EnquiryId == enquiryPurchaseVM.EnquiryId)
                             ?? throw new InvalidOperationException("Enquiry not found.");

                _mapper.Map(enquiryPurchaseVM, entity);

                var parentChanges = GetPropertyChanges(entity, enquiryPurchaseVM);
                if (!string.IsNullOrEmpty(parentChanges))
                    changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(enquiryPurchaseVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await _unitOfWork.EnquiryPurchases.UpdateAsync(entity);

                    await _unitOfWork.SaveAsync();
                    await transaction.CommitAsync();
                    await LogChangesAsync(changes, enquiryPurchaseVM.EnquiryId == 0 ? "Enquiry purchase Created" : "Enquiry purchase Updated");
                 


                    // Return updated entity
                    var savedEntity = await _unitOfWork.EnquiryPurchases
                        .GetQueryable()
                        .Include(e => e.EnquiryPurchaseSub).ThenInclude(s => s.Item)
                        .Include(e => e.EnquiryPurchaseSub).ThenInclude(s => s.CostCenter)
                        .Include(e => e.Vendor)
                        .FirstOrDefaultAsync(e => e.EnquiryId == entity.EnquiryId);

                    return _mapper.Map<EnquiryPurchaseVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                  await _loggingService.LogDeveloperError(ex, $"Error in UpsertEnquiryPurchaseAsync for EnquiryId: {enquiryPurchaseVM.EnquiryId}");
                throw;
            }

    }


        public async Task<EnquiryPurchaseVM> UpsertEnquiryPurchaseAsync(EnquiryPurchaseVM enquiryPurchaseVM, string Topic)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();


            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                EnquiryPurchase entity;
                // 1️⃣ INSERT or UPDATE header + sub
                if (enquiryPurchaseVM.EnquiryId == 0)
                {
                    entity = _mapper.Map<EnquiryPurchase>(enquiryPurchaseVM);

                    if (await IsDuplicateEnquiryNoAsync(entity.EnquiryNo, entity.EnquiryId, entity.VendorCode))
                        throw new InvalidOperationException("Enquiry No already exists.");

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.EnquiryPurchaseSub = enquiryPurchaseVM.EnquiryPurchaseSubVMs
                        .Select(subVM => _mapper.Map<EnquiryPurchaseSub>(subVM))
                        .ToList();

                    await _unitOfWork.EnquiryPurchases.CreateAsync(entity);
                    await UpdateMaterialReqSubBalQty(enquiryPurchaseVM.EnquiryPurchaseSubVMs);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Enquiry Created by {currentUser}. Enquiry Number: {entity.EnquiryNo}");
                }
                else
                {
                    entity = await _unitOfWork.EnquiryPurchases
                        .GetQueryable()
                        .Include(e => e.EnquiryPurchaseSub)
                        .FirstOrDefaultAsync(e => e.EnquiryId == enquiryPurchaseVM.EnquiryId)
                        ?? throw new InvalidOperationException("Enquiry not found.");

                    var parentChanges = GetPropertyChanges(entity, enquiryPurchaseVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(enquiryPurchaseVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, enquiryPurchaseVM.EnquiryPurchaseSubVMs, changes, Topic);
                    await _unitOfWork.EnquiryPurchases.UpdateAsync(entity);
                    if (Topic != "cancel")
                    {
                        await UpdateMaterialReqSubBalQty(enquiryPurchaseVM.EnquiryPurchaseSubVMs);
                    }
                }
                await _unitOfWork.SaveAsync();

                if (enquiryPurchaseVM.SelectedVendors == null || !enquiryPurchaseVM.SelectedVendors.Any())
                {
                    await transaction.CommitAsync();
                    return null;
                }
                // ✅ skip vendor logic safely

                var incomingVendors = enquiryPurchaseVM.SelectedVendors ?? new List<VendorVM>();
                var existingVendors = await _unitOfWork.EnquiryPurchaseVendors

                    .GetQueryable()
                    .Where(x => x.EnquiryId == entity.EnquiryId)
                    .ToListAsync();

                var existingVendorSubs=
                    await _unitOfWork.EnquiryPurchaseVendorSubs
                      .GetQueryable()
                      .AsNoTracking()
                      .Where(q => q.EnquiryId == entity.EnquiryId)
                      .ToListAsync();

                var removedVendors = existingVendors.Where(ev => !incomingVendors.Any(iv => iv.VendorCode == ev.VendorCode)).ToList();
                    foreach (var vendor in removedVendors)
                        await _unitOfWork.EnquiryPurchaseVendors.DeleteAsync(vendor);

                    var newVendors = incomingVendors.Where(iv => !existingVendors.Any(ev => ev.VendorCode == iv.VendorCode)).ToList();
                    foreach (var vendor in newVendors)
                    {
                        var newVendorLink = new EnquiryPurchaseVendor
                        {
                            EnquiryId = entity.EnquiryId,
                            VendorCode = vendor.VendorCode
                        };
                        await _unitOfWork.EnquiryPurchaseVendors.CreateAsync(newVendorLink);
                    }

                    await _unitOfWork.SaveAsync();


                    var latestSubs = await _unitOfWork.EnquiryPurchaseSubs
                        .GetQueryable()
                        .Where(x => x.EnquiryId == entity.EnquiryId)
                        .ToListAsync();

                    var validPairs = incomingVendors
                        .SelectMany(v => latestSubs.Select(s => new { v.VendorCode, s.EnquirySubId }))
                        .ToHashSet();

                    var toRemoveVendorSubs = existingVendorSubs
                        .Where(vs => !validPairs.Contains(new { vs.VendorCode, vs.EnquirySubId }))
                        .ToList();

                    foreach (var removeVs in toRemoveVendorSubs)
                        await _unitOfWork.EnquiryPurchaseVendorSubs.DeleteAsync(removeVs);

                    foreach (var vs in existingVendorSubs)
                    {
                        var matchingSub = latestSubs.FirstOrDefault(s => s.EnquirySubId == vs.EnquirySubId);
                        if (matchingSub != null)
                        {
                            bool changed = false;

                            var allocatedQty = vs.Qty - vs.BalQty;

                            if (vs.Qty != matchingSub.Qty)
                            {
                                vs.Qty = matchingSub.Qty;
                                changed = true;
                            }

                            if (vs.Rate != matchingSub.UnitPrice)
                            {
                                vs.Rate = matchingSub.UnitPrice;
                                changed = true;
                            }

                            vs.BalQty = matchingSub.Qty - allocatedQty;
                        }
                    }
                    // 🔄 Get latest Vendor links after Save
                    var vendorLinks = await _unitOfWork.EnquiryPurchaseVendors
                        .GetQueryable()
                        .Where(v => v.EnquiryId == entity.EnquiryId)
                        .ToListAsync();

                    foreach (var vendor in incomingVendors)
                    {
                        foreach (var sub in latestSubs)
                        {
                            bool exists = existingVendorSubs.Any(vs =>
                                vs.VendorCode == vendor.VendorCode &&
                                vs.EnquirySubId == sub.EnquirySubId);

                            if (!exists)
                            {
                                var newVs = new EnquiryPurchaseVendorSub
                                {
                                    EnquiryId = entity.EnquiryId,
                                    EnquirySubId = sub.EnquirySubId,
                                    VendorCode = vendor.VendorCode,
                                    Qty = sub.Qty,
                                    Rate = sub.UnitPrice,
                                    BalQty = sub.BalQty,
                                    Remarks = string.Empty
                                };
                                await _unitOfWork.EnquiryPurchaseVendorSubs.CreateAsync(newVs);
                            }
                        }
                    }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
                var totalBalQty = await _unitOfWork.EnquiryPurchaseVendorSubs
                    .GetQueryable()
                    .Where(e => e.EnquiryId == enquiryPurchaseVM.EnquiryId)
                    .SumAsync(e => e.BalQty);

                var Enquiry = await _unitOfWork.EnquiryPurchases.GetAsync(enquiryPurchaseVM.EnquiryId);
                if (Enquiry != null)
                {
                    Enquiry.EnquiryTally = (totalBalQty == 0);
                    await _unitOfWork.EnquiryPurchases.UpdateAsync(Enquiry);
                    await _unitOfWork.SaveAsync();
                    await LogChangesAsync(changes, enquiryPurchaseVM.EnquiryId == 0 ? "Enquiry Created" : "Enquiry Updated");
                }
                var savedEntity = await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .Include(e => e.EnquiryPurchaseSub)
                    .ThenInclude(s => s.Item)
                    .Include(e => e.Vendor)
                    .FirstOrDefaultAsync(e => e.EnquiryId == entity.EnquiryId);
               return _mapper.Map<EnquiryPurchaseVM>(savedEntity!);

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Error in UpsertEnquiryPurchaseAsync for EnquiryId: {enquiryPurchaseVM.EnquiryId}");
                throw;
            }
        }
        public async Task<decimal> GetmatReqItemBalQtyFromPurchPoId(int MatreqSubId)
        {
            try
            {
                return await _unitOfWork.MaterialReqSubs.GetQueryable()
                    .Where(e => e.MreqSubId == MatreqSubId)
                    .Select(e => e.BalQty)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching BalQty for Purchposubid: {MatreqSubId}");
                throw new InvalidOperationException("Failed to retrieve Enquiry balance quantity.");
            }
        }
        public async Task<(decimal Qty, decimal BalQty)> GetEnquirySubItemDetailByRemoveenquirySubIdAsync(int EnqSubId, int vendorcode)
        {
            try
            {
                var result = await _unitOfWork.EnquiryPurchaseVendorSubs
                    .GetQueryable()
                    .Where(q => q.EnquirySubId == EnqSubId && q.VendorCode == vendorcode)
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        Qty = g.Sum(x => (decimal?)x.Qty) ?? 0,
                        BalQty = g.Sum(x => (decimal?)x.BalQty) ?? 0
                    })
                    .FirstOrDefaultAsync();

                if (result == null)
                    return (0, 0);

                return (result.Qty, result.BalQty);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,
                    $"Error fetching Enquiry sub item detail for EnqSubId: {EnqSubId}, Vendor: {vendorcode}");
                throw new InvalidOperationException("Failed to retrieve Enquiry sub-item details.");
            }
        }

        public async Task<EnquiryPurchaseSubVM?> GetEnquirySubItemDetailByenquirySubIdAsync(int EnqSubId,int vendorcode)
        {
            try
            {

                return await _unitOfWork.EnquiryPurchaseVendorSubs
                    .GetQueryable()
                    .Where(q => q.EnquirySubId == EnqSubId && q.VendorCode == vendorcode)
                    .Select(q => new EnquiryPurchaseSubVM
                    {
                        Qty = q.Qty,
                        BalQty = q.BalQty
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching Enquiry sub item detail for EnqSubId: {EnqSubId}");
                throw new InvalidOperationException("Failed to retrieve Enquiry sub-item details.");
            }
        }
        private async Task HandleChildUpdatesAsync(EnquiryPurchase existingEnquiry, List<EnquiryPurchaseSubVM> incomingSubVMs, StringBuilder changes, string topic)
        {
            try
            {
           
            if (topic != "Revert")
            {
                await RestoreOldMaterialReqSubBalQty(existingEnquiry.EnquiryId);
            }
            var existingSubs = existingEnquiry.EnquiryPurchaseSub.ToList();
            var incomingIds = incomingSubVMs.Select(x => x.EnquirySubId).ToHashSet();

            var toRemove = existingSubs
                .Where(s => !incomingIds.Contains(s.EnquirySubId))
                .ToList();

            foreach (var sub in toRemove)
            {
                changes.AppendLine($"Child Deleted - EnquirySubId: {sub.EnquirySubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(sub);
                existingEnquiry.EnquiryPurchaseSub.Remove(sub);
            }

            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.EnquirySubId == 0)
                {
                    var newSub = _mapper.Map<EnquiryPurchaseSub>(subVM);
                    newSub.EnquiryId = existingEnquiry.EnquiryId;

                    existingEnquiry.EnquiryPurchaseSub.Add(newSub); // EF will track automatically
                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
                }
                else
                {

                    var existingSub = existingSubs.FirstOrDefault(s => s.EnquirySubId == subVM.EnquirySubId);
                    if (existingSub != null)
                    {
                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");

                        _mapper.Map(subVM, existingSub); // updates tracked instance
                    }
                    else
                    {
                        var newSub = _mapper.Map<EnquiryPurchaseSub>(subVM);
                        newSub.EnquiryId = existingEnquiry.EnquiryId;
                        existingEnquiry.EnquiryPurchaseSub.Add(newSub);
                    }
                }
            }
            await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Failed to check duplicate EnquiryNo");
                throw;
            }
        }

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

        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _loggingService.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Enquiry Purchase",
                action: action,
                additionalInfo: changes.ToString()
            );
        }
        public async Task<bool> IsDuplicateEnquiryNoAsync(string enquiryNo, int? enquiryId = null, int? VendorCode = null)
        {
            try
            {
                return await _unitOfWork.EnquiryPurchases
                    .AnyAsync(e =>
                        e.EnquiryNo == enquiryNo &&
                        (!enquiryId.HasValue || e.EnquiryId != enquiryId) &&
                        (!VendorCode.HasValue || e.VendorCode == VendorCode));
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to check duplicate EnquiryNo '{enquiryNo}'");
                throw;
            }
        }
        public async Task<IEnumerable<EnquiryPurchaseVM>> GetAllEnquirySalesAsync()
        {
            var entityList = await _unitOfWork.EnquiryPurchases
                         .GetQueryable()
                         .AsSplitQuery()
                         .Include(e => e.Vendor)
                         .Include(e => e.EnquiryPurchaseVendor)
                             .ThenInclude(v => v.Vendor)
                         .Include(e => e.EnquiryPurchaseVendor)
                         .Include(v => v.EnquiryPurchaseVendorSubs)
                         .Include(e => e.EnquiryPurchaseSub)
                             .ThenInclude(s => s.Item)
                         .Include(e => e.EnquiryPurchaseSub)
                             .ThenInclude(s => s.CostCenter)
                         .OrderByDescending(e => e.EnquiryId)
                         .ToListAsync();


            var vmList = _mapper.Map<List<EnquiryPurchaseVM>>(entityList);

            foreach (var vm in vmList)
            {
                var pendingExists = await _unitOfWork.EnquiryPurchaseVendorSubs
                .GetQueryable()
                .AnyAsync(s => s.EnquiryId == vm.EnquiryId && (s.ItemStatus == "ShortClose"|| s.ItemStatus == "PO"));

                vm.ItemStatus = pendingExists ?  "Completed" : "Pending" ;

              bool pendingExist = await _unitOfWork.EnquiryPurchaseVendors
                                .GetQueryable()
                                .AnyAsync(s => s.EnquiryId == vm.EnquiryId && (s.EnquiryShortClose == true));

                vm.EnquiryShortClose = pendingExist;
            }

            return vmList;  // ✔ IEnumerable
        }

        public async Task<bool> DeleteEnquiryAsync(int enquiryId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var enquiry = await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .AsNoTracking()
                    .Include(e => e.EnquiryPurchaseSub)
                    .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);


                if (enquiry == null) return false;

                var changes = new StringBuilder();

                if (enquiry.IsVendorAssign)
                {
                    var relatedEnquiries = await _unitOfWork.EnquiryPurchases
                                        .GetQueryable()
                                        .AsNoTracking()
                                        .Where(e => e.EnquiryNo == enquiry.EnquiryNo)
                                        .ToListAsync();

                    // Delete all related enquiries and their subs
                    foreach (var related in relatedEnquiries)
                    {
                        var subs = await _unitOfWork.EnquiryPurchaseSubs
                            .GetQueryable()
                            .AsNoTracking()
                            .Where(s => s.EnquiryId == related.EnquiryId)
                            .ToListAsync();

                        if (subs.Any())
                            _unitOfWork.EnquiryPurchaseSubs.DeleteRangeAsync(subs);

                        _unitOfWork.EnquiryPurchases.DeleteAsync(related);

                        changes.AppendLine($"Deleted Enquiry ID: {related.EnquiryId}, No: {related.EnquiryNo}");
                    }

                }

                var deleted = await _unitOfWork.EnquiryPurchases.DeleteAsync(enquiryId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquiryPurchase List",
                    action: $"Deleted EnquiryPurchase: {enquiry.EnquiryNo}",
                    additionalInfo: $"Enquiry Id: {enquiry.EnquiryId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Failed to delete EnquirySales: {enquiryId}");
                throw;
            }
        }

        #endregion

        #region Enquiry Subitem Operations

        public async Task DeleteEnqSubItemAndResequenceAsync(EnquiryPurchaseSubVM subitem, EnquiryPurchaseVM enquiry)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (subitem.EnquirySubId > 0) // persisted subitem
                {
                    var entity = await _unitOfWork.EnquiryPurchaseSubs.GetAsync(subitem.EnquirySubId);
                    if (entity == null)
                        throw new InvalidOperationException("Subitem not found.");

                    if (entity.CostCenterId.HasValue)
                    {
                        var costCenter = await _unitOfWork.CostCenters.GetAsync(entity.CostCenterId.Value);
                        if (costCenter != null && costCenter.AssToEnq)
                        {
                            costCenter.AssToEnq = false;
                            await _unitOfWork.CostCenters.UpdateAsync(costCenter);
                            await _unitOfWork.SaveAsync();
                        }
                    }

                    await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(entity.EnquirySubId);
                    await _unitOfWork.SaveAsync();

                    await _loggingService.LogUserAction(
                        await _currentUserService.GetUsernameAsync(),
                        _currentUserService.MachineName,
                        _currentUserService.IpAddress,
                        "Enquiry Sales",
                        $"Deleted Subitem: {subitem.ItemCode}",
                        $"Enquiry No: {enquiry?.EnquiryNo}"
                    );
                }
                else
                {
                    enquiry.EnquiryPurchaseSubVMs.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.EnquiryPurchaseSubs
                    .GetQueryable()
                    .Where(x => x.EnquiryId == enquiry.EnquiryId)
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
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "Error in DeleteEnqSubItemAndResequenceAsync");
                throw;
            }
        }
        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByVendorCode(int VendorCode)
        {
            try
            {
                var result = await (from e in _unitOfWork.MaterialReqs.GetQueryable()
                                    join es in _unitOfWork.MaterialReqSubs.GetQueryable()
                                        on e.MreqId equals es.MreqId
                                    join c in _unitOfWork.CostCenters.GetQueryable()
                                       on es.CostId equals c.ProjectTypeId into costGroup
                                    from c in costGroup.DefaultIfEmpty()
                                    where es.BalQty > 0 &&
                                           e.PRTally == false &&
                                           (es.ItemCancel == false || es.ItemCancel == null) && ( es.VendorCode == VendorCode || es.VendorCode == null)
                                    select new
                                    {
                                        es.MreqSubId,
                                        e.MReqNo,
                                        e.Suffix,
                                        e.MreqDate,
                                        es.ItemId,
                                        es.Item.ItemCode,
                                        es.Item.ItemName,
                                        es.Item.MeasureUnit,
                                        es.Item.HSNCode,
                                        es.QtyReq,
                                        es.BalQty,
                                        es.DueDate,
                                        es.CostId,
                                        es.CostCenter.ProjectNo


                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["MatReqSubId"] = r.MreqSubId,
                    ["MreqNo"] = $"{r.MReqNo}{r.Suffix}",

                    ["MreqDate"] = r.MreqDate == DateTime.MinValue
                    ? string.Empty
                    : r.MreqDate.ToString("dd/MM/yyyy"),

                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit,
                    ["HSNCODE"] = r.HSNCode,
                    ["Qty"] = r.QtyReq,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = null,
                    ["CostCenterId"] = r.CostId,

                    ["DueDate"] = r.DueDate == DateTime.MinValue
                         ? string.Empty
                         : r.DueDate.ToString("dd/MM/yyyy"),

                    ["CostCenterName"] = r.ProjectNo ?? string.Empty
                }).ToList();


            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching enquiry details for VendorCode: {VendorCode}");
                throw new InvalidOperationException("Failed to retrieve enquiry details. Please try again.");
            }
        }
        public async Task<List<EnquiryPurchaseSubVM>> GetEnqSubByEnquiryIdAsync(int enqId)
        {
            try
            {
                var subs = await _unitOfWork.EnquiryPurchaseSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.CostCenter)
                    .Where(s => s.EnquiryId == enqId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<EnquiryPurchaseSubVM>>(subs);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in GetEnqSubByEnquiryIdAsync for EnquiryId: {enqId}");
                throw;
            }
        }
        public async Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId)
        {
            try
            {
                var enquirySubIds = await _unitOfWork.EnquiryPurchaseSubs
                    .GetQueryable()
                    .Where(s => s.EnquiryId == enquiryId)
                    .Select(s => s.EnquirySubId)
                    .ToListAsync();

                if (!enquirySubIds.Any())
                    return false;

                return await _unitOfWork.MfgQuoteSubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefEnqSubId.HasValue && enquirySubIds.Contains(qs.RefEnqSubId.Value));
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in HasAnyQuotationTransactionMadeAsync for EnquiryId: {enquiryId}");
                throw;
            }
        }
        public async Task<(decimal Qty, decimal BalQty)> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId)
        {
            try
            {
                var result = await _unitOfWork.EnquiryPurchaseVendorSubs
                   .GetQueryable()
                   .Where(q => q.EnquirySubId == subEnqId)
                   .GroupBy(x => 1)
                   .Select(g => new
                   {
                       Qty = g.Sum(x => (decimal?)x.Qty) ?? 0,
                       BalQty = g.Sum(x => (decimal?)x.BalQty) ?? 0
                   })
                   .FirstOrDefaultAsync();

                if (result == null)
                    return (0, 0);

                return (result.Qty, result.BalQty);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in GetEnqSubItemDetailByEnqSubIdAsync for SubEnqId: {subEnqId}");
                throw;
            }
        }

        #endregion
        public async Task<bool> DeleteEnquiryIdAsync(int EnquirySubId, int enquiryId, int matReqSubId)
        {
            try
            {
                var oldItem = await _unitOfWork.EnquiryPurchaseSubs.GetQueryable()
                    .Include(x => x.EnquiryPurchase)
                    .FirstOrDefaultAsync(x => x.EnquirySubId == EnquirySubId && x.EnquiryId == enquiryId);

                if (oldItem != null)
                {
                   
                    if (oldItem.RefMReqSubId == matReqSubId)
                    {
                        var qtyToRestore = oldItem.Qty ?? 0;
                       
                        await RestoreOldMaterialReqSubBalQtyByID(matReqSubId, qtyToRestore);
                    }
                    await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(oldItem.EnquirySubId);
                    await _unitOfWork.SaveAsync();

                    await _loggingService.LogUserAction(

                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "EnquiryPurchases List",
                        action: $"Deleted EnquiryPurchases: {oldItem.Item}",
                        additionalInfo: $"Enquiry Id: {oldItem.EnquiryId}");
                }



                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error deleting Row Item In enquiry purchasesub with Id: {enquiryId}");
                return false;
            }
        }
  
        public async Task<EnquiryPurchase?> GetEnquiryAsync(int enquiryId)
        {
            try
            {
                var enquiry = await _unitOfWork.EnquiryPurchases.GetAsync(enquiryId);
                if (enquiry == null)
                    return null;

                var subItems = await _unitOfWork.EnquiryPurchaseSubs
                    .FindAsync(s => s.EnquiryId == enquiryId);

                enquiry.EnquiryPurchaseSub = subItems.ToList();

                return enquiry;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to get GetEnquiryAsync in EnquirySales from EnquirySalesService with EnquiryId: {enquiryId}");
                return null;
            }
        }
        public async Task RestoreOldMaterialReqSubBalQtyByID(int matReqSubId, decimal qtyToAdd)
        {
            var existing = await _unitOfWork.MaterialReqSubs
                .FirstOrDefaultAsync(m => m.MreqSubId == matReqSubId);

            if (existing != null)
            {
                existing.BalQty += qtyToAdd;

                await _unitOfWork.MaterialReqSubs.UpdateAsync(existing);
                await _unitOfWork.SaveAsync();
            }

            var totalBalQty = await _unitOfWork.MaterialReqSubs
                            .GetQueryable()
                            .Where(e => e.MreqId == existing.MreqId)
                            .SumAsync(e => e.BalQty);

            var MaterilaReq = await _unitOfWork.MaterialReqs.GetAsync(existing.MreqId);
            if (MaterilaReq != null)
            {
                MaterilaReq.PRTally = (totalBalQty == 0);
                await _unitOfWork.MaterialReqs.UpdateAsync(MaterilaReq);
                await _unitOfWork.SaveAsync();

            }
        }

        public async Task UpdateOldMaterialReqSubBalQtyByID(int matReqSubId, decimal qtyToAdd)
        {
            var existing = await _unitOfWork.MaterialReqSubs
                .FirstOrDefaultAsync(m => m.MreqSubId == matReqSubId);

            if (existing != null)
            {
                existing.BalQty -= qtyToAdd;

                await _unitOfWork.MaterialReqSubs.UpdateAsync(existing);
                await _unitOfWork.SaveAsync();
            }

            var totalBalQty = await _unitOfWork.MaterialReqSubs
                          .GetQueryable()
                          .Where(e => e.MreqId == existing.MreqId)
                          .SumAsync(e => e.BalQty);

            var MaterilaReq = await _unitOfWork.MaterialReqs.GetAsync(existing.MreqId);
            if (MaterilaReq != null)
            {
                MaterilaReq.PRTally = (totalBalQty == 0);
                await _unitOfWork.MaterialReqs.UpdateAsync(MaterilaReq);
                await _unitOfWork.SaveAsync();

            }
        }
        public async Task RestoreOldMaterialReqSubBalQty(int enquiryId)
        {
            try
            {
                var oldEnquiry = await GetEnquiryAsync(enquiryId);
                if (oldEnquiry == null || oldEnquiry.EnquiryPurchaseSub == null) return;

            
                    var oldMatReqSubIds = oldEnquiry.EnquiryPurchaseSub
                    .Where(x => x.RefMReqSubId.HasValue && x.RefMReqSubId.Value > 0)
                    .Select(x => x.RefMReqSubId.Value)
                    .Distinct()
                    .ToList();

                    if (!oldMatReqSubIds.Any())
                        return;

                    var materialReqSubs = await _unitOfWork.MaterialReqSubs.GetQueryable()
                        .Where(m => oldMatReqSubIds.Contains(m.MreqSubId)).ToListAsync();

                    var affectedMreqIds = new HashSet<int>();

                    foreach (var sub in oldEnquiry.EnquiryPurchaseSub)
                    {
                        var existing = materialReqSubs.FirstOrDefault(m => m.MreqSubId == sub.RefMReqSubId);
                        if (existing != null)
                        {

                            var qtyToAdd = sub.Qty ?? 0;

                            existing.BalQty += qtyToAdd;

                            affectedMreqIds.Add(existing.MreqId);

                            await _unitOfWork.MaterialReqSubs.UpdateAsync(existing);
                        }
                    }

                    await _unitOfWork.SaveAsync();

                    foreach (var mreqId in affectedMreqIds)
                    {
                        var totalBalQty = await _unitOfWork.MaterialReqSubs
                            .GetQueryable()
                            .Where(e => e.MreqId == mreqId)
                            .SumAsync(e => e.BalQty);

                        var materialReq = await _unitOfWork.MaterialReqs.GetAsync(mreqId);
                        if (materialReq != null)
                        {
                            materialReq.PRTally = (totalBalQty == 0);
                            await _unitOfWork.MaterialReqs.UpdateAsync(materialReq);
                        }
                    }
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error RestoreOldMaterialReqSubBalQty: {enquiryId}");
                throw new InvalidOperationException("Failed to RestoreOldMaterialReqSubBalQty");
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

                    rate = await (from qs in _unitOfWork.EnquiryPurchaseSubs.GetQueryable()
                                  join q in _unitOfWork.EnquiryPurchases.GetQueryable() on qs.EnquiryId equals q.EnquiryId
                                  where qs.ItemId == itemId && q.VendorCode == VendorCode
                                  orderby q.EnquiryId descending
                                  select qs.UnitPrice)
                                 .FirstOrDefaultAsync();

                    if (rate == 0)
                    {
                        rate = await (from qs in _unitOfWork.EnquiryPurchaseSubs.GetQueryable()
                                      where qs.ItemId == itemId
                                      orderby qs.EnquirySubId descending
                                      select qs.UnitPrice)
                                     .FirstOrDefaultAsync();
                    }

                    if (rate == 0)
                    {
                        rate = await (from isub in _unitOfWork.ItemSubs.GetQueryable()
                                      where isub.ItemId == itemId && isub.VendorId == VendorCode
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
                await _loggingService.LogDeveloperError(ex, $"Error fetching bulk last unit prices for VendorCode: {VendorCode}");
                throw new InvalidOperationException("Failed to fetch last unit prices. Please try again.");
            }
        }
        public async Task<(bool CanDelete, string Message)> CanRemoveEnquiryAsync(int EnquiryId ,int enqsubid)
        {
            try
            {
                var enquirySubIds = await _unitOfWork.EnquiryPurchases
                                     .GetQueryable()
                                     .Where(s => s.EnquiryId == EnquiryId)
                                     .SelectMany(s => s.EnquiryPurchaseSub.Select(sub => sub.EnquirySubId))
                                     .ToListAsync();

                if (!enquirySubIds.Any())
                    return (true, "Purchase Enquiry can be safely deleted.");


                bool Quotation = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .AnyAsync(qs => enquirySubIds.Contains(qs.RefEnqSubId));

                if (Quotation)
                    return (false, "Cannot delete this Enquiry  as a some transaction Made.");

                            var sums = await (
                                             from sub in _unitOfWork.EnquiryPurchaseVendorSubs.GetQueryable()
                                             where sub.EnquirySubId == enqsubid
                                             group sub by 1 into g
                                             select new
                                             {
                                                 TotalQty = g.Sum(s => (decimal?)s.Qty) ?? 0,
                                                 TotalBalQty = g.Sum(s => (decimal?)s.BalQty) ?? 0
                                             }
                                         ).FirstOrDefaultAsync();

                bool hasPurchPo = sums != null && sums.TotalQty == sums.TotalBalQty;

                if (!hasPurchPo)
                    return (false, "Cannot delete this Enquiry as some transactions have been made.");

                var enquiry = await _unitOfWork.EnquiryPurchases
                               .GetQueryable()
                               .Where(e => e.EnquiryId == EnquiryId)
                               .Select(e => new
                               {
                                   e.EnquiryId,
                                   e.Cancel,
                                   e.EnquiryShortClose,
                                   SubItems = e.EnquiryPurchaseSub.Select(s => new
                                   {
                                       s.EnquirySubId,
                                       s.ItemCancel
                                   }).ToList()
                               })
                               .FirstOrDefaultAsync();


                if (enquiry == null)
                    return (false, "Enquiry not found.");


                if (enquiry.Cancel || enquiry.EnquiryShortClose)
                    return (false, "Main Enquiry is already cancelled or short Close and cannot be deleted.");

                if (enquiry.SubItems.Any(s => s.ItemCancel))
                    return (false, "Some Enquiry items are cancelled and cannot be deleted.");


                if (enquiry.SubItems.Any())
                    return (true, "Purchase Enquiry can be safely deleted (no sub-items).");


                return (true, "Enquiry can be safely deleted.");

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in CanDeleteEnquiryAsync for EnquiryId: {EnquiryId}");
                throw new Exception("Error checking Purchase Enquiry  delete eligibility", ex);
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteEnquiryAsync(int EnquiryId)
        {
            try
            {
                var enquirySubIds = await _unitOfWork.EnquiryPurchases
                                     .GetQueryable()
                                     .Where(s => s.EnquiryId == EnquiryId)
                                     .SelectMany(s => s.EnquiryPurchaseSub.Select(sub => sub.EnquirySubId))
                                     .ToListAsync();

                if (!enquirySubIds.Any())
                    return (true, "Purchase Enquiry can be safely deleted.");

            
                bool Quotation = await _unitOfWork.PurchaseQuotesSubs
                    .GetQueryable()
                    .AnyAsync(qs => enquirySubIds.Contains(qs.RefEnqSubId));

                if (Quotation)
                    return (false, "Cannot  Cancel/delete this Enquiry  as a some transaction Made.");

                var sums = await (from sub in _unitOfWork.EnquiryPurchaseVendorSubs.GetQueryable()
                                  join enq in _unitOfWork.EnquiryPurchases.GetQueryable()
                                      on sub.EnquiryId equals enq.EnquiryId
                                  where enq.EnquiryId == EnquiryId
                                  group sub by 1 into g
                                  select new
                                  {
                                      TotalQty = g.Sum(s => s.Qty),
                                      TotalBalQty = g.Sum(s => s.BalQty)
                                  })
                   .FirstOrDefaultAsync();

                bool hasPurchPo = sums != null && sums.TotalQty == sums.TotalBalQty;

                if (!hasPurchPo)
                    return (false, "Cannot cancel/delete this Enquiry  as a some transaction Made.");

                var enquiry = await _unitOfWork.EnquiryPurchases
                               .GetQueryable()
                               .Where(e => e.EnquiryId == EnquiryId)
                               .Select(e => new
                               {
                                   e.EnquiryId,
                                   e.Cancel, 
                                   SubItems = e.EnquiryPurchaseSub.Select(s => new
                                   {
                                       s.EnquirySubId,
                                       s.ItemCancel 
                                   }).ToList()
                               })
                               .FirstOrDefaultAsync();

               
                if (enquiry == null)
                    return (false, "Enquiry not found.");

               
                if (enquiry.Cancel)
                    return (false, "Main Enquiry is already cancelled and cannot be deleted.");

                if (enquiry.SubItems.Any(s => s.ItemCancel))
                    return (false, "Some Enquiry items are cancelled and cannot be deleted.");

               
                if (enquiry.SubItems.Any())
                    return (true, "Purchase Enquiry can be safely deleted (no sub-items).");


                return (true, "Enquiry can be safely deleted.");

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in CanDeleteEnquiryAsync for EnquiryId: {EnquiryId}");
                throw new Exception("Error checking Purchase Enquiry  delete eligibility", ex);
            }
        }
        
        public async Task UpdateItemCancelAsync(EnquiryPurchaseSubVM subItem)
        {
            if (subItem == null)
                throw new ArgumentNullException(nameof(subItem), "Subitem cannot be null.");

            if (subItem.EnquirySubId == 0)
                throw new ArgumentException("Cannot update unsaved subitem.");

            try
            {
                var entity = await _unitOfWork.EnquiryPurchaseSubs
                    .FirstOrDefaultAsync(x => x.EnquirySubId == subItem.EnquirySubId);

                if (entity == null)
                    throw new KeyNotFoundException($"Subitem with PoSubId {subItem.EnquirySubId} not found.");

                if (entity.ItemCancel == false)
                {

                    if (entity.RefMReqSubId > 0)
                    {

                        await RestoreOldMaterialReqSubBalQtyByID(entity.RefMReqSubId ?? 0, entity.Qty??0);
                    }
                }
                else
                {
                    if (entity.RefMReqSubId > 0)
                    {
                        await UpdateOldMaterialReqSubBalQtyByID(entity.RefMReqSubId ?? 0, entity.Qty ?? 0);
                    }
                }

                entity.ItemCancel = subItem.ItemCancel;
                entity.CancellationRemarksItem = subItem.CancellationRemarksItem;
                await _unitOfWork.EnquiryPurchaseSubs.UpdateAsync(entity);

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in UpdateItemCancelAsync for ItemCode {subItem.ItemCode}");
                throw;
            }
        }
        public async Task<(List<EnquiryPurchaseVM> EnquiryPurchase, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            var query = _unitOfWork.EnquiryPurchases
                         .GetQueryable()
                         .AsSplitQuery()
                         .Include(e => e.Vendor)
                         .Include(e => e.EnquiryPurchaseVendor)
                             .ThenInclude(v => v.Vendor)
                         .Include(e => e.EnquiryPurchaseVendor)
                         .Include(v => v.EnquiryPurchaseVendorSubs)
                         .Include(e => e.EnquiryPurchaseSub)
                             .ThenInclude(s => s.Item)
                         .Include(e => e.EnquiryPurchaseSub)
                             .ThenInclude(s => s.CostCenter)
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
                        query = EnquiryPurchaseFilterBuilder.ApplyFilter(query, f.Key, f.Value);
                    }
                }
            }


            if (!string.IsNullOrEmpty(status))
            {

                var completedIds = await _unitOfWork.EnquiryPurchaseVendorSubs
                    .GetQueryable()
                    .Where(s => s.ItemStatus.Contains("PO"))
                    .Select(s => s.EnquiryId)
                    .Distinct()
                    .ToListAsync();

                if (status == "Completed")
                {
                    query = query.Where(x => completedIds.Contains(x.EnquiryId));
                }
                else if (status == "Pending")
                {
                    query = query.Where(x =>
                        !completedIds.Contains(x.EnquiryId) &&
                        x.Cancel == false);
                }
                else if (status == "Cancelled")
                {
                    query = query.Where(x => x.Cancel == true);
                }
                else if (status == "Short Close")
                {
                    query = query.Where(x => x.EnquiryShortClose == true);
                }
            }

            var total = await query.CountAsync();

            var list = await query
                .OrderByDescending(x => x.EnquiryId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

           
            var vmList = _mapper.Map<List<EnquiryPurchaseVM>>(list);

            foreach (var vm in vmList)
            {
                var pendingExists = await _unitOfWork.EnquiryPurchaseVendorSubs
                .GetQueryable()
                .AnyAsync(s => s.EnquiryId == vm.EnquiryId && (s.ItemStatus == "ShortClose" || s.ItemStatus == "PO"));

                vm.ItemStatus = pendingExists ? "Completed" : "Pending";

                bool pendingExist = await _unitOfWork.EnquiryPurchaseVendors
                                  .GetQueryable()
                                  .AnyAsync(s => s.EnquiryId == vm.EnquiryId && (s.EnquiryShortClose == true));

                vm.EnquiryShortClose = pendingExist;
            }
            return (vmList, total);
        }

        public static class EnquiryPurchaseFilterBuilder
        {
            public static IQueryable<EnquiryPurchase> ApplyFilter(
                IQueryable<EnquiryPurchase> query, string field, object value)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return query;

                string val = value.ToString().Trim();

                switch (field)
                {
                    case "EnquiryNo":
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
                                (string.IsNullOrEmpty(part1) || x.EnquiryNo.StartsWith(part1)) &&
                                (string.IsNullOrEmpty(part2) || x.Suffix.Contains(part2))
                            );
                        }


                    case "VendorName":
                        return query.Where(x => x.Vendor.VendorName.Contains(val));


                    case "ItemName":
                        return query.Where(x => x.EnquiryPurchaseSub
                            .Any(s => s.Item.ItemName.Contains(val)));

                    case "ItemCode":
                        return query.Where(x => x.EnquiryPurchaseSub
                            .Any(s => s.Item.ItemCode.Contains(val)));

                    case "FromDate":
                        return query.Where(x => x.EnquiryDate >= DateTime.Parse(value.ToString()));

                    case "ToDate":
                        return query.Where(x => x.EnquiryDate <= DateTime.Parse(value.ToString()));


                    case "Status":
                        return ApplyStatusFilter(query, val);
                }

                return query;
            }

            private static IQueryable<EnquiryPurchase> ApplyStatusFilter(
                IQueryable<EnquiryPurchase> query, string status)
            {
                return status switch
                {
                    "Completed" => query.Where(x => x.EnquiryTally == true),
                    "Pending" => query.Where(x => x.EnquiryTally == false && x.Cancel == false),
                    "Cancelled" => query.Where(x => x.Cancel == true),
                    _ => query
                };
            }
        }

    }

}
