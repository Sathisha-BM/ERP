using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchOrSubConEnquiryService;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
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

        public async Task<EnquiryPurchaseVM?> GetEnquiryDetailsByEnqIdAsync(int enquiryId)
        {
            try
            {
                var entity = await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .Include(q => q.EnquiryPurchaseSub)
                        .ThenInclude(s => s.Item)
                    .Include(q => q.EnquiryPurchaseSub)
                        .ThenInclude(s => s.CostCenter)
                    .Include(q => q.Vendor)
                        .ThenInclude(c => c.VendorContacts)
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

            foreach (var sub in enquirySubItems)
            {
                var existing = materialReqSubs.FirstOrDefault(m => m.MreqSubId == sub.RefMReqSubId);

                if (existing != null)
                {
                    existing.BalQty -= sub.Qty ?? 0;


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


        }


        public async Task<EnquiryPurchaseVM> UpsertEnquiryPurchaseAsync(EnquiryPurchaseVM enquiryPurchaseVM)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                EnquiryPurchase entity;

                if (enquiryPurchaseVM.EnquiryId == 0)
                {
                    // INSERT
                    entity = _mapper.Map<EnquiryPurchase>(enquiryPurchaseVM);

                    if (await IsDuplicateEnquiryNoAsync(entity.EnquiryNo, entity.EnquiryId, entity.VendorCode))
                        throw new InvalidOperationException("Enquiry No already exists.");

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.EnquiryPurchaseSub = enquiryPurchaseVM.EnquiryPurchaseSubVMs
                        .Select(s => _mapper.Map<EnquiryPurchaseSub>(s))
                        .ToList();

                    await _unitOfWork.EnquiryPurchases.CreateAsync(entity);
                    await UpdateMaterialReqSubBalQty(enquiryPurchaseVM.EnquiryPurchaseSubVMs);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Enquiry Created by {currentUser}. Enquiry Number: {entity.EnquiryNo}");


                }
                else
                {
                    // UPDATE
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

                    await HandleChildUpdatesAsync(entity, enquiryPurchaseVM.EnquiryPurchaseSubVMs, changes);
                    await _unitOfWork.EnquiryPurchases.UpdateAsync(entity);
                    await UpdateMaterialReqSubBalQty(enquiryPurchaseVM.EnquiryPurchaseSubVMs);
                }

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

        private async Task HandleChildUpdatesAsync(EnquiryPurchase existingEnquiry, List<EnquiryPurchaseSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingEnquiry.EnquiryPurchaseSub.Select(s => s.EnquirySubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.EnquirySubId).ToHashSet();
            await RestoreOldMaterialReqSubBalQty(existingEnquiry.EnquiryId);
            // Delete removed children
            foreach (var sub in existingEnquiry.EnquiryPurchaseSub.Where(s => !incomingSubIds.Contains(s.EnquirySubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - EnquirySubId: {sub.EnquirySubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(sub.EnquirySubId);
                await _unitOfWork.SaveAsync();

            }

            // Add or update children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.EnquirySubId == 0)
                {
                    var newSub = _mapper.Map<EnquiryPurchaseSub>(subVM);
                    newSub.EnquiryId = existingEnquiry.EnquiryId;
                    await _unitOfWork.EnquiryPurchaseSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();
                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");

                }
                else
                {
                    var existingSub = existingEnquiry.EnquiryPurchaseSub.FirstOrDefault(s => s.EnquirySubId == subVM.EnquirySubId);
                    if (existingSub != null)
                    {
                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");
                        _mapper.Map(subVM, existingSub);

                    }
                }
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
            try
            {
                return await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .Include(e => e.Vendor)
                    .OrderByDescending(c => c.EnquiryId)
                    .ProjectTo<EnquiryPurchaseVM>(_mapper.ConfigurationProvider)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Failed to get all EnquirySales");
                throw;
            }
        }

        public async Task<bool> DeleteEnquiryAsync(int enquiryId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var enquiry = await _unitOfWork.EnquiryPurchases
                    .GetQueryable()
                    .Include(e => e.EnquiryPurchaseSub)
                    .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);

                if (enquiry == null) return false;

                var changes = new StringBuilder();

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

                    // Unassign Cost Center if assigned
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

                    // Delete Subitem
                    await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(entity.EnquirySubId);
                    await _unitOfWork.SaveAsync();

                    // Log deletion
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
                    // Not persisted → remove from VM only
                    enquiry.EnquiryPurchaseSubVMs.Remove(subitem);
                    return;
                }

                // Resequence remaining subitems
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
                                           (es.ItemCancel == false || es.ItemCancel == null) 
                                    select new
                                    {
                                        es.MreqSubId,
                                        e.MReqNo,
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
                                        es.CostCenter.CostCenterName


                                    }).ToListAsync();

                return result.Select(r => new Dictionary<string, object>
                {
                    ["Selected"] = false,
                    ["MatReqSubId"] = r.MreqSubId,
                    ["MreqNo"] = r.MReqNo,
                    ["MreqDate"] = r.MreqDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit,
                    ["HSNCODE"] = r.HSNCode,
                    ["Qty"] = r.QtyReq,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = null,
                    ["CostCenterId"] = r.CostId,
                    ["DueDate"] = r.DueDate,
                    ["CostCenterName"] = r.CostCenterName ?? string.Empty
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

        public async Task<EnquiryPurchaseSub?> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId)
        {
            if (subEnqId <= 0)
                return null;

            try
            {
                return await _unitOfWork.EnquiryPurchaseSubs.GetAsync(subEnqId);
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
                var oldItem = await _unitOfWork.EnquiryPurchaseSubs
                    .FirstOrDefaultAsync(x => x.EnquirySubId == EnquirySubId && x.EnquiryId == enquiryId);

                if (oldItem != null)
                {
                    // If this row has a linked MatReqSub, restore its balance qty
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
        public async Task<bool> DeleteEnquiryIdAsync(int slno, int enquiryId)
        {
            try
            {
                var oldItem = await _unitOfWork.EnquiryPurchaseSubs
                .FirstOrDefaultAsync(x => x.SlNo == slno && x.EnquiryId == enquiryId);
                if (oldItem != null)
                {
                    await RestoreOldMaterialReqSubBalQty(oldItem.EnquiryId);
                    await _unitOfWork.EnquiryPurchaseSubs.DeleteAsync(oldItem.EnquirySubId);
                    await _unitOfWork.SaveAsync();

                    await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquiryPurchases List",
                    action: $"Deleted EnquiryPurchases: {oldItem.Item}",
                    additionalInfo: $"Enquiry Id: {oldItem.EnquiryId}"
                  );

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

                // Load sub-items separately
                var subItems = await _unitOfWork.EnquiryPurchaseSubs
                    .FindAsync(s => s.EnquiryId == enquiryId);

                // Assign sub-items to main entity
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
        }


        public async Task RestoreOldMaterialReqSubBalQty(int enquiryId)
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


            foreach (var sub in oldEnquiry.EnquiryPurchaseSub)
            {
                var existing = materialReqSubs.FirstOrDefault(m => m.MreqSubId == sub.RefMReqSubId);
                if (existing != null)
                {

                    var qtyToAdd = sub.Qty ?? 0;

                    existing.BalQty += qtyToAdd;

                    await _unitOfWork.MaterialReqSubs.UpdateAsync(existing);
                }
            }

            await _unitOfWork.SaveAsync();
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
    }

}
