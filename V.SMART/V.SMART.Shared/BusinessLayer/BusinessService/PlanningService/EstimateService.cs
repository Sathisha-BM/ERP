using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Pkcs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Data.Master.General;
using V.SMART.Shared.Data.Planning.Estimaton;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.PlanningViewModel.EstimationViewModel;
using Microsoft.Data.SqlClient;
using V.SMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.PlanningService
{
    public class EstimateService : IEstimateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        private readonly ICommonService _commonService;
        private readonly IMapper _mapper;
        private readonly IExcelTemplateService _excelTemplateService;
        private readonly IReportExecutor _report;

        public EstimateService(IUnitOfWork unitOfWork,
            ILoggingService loggingService, CurrentUserService currentUserService,
            ICommonService commonService, IMapper mapper, IExcelTemplateService excelTemplateService, IReportExecutor report)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
            _commonService = commonService;
            _mapper = mapper;
            _excelTemplateService = excelTemplateService;
            _report = report;
        }
        public async Task<int> GetDecimalPlacesAsync()
            => await _commonService.GetDecimalPlacesAsync();

        public async Task<CustomerVM?> GetCustomerByIdAsync(int custId)
            => await _commonService.GetCustomerByIdAsync(custId);

        public async Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText)
              => await _commonService.SearchCustomersAsync(searchText);
        public async Task<List<ContactPerson>> GetContactPersonsAsync(int custId)
            => await _commonService.GetContactPersonsAsync(custId);

        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
            => await _commonService.SearchItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);
        public async Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds)
            => await _commonService.GetCostCenterDetailsByCustId(custId, usedCostCenterIds);

        public async Task<(List<EstimateVM> EstimateVM, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.Estimates
                    .GetQueryable()
                    .Include(x => x.Customer)
                     .Include(x => x.Item)
                    .AsNoTracking();

                
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        query = EstimationFilterBuilder
                            .ApplyFilter(query, filter.Key, filter.Value);
                    }
                }

                var totalCount = await query.CountAsync();

                var list = await query
                    .OrderByDescending(x => x.CustId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<EstimateVM>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in SearchWithDynamicFilterAsync (Customer)");
                throw new InvalidOperationException("Failed to load customer list.", ex);
            }
        }
        public static class EstimationFilterBuilder
        {
            public static IQueryable<Estimate> ApplyFilter(
                IQueryable<Estimate> query,
                string field,
                object value)
            {
                if (value == null) return query;

                var val = value.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(val))
                    return query;

                switch (field)
                {
                    //case "EstiamateNo":
                    //    return query.Where(x => x.Estimate.EstiamateNo.Contains(val));

                    case "Customer":
                        return query.Where(x => x.Customer.CustName.Contains(val));

                    case "CreatedBy":
                        return query.Where(x =>
                            x.CreatedBy != null &&
                            EF.Functions.Like(x.CreatedBy, $"%{val}%"));



                    default:
                        return query;
                }
            }

            private static IQueryable<Estimate> ApplyStatusFilter(
                IQueryable<Estimate> query,
                string status)
            {
                return status switch
                {
                    //"Active" => query.Where(x => !x.Inactive),
                    //"In Active" => query.Where(x => x.Inactive),
                    //_ => query
                };
            }

        }

        public async Task<List<EstimateSubVM>> GetItemProcessList(int itemId, int estimateId)
        {
            var processFlows = await _unitOfWork.ProcessFlowCharts.GetAllAsync();
            var processes = await _unitOfWork.Processes.GetAllAsync();
            var estimateSubs = await _unitOfWork.EstimateSubs.GetAllAsync();

            // Check whether Estimate has saved processes
            bool hasEstimate = estimateSubs.Any(x => x.EstiamateId == estimateId);

            if (hasEstimate)
            {
                // Edit Mode
                return (from pf in processFlows
                        join p in processes
                            on pf.ProcId equals p.ProcessId
                        join es in estimateSubs
                            on p.ProcessId equals es.ProcessId
                        where pf.CompItemId == itemId
                              && es.EstiamateId == estimateId
                        select new EstimateSubVM
                        {
                            EstiamateId = es.EstiamateId,
                            ProcessId = p.ProcessId,
                            ProcessName = p.ProcessName,
                            HrlyRate = Convert.ToDecimal(p.HrlyRate),
                            Hrs = es.Hrs,
                            Amount = 0
                        }).ToList();
            }
            else
            {
                // New Mode
                return (from pf in processFlows
                        join p in processes
                            on pf.ProcId equals p.ProcessId
                        where pf.CompItemId == itemId
                        select new EstimateSubVM
                        {
                            EstiamateId = 0,
                            ProcessId = p.ProcessId,
                            ProcessName = p.ProcessName,
                            HrlyRate = Convert.ToDecimal(p.HrlyRate),
                            Hrs = 0,
                            Amount = 0
                        }).ToList();
            }
        }
        //public async Task<List<EstimateVM>> GetItemProcessList(int itemId) //ItemDetails
        //{
        //    try
        //    {
        //        var item = (await _unitOfWork.ItemRepositories.GetAllAsync()).FirstOrDefault(x => x.ItemId == itemId);


        //        if (item == null)
        //            return new List<EstimateSubVM>();
        //        var ItemDetails = await _unitOfWork.ItemRepositories.GetAllAsync();
        //    }
        //    catch (Exception ex)
        //    {

        //        await _loggingService.LogDeveloperError(ex, $"Error Calulating Estimate");
        //        throw new InvalidOperationException("Failed to Calulating Estimate ");
        //    }
        //}

        public async Task<List<ItemVM>> GetAllActiveItemsAsync()//All Items
        {
            try
            {

                var Items = await _unitOfWork.ItemRepositories.GetAllAsync();
                return _mapper.Map<List<ItemVM>>(Items);
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error fetching active vendors.");
                return new List<ItemVM>();
            }
        }
        public async Task<EstimateVM> Calculate(EstimateVM vm)
        {
            try
            {
                //FirstLine    RM ThickNess.         RM Width            RM Len.              Density
                decimal tot = (vm.RmthSQR ?? 0) * (vm.RmwdSQR ?? 0) * (vm.RmlenSQR ?? 0) * (vm.DenSQR ?? 0) / 1000000;
                vm.RmkgSQR = Math.Round(tot, 2);//firstLine Rawmaterial Kg
                //firstLine RmCost              RM Kg              RM rate
                vm.RmcostSQR = Math.Round(((vm.RmkgSQR ?? 0) * (vm.RmrateSQR ?? 0)), 3);

                //SecondLine
                //tot1 = (((3.14 * Rmdia * Rmdia) / 4) * Rm_len * Density) / 1000000;

                //SecondLine                         //RM Dia             //RM Dia            RM Len.           Rm Density
                decimal Secondlietot = (((3.14m * (vm.RmdiaRND ?? 0) * (vm.RmdiaRND ?? 0)) / 4 * (vm.RmlenRND ?? 0) * (vm.DensityRND ?? 0)) / 1000000);
                vm.RmkgRND = Math.Round(Secondlietot, 2);//SecondLine Rawmaterial Kg
                //SecondLine RmCost         RM Kg              RM Rate
                vm.RmcostRND = Math.Round(((vm.RmkgRND ?? 0) * (vm.RmrateRND ?? 0)), 3);


                //Both RawMaterial Cost
                decimal bothrawMaterilCost = (vm.RmcostSQR ?? 0) + (vm.RmcostRND ?? 0);
                vm.totalRmcost = bothrawMaterilCost;

                //SubTot(); //Important for sub part Calculation Grid

                //TotlCost means RawMaterial Cost and ProcessCost
                decimal totalCost = ((vm.totalRmcost ?? 0) + (vm.Conv ?? 0));
                vm.Totalcost = totalCost;

                //OTHER HEADS -  (O)
                //Overp% = Over
                decimal overp = ((vm.Totalcost ?? 0) * (vm.Overp ?? 0)) / 100;
                vm.Over = overp;

                //Margin %
                decimal margin = ((vm.Totalcost ?? 0) * (vm.Marp ?? 0)) / 100;
                vm.Mar = margin;

                //Risk Factor %
                decimal riskfactor = ((vm.Totalcost ?? 0) * (vm.Riskp ?? 0)) / 100;
                vm.Risk = riskfactor;

                //Packing %
                decimal Packing = ((vm.Totalcost ?? 0) * (vm.Packingper ?? 0)) / 100;
                vm.Packing = Packing;

                //Logistics % 
                decimal Logistic = ((vm.Totalcost ?? 0) * (vm.Logesticper ?? 0)) / 100;
                vm.Logestic = Logistic;

                ////Total Grand Total 
               // decimal GrandTotal = (vm.Over ?? 0 + vm.Mar ?? 0 + vm.Risk ?? 0 + vm.Packing ?? 0 + vm.Logestic ?? 0 + vm.Totalcost ?? 0);
                decimal GrandTotal = (overp + margin + riskfactor + Packing + Logistic  + totalCost);
                vm.Grand = Math.Round(GrandTotal, 3);

                return vm;
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Error Calulating Estimate");
                throw new InvalidOperationException("Failed to Calulating Estimate ");
            }
        }
        public async Task<string> GetEstimateNumberAsync(string suffix)
        {
            try
            {

                var lastEstmateNo = await _unitOfWork.Estimates
                             .GetQueryable()
                    .Where(q => q.Suffix == suffix)
                    .OrderByDescending(q => q.EstiamateNo)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;
                if (lastEstmateNo != null)
                {
                    var parts = lastEstmateNo.EstiamateNo.Split('/');
                    if (int.TryParse(parts[0], out int lastNumber))
                        nextNumber = lastNumber + 1;
                }

                return $"{nextNumber}";
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, $"Error generating Estimate number for suffix: {suffix}");
                throw new InvalidOperationException("Failed to generate Estimate number.");
            }
        }
        public async Task<EstimateVM> UpsertEstimateAsync(EstimateVM estimateVM)
        {
            if (estimateVM == null)
                throw new ArgumentNullException(nameof(estimateVM));
            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();
            var changes = new StringBuilder();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                Estimate entity;

                if (estimateVM.EstiamateId == 0)
                {
                    entity = _mapper.Map<Estimate>(estimateVM);

                    // 🔹 Get last number with locking from repository
                    var NextNumber = await _unitOfWork.Estimates.GetLastEstimateNoAsync(entity.Suffix);
                    entity.EstiamateNo = NextNumber;

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.EstimateSub = estimateVM.EstimateSubVM.Select(s => _mapper.Map<EstimateSub>(s)).ToList();

                    await _unitOfWork.Estimates.CreateAsync(entity);
                    await _unitOfWork.SaveAsync();


                }
                else
                {
                    entity = await _unitOfWork.Estimates.GetQueryable()
                        .Include(q => q.EstimateSub)
                        .FirstOrDefaultAsync(q => q.EstiamateId == estimateVM.EstiamateId)
                        ?? throw new InvalidOperationException("Estimation not found.");

                    var parentChanges = GetPropertyChanges(entity, estimateVM);
                    if (!string.IsNullOrEmpty(parentChanges))
                        changes.AppendLine("Parent Changes:\n" + parentChanges);

                    _mapper.Map(estimateVM, entity);
                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;

                    // await SetSalesQuoteAuthorizationStatusAsync(entity, currentUser);

                    await HandleChildUpdatesAsync(entity, estimateVM.EstimateSubVM, changes);

                    changes.AppendLine("Estimation Updated.");

                }
                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();

                await LogChangesAsync(changes, estimateVM.EstiamateId == 0 ? "Estimation Created" : "Estimation Updated");

                var savedEntity = await _unitOfWork.Estimates.GetQueryable()
                    .Include(q => q.EstimateSub)
                    .Include(q => q.Customer)
                    .FirstOrDefaultAsync(q => q.EstiamateId == entity.EstiamateId);

                return _mapper.Map<EstimateVM>(savedEntity!);
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Failed to upsert Estimation: {estimateVM.EstiamateNo}");
                throw new InvalidOperationException("Failed to save Estimation. Please try again.");
            }


        }
        private async Task HandleChildUpdatesAsync(Estimate existingEstimate, List<EstimateSubVM> incomingSubVMs, StringBuilder changes)
        {
            try
            {

                var existingSubIds = existingEstimate.EstimateSub.Select(s => s.EstiamateSubId).ToHashSet();
                var incomingSubIds = incomingSubVMs.Select(s => s.EstiamateSubId).ToHashSet();

                // DELETE removed children
                foreach (var sub in existingEstimate.EstimateSub.Where(s => !incomingSubIds.Contains(s.EstiamateSubId)).ToList())
                {
                    changes.AppendLine($"Child Deleted - EstiamateSubId: {sub.EstiamateSubId}, Process: {sub.Process?.ProcessName}");
                    await _unitOfWork.EstimateSubs.DeleteAsync(sub.EstiamateSubId);
                    await _unitOfWork.SaveAsync();

                    //if (sub.RefEnqSubId > 0)
                    //    await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Quote Deletion");
                    //else
                    //    await UpdateCostCenterAsync(sub.CostId, false, changes);
                }

                // ADD or UPDATE children
                foreach (var subVM in incomingSubVMs)
                {
                    if (subVM.EstiamateSubId == 0)
                    {
                        var newSub = _mapper.Map<EstimateSub>(subVM);
                        newSub.EstiamateId = existingEstimate.EstiamateId;
                        await _unitOfWork.EstimateSubs.CreateAsync(newSub);
                        await _unitOfWork.SaveAsync();

                        changes.AppendLine($"Child Added - Process: {subVM.ProcessId}, Qty: {subVM.HrlyRate}");

                        //if (subVM.RefEnqSubId > 0)
                        //    await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, 0, subVM.Qty ?? 0, "Quote Creation");
                        //else
                        //    await UpdateCostCenterAsync(subVM.CostId, true, changes);
                    }
                    else
                    {
                        var existingSub = existingEstimate.EstimateSub.FirstOrDefault(s => s.EstiamateSubId == subVM.EstiamateSubId);
                        if (existingSub != null)
                        {
                            //// Rollback old CostCenter if needed
                            //if ((existingSub.CostId != subVM.CostId) && (existingSub.RefEnqSubId == null || existingSub.RefEnqSubId == 0))
                            //    await UpdateCostCenterAsync(existingSub.CostId, false, changes);

                            //// Adjust Enquiry balance if RefEnqSubId > 0
                            //if (subVM.RefEnqSubId > 0)
                            //    await AdjustEnquiryBalanceAsync(subVM.RefEnqSubId, existingSub.Qty, subVM.Qty ?? 0, "Quote Update");

                            //// Assign new CostCenter if needed
                            //if ((subVM.CostId > 0) && (subVM.RefEnqSubId == null || subVM.RefEnqSubId == 0))
                            //    await UpdateCostCenterAsync(subVM.CostId, true, changes);




                            var subChanges = GetPropertyChanges(existingSub, subVM);
                            if (!string.IsNullOrEmpty(subChanges))
                                changes.AppendLine($"Child Updated - ItemCode {subVM.ProcessId}:\n{subChanges}");

                            _mapper.Map(subVM, existingSub);
                        }
                    }
                }
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "[HandleChildUpdatesAsync - Sales Quotation] Failed to update Quotation children");
                throw new InvalidOperationException("Failed to update Quotation details. Please contact support.");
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
                screen: "Estimation",
                action: action,
                additionalInfo: changes.ToString()
            );
        }
        public async Task<(bool CanDelete, string Message)> CanDeleteEstimateAsync(int EstiamateId)
        {
            try
            {
                var Estimate = await _unitOfWork.Estimates
                                .GetQueryable()
                                .Include(e => e.EstimateSub)
                                .Where(e => e.EstiamateId == EstiamateId).FirstOrDefaultAsync();

                if (Estimate == null)
                    return (true, "Estmation can be safely deleted.");

                var EstimateSubIds = Estimate.EstimateSub
                    .Select(es => es.EstiamateSubId)
                    .ToList();

                //bool hasPo = await _unitOfWork.EstimateSubs
                //    .GetQueryable()
                //    .AnyAsync(qs =>
                //        qs.EstiamateSubId.HasValue &&
                //        EstimateSubIds.Contains(qs.EstiamateSubId.Value));

                //if (hasPo)
                //    return (false, "Cannot delete this Sales Quotation as a Sales order transaction exists.");

                //if (Estimate.IsCancel || Estimate.ShortClose)
                //    return (false, "Cannot delete this Estimation as it is Cancelled or Short Closed.");


                //if (Estimate.MfgQuoteSub.Any(es => es.ItemCancel))
                //    return (false, "Cannot delete this Estimation as one or more enquiry items are cancelled.");


                return (true, "Estimation can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in CanDeleteEstimateAsync for EstiamateId: {EstiamateId}");
                throw new Exception("Error checking Sales Estimaion delete eligibility", ex);
            }
        }
        public async Task<EstimateVM?> GetEstimationByEstimateIdAsync(int EstimateId)
        {
            try
            {
                var entity = await _unitOfWork.Estimates.GetQueryable()
                    .Include(q => q.EstimateSub).ThenInclude(i => i.Process)
                    .Include(q => q.EnquirySalesSub)
                    .Include(q => q.Customer)
                    .Include(x => x.Item)
                    .FirstOrDefaultAsync(q => q.EstiamateId == EstimateId);
                return _mapper.Map<EstimateVM?>(entity);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"GetEstimateAsync({EstimateId})");
                return null;
            }
        }
        public async Task<bool> DeleteEstimationByEstimateIdAsync(int EstiamateId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Get the quotation with its sub-items
                var Estimation = await _unitOfWork.Estimates
                    .GetQueryable()
                    .Include(e => e.EstimateSub)
                    .FirstOrDefaultAsync(e => e.EstiamateId == EstiamateId);

                if (Estimation == null)
                {
                    return false;
                }

                var changes = new StringBuilder();

                //Check Once  Because reference in SalesEnquiry
                //foreach (var sub in Estimation.EstimateSub)
                //{
                //    if (sub.RefEnqSubId > 0)
                //    {
                //        await AdjustEnquiryBalanceAsync(sub.RefEnqSubId, sub.Qty, 0, "Estimation Deletion");
                //    }
                //    else
                //    {
                //        await UpdateCostCenterAsync(sub.CostId, false, changes);
                //    }
                //}

                // Delete the quotation
                await _unitOfWork.Estimates.DeleteAsync(Estimation);

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                // Log the user action
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Estimation List",
                    action: $"Deleted Estimation: {Estimation.EstiamateNo}",
                    additionalInfo: $"Estimation Id: {Estimation.EstiamateId}\n{changes}"
                );

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"Failed to delete Estimation: {EstiamateId}");
                throw;
            }
        }
        public async Task<List<Dictionary<string, object>>> GetEnquiryDetailsByCustId(int custId)//, bool mfgOrLab
        {
            try
            {
                var result = await (from e in _unitOfWork.EnquirySaless.GetQueryable()
                                    join es in _unitOfWork.EnquirySalesSubs.GetQueryable()
                                        on e.EnquiryId equals es.EnquiryId
                                    where e.CustId == custId && !e.EnquiryTally && !e.Cancel && !e.ShortClose && es.BalQty > 0 && !es.ItemCancel /*&& e.MfgORLab == mfgOrLab*/
                                    select new
                                    {
                                        es.EnquirySubId,
                                        es.EnquiryId,
                                        e.EnquiryNo,
                                        e.Suffix,
                                        e.EnquiryDate,
                                        es.ItemId,
                                        es.Item.ItemCode,
                                        es.Item.ItemName,
                                        es.Item.HSNCode,
                                        es.Item.MeasureUnit,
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
                    ["EnquiryId"] = r.EnquiryId,
                    ["EnquiryNo"] = $"{r.EnquiryNo}{r.Suffix}",
                    ["EnquiryDate"] = r.EnquiryDate,
                    ["ItemId"] = r.ItemId,
                    ["ItemCode"] = r.ItemCode ?? string.Empty,
                    ["ItemName"] = r.ItemName ?? string.Empty,
                    ["UOM"] = r.MeasureUnit ?? string.Empty,
                    ["HSNCode"] = r.HSNCode ?? string.Empty,
                    ["Qty"] = r.Qty,
                    ["BalQty"] = r.BalQty,
                    ["Rate"] = r.UnitPrice,
                    ["CostCenterId"] = r.CostCenterId ?? (int?)null,
                    ["ProjectNo"] = r.ProjectNo ?? string.Empty,
                }).ToList();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error fetching enquiry details for CustId: {custId}");
                throw new InvalidOperationException("Failed to retrieve enquiry details. Please try again.");
            }
        }

        public async Task<List<ItemVM>> GetItemByEnquirySubId(int EnquiryId)
        {
            var items = await _unitOfWork.EnquirySaless.GetQueryable()
                .Where(x => x.EnquiryId == EnquiryId)
                .SelectMany(x => x.EnquirySalesSub)
                .Select(s => new ItemVM
                {
                    ItemId = s.ItemId,
                    ItemCode = s.Item.ItemCode,
                    ItemName = s.Item.ItemName
                })
                .ToListAsync();

            return items;
        }
        //public async Task<(int EnquirySubId, decimal Qty)> GetEnqSubId(int enquiryId, int itemId)
        //{
        //    return await _unitOfWork.EnquirySalesSubs.GetQueryable()
        //        .Where(x => x.EnquiryId == enquiryId && x.ItemId == itemId)
        //        .Select(x => new ValueTuple<int, decimal>(x.EnquirySubId, x.Qty))
        //        .FirstOrDefaultAsync();
        //}
        public async Task<int> GetEnqSubId(int enquiryId, int itemId)
        {
            return await _unitOfWork.EnquirySalesSubs.GetQueryable()
                .Where(i => i.EnquiryId == enquiryId && i.ItemId == itemId)
                .Select(i => i.EnquirySubId)
                .FirstOrDefaultAsync();
        }

        public async Task<string?> GetEnquiryNo(int enquirySubId)
        {
            return await _unitOfWork.EnquirySaless.GetQueryable()
                .Where(e => e.EnquirySalesSub.Any(s => s.EnquirySubId == enquirySubId))
                .Select(e => e.EnquiryNo)
                .FirstOrDefaultAsync();
        }
    }
    }

