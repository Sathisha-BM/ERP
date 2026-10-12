using AutoMapper;
using AutoMapper.QueryableExtensions;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.MfgInvVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.RiskAnalysisReportViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.SalesService
{
    public class RiskAnalysisReportService : IRiskAnalysisReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private object   _context;
        private readonly IMapper _mapper;

        private readonly IReportExecutor _report;

        public RiskAnalysisReportService(
           IUnitOfWork unitOfWork,
           CurrentUserService userService,
           ICommonService commonService,
           ILoggingService logs, IMapper mapper, IReportExecutor report)
        {

            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _unitOfWork = unitOfWork;
            _logs = logs;
            _report = report;
            _mapper = mapper;
        }
        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
       => await _commonService.GetItemByItemIdAsync(itemId);
        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
          => await _commonService.GetCustomerByIdAsync(custId);
        public Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType)
            => _commonService.GetCorrespondenceAttachmentsCountAsync(refId, refType);
        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
        {
            return await _commonService.SearchCustomersAsync(searchText);
        }

        public async Task<IEnumerable<string>> ToGetActiveUsers()
        {
            try
            {
                return await _commonService.GetAllActiveUserNamesAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Failed to get active users");
                throw;
            }
        }
        public async Task<IEnumerable<MfgPoVM>> GetAvailableSalesPoAsync(int custId)
        {
            try
            {

                var subs = _unitOfWork.MfgPoSubs.GetQueryable();
                var riskSubs = _unitOfWork.RiskAnalysisReportSub.GetQueryable();

                var result = await (
                    from pos in _unitOfWork.MfgPos.GetQueryable()
                    where pos.PoTally == false
                          && pos.CustId == custId
                          && subs.Any(sub =>
                                 sub.PoId == pos.PoId
                                 && !riskSubs.Any(risk =>
                                        risk.RefPoSubId == sub.PoSubId))
                    select new MfgPoVM
                    {
                        PoId = pos.PoId,
                        PONo = pos.PONo + pos.Suffix,
                        //PONo = pos.PONo,
                        Suffix = pos.Suffix,

                        MfgPOSubVMs = (
                            from sub in subs
                            where sub.PoId == pos.PoId
                                  && !riskSubs.Any(risk =>
                                         risk.RefPoSubId == sub.PoSubId)
                            select new MfgPoSubVM
                            {
                                PoSubId = sub.PoSubId,
                                PoId = sub.PoId
                            }
                        ).ToList()
                    }
                ).ToListAsync();

                return result;


                //var EnqSub = _unitOfWork.EnquirySalesSubs.GetQueryable();
                //var riskSubs = _unitOfWork.RiskAnalysisReportSub.GetQueryable();

                //var result = await (
                //    from Enq in _unitOfWork.EnquirySaless.GetQueryable()
                //    where Enq.EnquiryTally == false
                //          && Enq.CustId == custId
                //          && EnqSub.Any(sub =>
                //                 EnqSub.EnquiryId == Enq.EnquiryId
                //                 && !riskSubs.Any(risk =>
                //                        risk.RefEnquirySubId == EnqSub.EnquirySubId))
                //    select new EnquirySalesVM
                //    {
                //        EnquiryId = Enq.EnquiryId,
                //        EnquiryNo = Enq.EnquiryNo + Enq.Suffix,
                //        //PONo = pos.PONo,EnquirySalesSubVM
                //        Suffix = Enq.Suffix,

                //        EnquirySalesSubVM = (
                //            from EnqSub in EnqSub
                //            where EnqSub.EnquiryId == Enq.EnquiryId
                //                  && !riskSubs.Any(risk =>
                //                         risk.RefEnquirySubId == EnqSub.EnquirySubId)
                //            select new EnquirySalesSubVM
                //            {
                //                EnquirySubId = EnqSub.EnquirySubId,
                //                EnquiryId = EnqSub.EnquiryId
                //            }
                //        ).ToList()
                //    }
                //).ToListAsync();

                //return result;


            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error while  GetAvailableEnquiriesAsync");
                throw new InvalidOperationException("Failed to generate GetAvailableEnquiriesAsync number.");
            }
        }
        public async Task<DateTime?> LoadPodetails(int poid)
        {
            return await _unitOfWork.MfgPos.GetQueryable()
                        .AsNoTracking()
                        .Where(p => p.PoId == poid)
                        .Select(p => p.PODate)
                        .FirstOrDefaultAsync();
            
        }

        public async Task<IEnumerable<RiskAnalysisReporSubVM>> LoadPoItems(int poid)
        {
            var result = await
                (
                    from sub in _unitOfWork.MfgPoSubs.GetQueryable().AsNoTracking()

                    join I in _unitOfWork.ItemRepositories.GetQueryable().AsNoTracking()
                        on sub.ItemId equals I.ItemId

                    where sub.PoId == poid

                    select new RiskAnalysisReporSubVM
                    {
                        // From ItemRepositories
                        ItemId = I.ItemId,
                        ItemCode = I.ItemCode,
                        ItemName = I.ItemName,

                        // From MfgPoSubs
                        SlNo= sub.SlNo,
                        Qty = sub.Qty,
                        RefPoSubId =sub.PoSubId
                    }
                ).ToListAsync();

            return result;
        }
        public async Task<RiskAnalysisReporVM> UpsertRiskReportAsync(RiskAnalysisReporVM vm)
        {
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                RiskAnalysisReport entity;
                if (vm.RiskId == 0)
                {
                    entity = _mapper.Map<RiskAnalysisReport>(vm);

                    if (await IsDuplicateEnquiryFeasibilityNoAsync(entity.RiskNo, entity.RiskId, entity.CustId))
                        throw new InvalidOperationException("Risk Analysis Report No already exists.");

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;

                    entity.RiskAnalysisReportSub = vm.RiskAnalysisReporSubVM
                        .Select(s => _mapper.Map<RiskAnalysisReportSub>(s))
                        .ToList();

                    await _unitOfWork.RiskAnalysisReport.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();

                    changes.AppendLine($"Risk Analysis Report Created by {currentUser}. Risk Analysis Report  Number: {entity.RiskNo}");
                }
                else
                {
                    // UPDATE
                    entity = await _unitOfWork.RiskAnalysisReport
                        .GetQueryable()
                        .Include(e => e.RiskAnalysisReportSub)
                        .FirstOrDefaultAsync(e => e.RiskId == vm.RiskId)
                        ?? throw new InvalidOperationException("Risk Analysis Report  not found.");

                    var parentChanges = GetPropertyChanges(entity, vm);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(vm, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    await HandleChildUpdatesAsync(entity, vm.RiskAnalysisReporSubVM.ToList(), changes);
                }
                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await LogChangesAsync(changes, vm.RiskId == 0 ? "Risk Analysis Report  Created" : "Risk Analysis Report   Updated");

                // Return updated entity
                var savedEntity = await _unitOfWork.RiskAnalysisReport
                    .GetQueryable()
                    .Include(e => e.RiskAnalysisReportSub).ThenInclude(s => s.Item)
                    .Include(e => e.Customer)
                    .FirstOrDefaultAsync(e => e.RiskId == entity.RiskId);

                return _mapper.Map<RiskAnalysisReporVM>(savedEntity!);
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Error in UpsertRiskReportAsync for FesId: {vm.RiskId}");
                throw;
            }
        }
        public async Task<bool> IsDuplicateEnquiryFeasibilityNoAsync(string RiskNo, int? RiskId = null, int? custId = null)
        {
            try
            {
                return await _unitOfWork.RiskAnalysisReport
                    .AnyAsync(e =>
                        e.RiskNo == RiskNo &&
                        (!RiskId.HasValue || e.RiskId != RiskId) &&
                        (!custId.HasValue || e.CustId == custId));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to check duplicate Risk Analysis No '{RiskNo}'");
                throw;
            }
        }
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _currentUserService.GetUsernameAsync(),
                Machine: _currentUserService.MachineName,
                IP_Address: _currentUserService.IpAddress,
                screen: "Risk Analysis Report",
                action: action,
                additionalInfo: changes.ToString()
            );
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
        private async Task HandleChildUpdatesAsync(RiskAnalysisReport existingEnquiry, List<RiskAnalysisReporSubVM> incomingSubVMs, StringBuilder changes)
        {
            var existingSubIds = existingEnquiry.RiskAnalysisReportSub.Select(s => s.RiskSubId).ToHashSet();
            var incomingSubIds = incomingSubVMs.Select(s => s.RiskSubId).ToHashSet();

            // Delete removed children
            foreach (var sub in existingEnquiry.RiskAnalysisReportSub.Where(s => !incomingSubIds.Contains(s.RiskSubId)).ToList())
            {
                changes.AppendLine($"Child Deleted - EnquirySubId: {sub.RiskSubId}, Item: {sub.Item?.ItemCode}");
                await _unitOfWork.RiskAnalysisReportSub.DeleteAsync(sub.RiskSubId);
                await _unitOfWork.SaveAsync();

            }

            // Add or update children
            foreach (var subVM in incomingSubVMs)
            {
                if (subVM.RiskSubId == 0)
                {
                    var newSub = _mapper.Map<RiskAnalysisReportSub>(subVM);
                    newSub.RiskId = existingEnquiry.RiskId;
                    await _unitOfWork.RiskAnalysisReportSub.CreateAsync(newSub);
                    await _unitOfWork.SaveAsync();
                    changes.AppendLine($"Child Added - ItemCode: {subVM.ItemCode}");

                }
                else
                {
                    var existingSub = existingEnquiry.RiskAnalysisReportSub.FirstOrDefault(s => s.RiskSubId == subVM.RiskSubId);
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

        public async Task<List<RiskAnalysisMasterVM>> GetMasterAsync()
        {
            return await _unitOfWork.RiskAnalysisMasters
                .GetQueryable()
                .AsNoTracking()
                .Select(ua => new RiskAnalysisMasterVM
                {
                    RiskMasterId = ua.RiskMasterId,
                    Description = ua.Description,
                    ReviewHeaders = ua.ReviewHeaders,
                })
                .Distinct()
                .OrderBy(x => x.RiskMasterId)
                .ToListAsync();
        }
        public async Task<int?> GetPreviousContractReviewIdAsync()
        {
            return await _unitOfWork.RiskAnalysisReport
                .GetQueryable()
                .MaxAsync(x => (int?)x.RiskId);
        }
        public async Task<string?> GetContractReviewjson(int Id)
        {
            try
            {
                var reviewJson = await _unitOfWork.RiskAnalysisReport
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x => x.RiskId == Id)
                    .Select(x => x.RevieJson)
                    .FirstOrDefaultAsync();

                return reviewJson;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    $"GetContractReviewjson Id:({Id})");

                return null;
            }
        }
        public async Task<(List<RiskAnalysisReporVM> enqFesVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.RiskAnalysisReport
                    .GetQueryable()
                    //.Include(x => x.EnquirySales)
                    .Include(x => x.Customer)
                    .Include(x => x.RiskAnalysisReportSub)
                        .ThenInclude(s => s.Item)
                    .AsQueryable();

                if (filters != null)
                {
                    foreach (var filter in filters)
                    {
                        query = RiskReportFilterBuilder.ApplyFilter(query, filter.Key, filter.Value);
                    }
                }

                var totalCount = await query.CountAsync();

                var list = await query
                    .OrderByDescending(x => x.RiskId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<RiskAnalysisReporVM>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in SearchWithDynamicFilterAsync (EnquiryFeasibility)");
                throw new InvalidOperationException("Failed to load manufacturing Enquiry Feasibility list.", ex);
            }
        }
        public static class RiskReportFilterBuilder
        {
            public static IQueryable<RiskAnalysisReport> ApplyFilter(
                IQueryable<RiskAnalysisReport> query,
                string field,
                object value)
            {
                try
                {
                    if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                        return query;

                    string val = value.ToString()!.Trim();

                    switch (field)
                    {
                        case "RiskNo":
                            {
                                string part1 = val;
                                string part2 = string.Empty;

                                int slashIndex = val.IndexOf('/');
                                if (slashIndex > -1)
                                {
                                    part1 = val[..slashIndex].Trim();
                                    part2 = val[(slashIndex + 1)..].Trim();
                                }

                                return query.Where(x => (string.IsNullOrEmpty(part1) || x.RiskNo.StartsWith(part1)));
                                   
                              
                            }
                        case "CustName":
                            return query.Where(x =>
                                x.Customer != null &&
                                x.Customer.CustName.Contains(val));

                        case "ItemName":
                            return query.Where(x =>
                                x.RiskAnalysisReportSub.Any(s =>
                                    s.Item != null &&
                                    s.Item.ItemName.Contains(val)));

                        case "ItemCode":
                            return query.Where(x =>
                                x.RiskAnalysisReportSub.Any(s =>
                                    s.Item != null &&
                                    s.Item.ItemCode.Contains(val)));

                        case "CreatedBy":
                            return query.Where(x =>
                                x.CreatedBy != null &&
                                x.CreatedBy.Contains(val));

                        case "FromDate":
                            if (DateTime.TryParse(val, out var fromDate))
                                return query.Where(x => x.RiskDate >= fromDate.Date);
                            return query;

                        case "ToDate":
                            if (DateTime.TryParse(val, out var toDate))
                                return query.Where(x =>
                                    x.RiskDate <= toDate.Date.AddDays(1).AddTicks(-1));
                            return query;
                    }

                    return query;
                }
                catch
                {
                    return query;
                }
            }


        }
        public async Task<RiskAnalysisReporVM?> GetRiskAnalysisReportDetailsByRiskIdAsync(int RiskId)
        {
            try
            {
                var entity = await _unitOfWork.RiskAnalysisReport
                                 .GetQueryable()
                                 .AsNoTracking()
                                 .Include(e => e.Customer)
                                 .Include(e => e.RiskAnalysisReportSub)
                                     .ThenInclude(s => s.Item)
                                 .Include(e => e.RiskAnalysisReportSub)
                                     .ThenInclude(s => s.MfgPoSub)
                                         .ThenInclude(ps => ps.MfgPo)
                                 .FirstOrDefaultAsync(e => e.RiskId == RiskId);

                return _mapper.Map<RiskAnalysisReporVM?>(entity);

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to get Risk Analysis Report details for RiskId: {RiskId}");
                throw;
            }
        }
        public async Task<bool> DeleteRiskAnalysisAsync(int Riskid)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var enquiry = await _unitOfWork.RiskAnalysisReport
                    .GetQueryable()
                    .Include(e => e.RiskAnalysisReportSub)
                    .FirstOrDefaultAsync(e => e.RiskId == Riskid);

                if (enquiry == null) return false;

                var changes = new StringBuilder();

                await _unitOfWork.RiskAnalysisReport.DeleteAsync(enquiry);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Risk Analysis Report List",
                    action: $"Deleted Risk Analysis Report : {enquiry.RiskNo}",
                    additionalInfo: $"Risk Analysis Report  Id: {enquiry.RiskId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete Risk Analysis Repor FesId: {Riskid}");
                throw;
            }
        }




    }
}
