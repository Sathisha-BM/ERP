using AutoMapper;
using AutoMapper.QueryableExtensions;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.FeasibilityVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MudBlazor.Icons;

namespace IQSMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class EnquirySalesService : IEnquirySalesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly ICommonService _commonService;
        private readonly IMapper _mapper;

        public EnquirySalesService(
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
        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
            => await _commonService.SearchCustomersAsync(searchText);
        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);

        #endregion

        #region Enquiry Operations


        public async Task<EnquirySalesVM?> GetEnquiryDetailsByEnqIdAsync(int enquiryId)
        {
            try
            {
                var entity = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(q => q.EnquirySalesSub)
                        .ThenInclude(s => s.Item)
                    .Include(q => q.EnquirySalesSub)
                        .ThenInclude(s => s.CostCenter)
                    .Include(q => q.Customer)
                        .ThenInclude(c => c.ContactPersons)
                    .FirstOrDefaultAsync(q => q.EnquiryId == enquiryId);

                return _mapper.Map<EnquirySalesVM?>(entity);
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
                var prefix = await _unitOfWork.EnquirySaless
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

        public async Task<EnquirySalesVM> UpsertEnquirySalesAsync(EnquirySalesVM vm)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                EnquirySales entity;

                if (vm.EnquiryId == 0)
                {
                    // INSERT
                    entity = _mapper.Map<EnquirySales>(vm);

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.EnquirySalesSub = vm.EnquirySalesSubVM
                        .Select(s => _mapper.Map<EnquirySalesSub>(s))
                        .ToList();

                    await _unitOfWork.EnquirySaless.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Enquiry Created by {currentUser}. Enquiry Number: {entity.EnquiryNo}");

                    foreach (var subvm in vm.EnquirySalesSubVM)
                        await UpdateCostCenterAssignmentAsync(subvm.CostCenterId, true, changes);
                }
                else
                {
                    // UPDATE
                    entity = await _unitOfWork.EnquirySaless
                        .GetQueryable()
                        .Include(e => e.EnquirySalesSub)
                        .FirstOrDefaultAsync(e => e.EnquiryId == vm.EnquiryId)
                        ?? throw new InvalidOperationException("Enquiry not found.");

                    var parentChanges = GetPropertyChanges(entity, vm);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(vm, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, vm.EnquirySalesSubVM, changes);

                }
                await _unitOfWork.SaveAsync();

                await UpdateEnquiryTallyStatusAsync(vm.EnquiryId);

                await transaction.CommitAsync();

                await LogChangesAsync(changes, vm.EnquiryId == 0 ? "Enquiry Sales Created" : "Enquiry Sales Updated");

                // Return updated entity
                var savedEntity = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(e => e.EnquirySalesSub).ThenInclude(s => s.Item)
                    .Include(e => e.EnquirySalesSub).ThenInclude(s => s.CostCenter)
                    .Include(e => e.Customer)
                    .FirstOrDefaultAsync(e => e.EnquiryId == entity.EnquiryId);

                return _mapper.Map<EnquirySalesVM>(savedEntity!);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Error in UpsertEnquirySalesAsync for EnquiryId: {vm.EnquiryId}");
                throw;
            }
        }

        private async Task HandleChildUpdatesAsync(EnquirySales existingEnquiry, List<EnquirySalesSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingEnquiry.EnquirySalesSub.Select(s => s.EnquirySubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.EnquirySubId).ToHashSet();

            foreach (var sub in existingEnquiry.EnquirySalesSub.Where(s => !incomingSubIds.Contains(s.EnquirySubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - EnquirySubId: {sub.EnquirySubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.EnquirySalesSubs.DeleteAsync(sub.EnquirySubId);
                await _unitOfWork.SaveAsync();
                await UpdateCostCenterAssignmentAsync(sub.CostCenterId, false, changes);
            }

            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.EnquirySubId == 0)
                {
                    var newSub = _mapper.Map<EnquirySalesSub>(subVM);
                    newSub.EnquiryId = existingEnquiry.EnquiryId;
                    await _unitOfWork.EnquirySalesSubs.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();
                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}, Qty: {subVM.Qty}");
                    await UpdateCostCenterAssignmentAsync(subVM.CostCenterId, true, changes);
                }
                else
                {
                    var existingSub = existingEnquiry.EnquirySalesSub.FirstOrDefault(s => s.EnquirySubId == subVM.EnquirySubId);
                    if (existingSub != null)
                    {
                        if(existingSub.CostCenterId != subVM.CostCenterId)
                        {
                            await UpdateCostCenterAssignmentAsync(existingSub.CostCenterId, false, changes);
                        }

                        var subChanges = GetPropertyChanges(existingSub, subVM);
                        if (!string.IsNullOrEmpty(subChanges))
                            changes.AppendLine($"Child Updated - ItemCode {subVM.ItemCode}:\n{subChanges}");
                        _mapper.Map(subVM, existingSub);
                        await UpdateCostCenterAssignmentAsync(subVM.CostCenterId, true, changes);
                    }
                }
            }
        }

        private async Task UpdateCostCenterAssignmentAsync(int? costCenterId, bool assign, StringBuilder changes)
        {
            if (!costCenterId.HasValue) return;

            var cost = await _unitOfWork.CostCenters.GetAsync(costCenterId.Value);
            if (cost != null && cost.AssToEnq != assign)
            {
                cost.AssToEnq = assign;
                await _unitOfWork.CostCenters.UpdateAsync(cost);
                await _unitOfWork.SaveAsync();
                changes.AppendLine($"CostCenter Updated - ProjectNo {cost.ProjectNo}: AssToEnq set to '{assign}'");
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
                screen: "Enquiry Sales",
                action: action,
                additionalInfo: changes.ToString()
            );
        }

        public async Task<bool> IsDuplicateEnquiryAsync(string enquiryNo, string suffix,int? enquiryId = null, int? custId = null)
        {
            try
            {
                return await _unitOfWork.EnquirySaless
                    .AnyAsync(e =>
                        e.EnquiryNo == enquiryNo && e.Suffix == suffix &&
                        (!enquiryId.HasValue || e.EnquiryId != enquiryId) &&
                        (!custId.HasValue || e.CustId == custId));
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Failed to check duplicate EnquiryNo '{enquiryNo}'");
                throw;
            }
        }

        public async Task<IEnumerable<EnquirySalesVM>> GetAllEnquirySalesAsync()
        {
            try
            {
                return await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(e => e.Customer)
                    .OrderByDescending(c => c.EnquiryId)
                    .ProjectTo<EnquirySalesVM>(_mapper.ConfigurationProvider)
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
                var enquiry = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Include(e => e.EnquirySalesSub)
                    .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);

                if (enquiry == null) return false;

                var changes = new StringBuilder();
                foreach (var sub in enquiry.EnquirySalesSub)
                    await UpdateCostCenterAssignmentAsync(sub.CostCenterId, false, changes);

                var deleted = await _unitOfWork.EnquirySaless.DeleteAsync(enquiryId);
                if (!deleted) return false;

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquirySales List",
                    action: $"Deleted EnquirySales: {enquiry.EnquiryNo}",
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

        public async Task<List<EnquiryFeasibilityVM>> GetFeasibilityDetailsByEnqIdAsync(string enquiryNo)
        {
            try
            {
                var entities = await _unitOfWork.EnquiryFeasibilities
               .GetQueryable()
               .Where(q => q.RefEnqNo == enquiryNo)
               .ToListAsync();

                return entities.Select(e => new EnquiryFeasibilityVM
                {
                    RefEnqNo = e.RefEnqNo,
                    RefEnqId = e.RefEnqId,
                    FesId = e.FesId,
                }).ToList();
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Failed to get enquiry details for enquiryNo: {enquiryNo}");
                throw;
            }
        }

        public async Task UpdateItemCancelAndAddorRevertAsync(EnquirySalesSubVM subItem, int enqId)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var subEntity = await _unitOfWork.EnquirySalesSubs.GetQueryable().Where
                                (x => x.EnquirySubId == subItem.EnquirySubId).FirstOrDefaultAsync();

                if (subEntity == null)
                    throw new KeyNotFoundException($"Subitem with EnqSubId {subItem.EnquirySubId} not found.");

                subEntity.ItemCancel = subItem.ItemCancel;
                subEntity.ItemCancelReason = subItem.ItemCancelReason;
                await _unitOfWork.EnquirySalesSubs.UpdateAsync(subEntity);
                await _unitOfWork.SaveAsync();

                await UpdateEnquiryTallyStatusAsync(enqId);

                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "[UpdateItemCancelAndAddorRevertAsync] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Error in UpdateItemCancelAndAddorRevertAsync for ItemCode {subItem.ItemCode}");
                throw new InvalidOperationException("Failed to update Item cancel/revert status. Please contact support.");
            }
        }

        public async Task UpdateEnquiryTallyStatusAsync(int enqId)
        {
            try
            {
                decimal totalBalQty = await _unitOfWork.EnquirySalesSubs
                    .GetQueryable()
                    .Where(x => x.EnquiryId == enqId && !x.ItemCancel)
                    .SumAsync(x => (decimal?)x.BalQty) ?? 0;

                var enquiry = await _unitOfWork.EnquirySaless.GetAsync(enqId);
                if (enquiry == null)
                    return;

                enquiry.EnquiryTally = (totalBalQty == 0);

                await _unitOfWork.EnquirySaless.UpdateAsync(enquiry);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"[UpdateEnquiryTallyStatusAsync] Error updating EnquiryId {enqId}");
                throw new InvalidOperationException("Failed to update Enquiry Tally status. Please contact support.");
            }
        }

        public async Task DeleteEnqSubItemAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (subitem.EnquirySubId > 0)
                {
                    var entity = await _unitOfWork.EnquirySalesSubs.GetAsync(subitem.EnquirySubId);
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

                    await _unitOfWork.EnquirySalesSubs.DeleteAsync(entity.EnquirySubId);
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
                    enquiry.EnquirySalesSubVM.Remove(subitem);
                    return;
                }

                var remaining = await _unitOfWork.EnquirySalesSubs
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

        public async Task<List<EnquirySalesSubVM>> GetEnqSubByEnquiryIdAsync(int enqId)
        {
            try
            {
                var subs = await _unitOfWork.EnquirySalesSubs
                    .GetQueryable()
                    .Include(s => s.Item)
                    .Include(s => s.CostCenter)
                    .Where(s => s.EnquiryId == enqId)
                    .OrderBy(s => s.SlNo)
                    .ToListAsync();

                return _mapper.Map<List<EnquirySalesSubVM>>(subs);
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
                var enquirySubIds = await _unitOfWork.EnquirySalesSubs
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

        public async Task<bool> HasAnyEnqFesibilityTransactionMadeAsync(int enquiryId)
        {
            try
            {
                return await _unitOfWork.EnquiryFeasibilities
                    .GetQueryable()
                    .AnyAsync(qs => qs.RefEnqId == enquiryId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    $"Error in HasAnyEnqFesibilityTransactionMadeAsync for EnquiryId: {enquiryId}"
                );
                throw;
            }
        }


        public async Task<EnquirySalesSub?> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId)
        {
            if (subEnqId <= 0)
                return null;

            try
            {
                return await _unitOfWork.EnquirySalesSubs.GetAsync(subEnqId);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in GetEnqSubItemDetailByEnqSubIdAsync for SubEnqId: {subEnqId}");
                throw;
            }
        }

        public async Task UpdatedCancelStatusAndAddOrRevertQty(EnquirySalesVM enquirySalesVM)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingEnq = await _unitOfWork.EnquirySaless.GetAsync(enquirySalesVM.EnquiryId);
                if (existingEnq == null)
                    throw new InvalidOperationException("Sales Enquiry not found.");

                var subs = await _unitOfWork.EnquirySaless
                    .GetQueryable()
                    .Where(s => s.EnquiryId == enquirySalesVM.EnquiryId)
                    .ToListAsync();

                existingEnq.Cancel = enquirySalesVM.Cancel;
                existingEnq.CancelReason = enquirySalesVM.CancelReason;

                await _unitOfWork.EnquirySaless.UpdateAsync(existingEnq);
                await _unitOfWork.SaveAsync();
                
                await transaction.CommitAsync();
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Validation issue");
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, "[UpdatedCancelStatusAndAddOrRevertQty] Unexpected error");
                throw new InvalidOperationException("Failed to update cancel/revert status. Please contact support.");
            }
        }


        #endregion


    }

}
