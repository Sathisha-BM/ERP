using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IHumanResourceService.IEmployeeLoanService;
using V.SMART.Shared.Data.HumanResource.StaffLoan;
using V.SMART.Shared.Data.Master.HumanResourceMaster_Module.V.SMART.Shared.Data.Master.HumanResourceMaster_Module;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.HumanResourceViewModel.StaffLoanViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.HumanResourceService.EmployeeLoanService
{
    public class StaffLoanService : IStaffLoanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;

        public StaffLoanService(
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

        // 🔹 Quotation operations

        public async Task<bool> IsLoanTransactionsMatchedAsync(int loanId, StaffLoanVM loanVMs)
        {
            try
            {
                var loanIds = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .Where(x => x.LoanId == loanId)
                    //.Select(x => x.QuoteSubId)
                    .ToListAsync();

                bool hasLoan = loanIds.Any();

                bool hasTransactions = false;

                if (hasLoan)
                {
                    // Check Manufacturing Quotation references
                    hasTransactions = await _unitOfWork.Salaries
                        .GetQueryable()
                        .AnyAsync(pqs =>
                            pqs.LoanId.HasValue);
                }

                //Quantity mismatch check
                bool amountMismatch = false;

                var list = loanVMs;
                //if (list != null && list.Any())
                //{
                //    decimal totalAmount = list.Sum(x => x.Amount ?? 0);
                //    decimal totalBalQty = list.Sum(x => x.BalanceAmount ?? 0);

                //    amountMismatch = totalAmount != totalBalQty;
                //}

                // If either transactions exist OR quantity mismatch → return true
                return hasTransactions || amountMismatch;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error while checking transactions for LoanId: {loanId}");
                throw new InvalidOperationException("Failed to verify enquiry transactions.", ex);
            }
        }

        public async Task<string> GetLoanNumberAsync()
        {
            try
            {
                var lastLoan = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .OrderByDescending(q => q.LoanId) // safest way
                    .FirstOrDefaultAsync();

                int nextNumber = 1;

                if (lastLoan != null &&
                    !string.IsNullOrWhiteSpace(lastLoan.LoanNo) &&
                    int.TryParse(lastLoan.LoanNo, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }

                return nextNumber.ToString();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error generating loan number.");
                throw new InvalidOperationException("Failed to generate loan number.");
            }
        }

        public async Task<(List<StaffLoan> staffLoanVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters)
        {
            try
            {
                var query = _unitOfWork.StaffLoans
                    .GetQueryable()
                    .Include(x => x.StaffId)

                    .AsQueryable();

                if (filters != null)
                {
                    foreach (var filter in filters)
                    {
                        query = StaffLoanFilterBuilder.ApplyFilter(query, filter.Key, filter.Value);
                    }
                }

                var totalCount = await query.CountAsync();

                var list = await query
                    .OrderByDescending(x => x.LoanId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vmList = _mapper.Map<List<StaffLoan>>(list);

                return (vmList, totalCount);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in SearchWithDynamicFilterAsync (MfgQuote)");
                throw new InvalidOperationException("Failed to load manufacturing quotation list.", ex);
            }
        }

        public static class StaffLoanFilterBuilder
        {
            public static IQueryable<StaffLoan> ApplyFilter(
                IQueryable<StaffLoan> query,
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
                        case "LoanNo":
                            {
                                string part1 = val;
                                //string part2 = string.Empty;

                                int slashIndex = val.IndexOf('/');
                                if (slashIndex > -1)
                                {
                                    part1 = val[..slashIndex].Trim();
                                    //part2 = val[(slashIndex + 1)..].Trim();
                                }

                                return query.Where(x => (string.IsNullOrEmpty(part1) || x.LoanNo.StartsWith(part1))

                                );
                            }

                        case "FromDate":
                            if (DateTime.TryParse(val, out var fromDate))
                                return query.Where(x => x.DateOfIssue >= fromDate.Date);
                            return query;

                        case "ToDate":
                            if (DateTime.TryParse(val, out var toDate))
                                return query.Where(x =>
                                    x.DateOfIssue <= toDate.Date.AddDays(1).AddTicks(-1));
                            return query;

                        case "Status":
                            return ApplyStatusFilter(query, val);
                    }

                    return query;
                }
                catch
                {
                    return query;
                }
            }

            private static IQueryable<StaffLoan> ApplyStatusFilter(
                IQueryable<StaffLoan> query,
                string status)
            {
                try
                {
                    return status switch
                    {
                        "Completed" =>
                            query.Where(x => x.IsFinished),

                        "Pending" =>
                            query.Where(x =>
                                !x.IsFinished),
                        _ => query
                    };
                }
                catch
                {
                    return query;
                }
            }
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteStaffLoanAsync(int loanId)
        {
            try
            {
                var staffloan = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .FirstOrDefaultAsync(a => a.LoanId == loanId);

                if (staffloan == null)
                    return (false, "StaffLoan record not found.");

                // ✅ Check salary transaction against this LoanId
                bool salaryExists = await _unitOfWork.Salaries
                    .GetQueryable()
                    .AnyAsync(s => s.LoanId == loanId);


                if (salaryExists)
                {
                    return (false, "Salary already issued for this staff and month. StaffLoan cannot be deleted.");
                }

                return (true, "StaffLoan can be safely deleted.");
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in CanDeleteIdAsync for Id: {loanId}");
                return (false, "Error checking delete eligibility.");
            }
        }

        public async Task<Staff?> GetStaffByStaffIDAsync(int staffId)
        {
            return await _unitOfWork.Staffs
                .GetQueryable()
                .FirstOrDefaultAsync(s => s.StaffID == staffId);
        }
        public async Task<StaffLoanVM> GetStaffLoanByLoanIdAsync(int loanId)
        {
            var entity = await _unitOfWork.StaffLoans.GetAsync(loanId);
            if (entity == null) return null;

            var vm = _mapper.Map<StaffLoanVM>(entity);

            // Load loan items
            vm.LoanRows = await _unitOfWork.StaffLoans.GetQueryable()
                .Where(x => x.LoanId == loanId)
                .Select(x => new StaffLoanVM
                {
                    LoanId = x.LoanId,
                    LoanNo = x.LoanNo,
                    Amount = x.Amount,
                    NumberOfMonthsRecoveries = x.NumberOfMonthsRecoveries,
                    BalanceAmount = x.BalanceAmount,
                    //SlNo = x.SlNo,
                    IsEditable = false,
                    RowType = "LoanItem"
                }).ToListAsync();

            // Load loan recoveries
            vm.LoanRecoveries = await _unitOfWork.StaffLoans.GetQueryable()
                .Where(r => r.LoanId == loanId)
                .Select(r => new StaffLoanVM
                {
                    LoanId = r.LoanId,
                    LoanNo = r.LoanNo,
                    LoanDedId = r.LoanId,
                    SalDate = r.DateOfIssue,
                    LoanAmtDed = r.Amount,
                    RowType = "Recovery"
                }).ToListAsync();

            return vm;
        }

        public async Task<List<StaffLoanVM>> GetRecoveriesByLoanIdAsync(int loanId, int staffId)
        {
            var recoveries = await (from s in _unitOfWork.Salaries.GetQueryable()
                                    join l in _unitOfWork.StaffLoans.GetQueryable()
                                        on s.LoanId equals l.LoanId
                                    where s.LoanId == loanId
                                       && s.StaffId == staffId
                                       && s.LoanAmtDed > 0
                                    orderby s.SalDate
                                    select new StaffLoanVM
                                    {
                                        LoanId = s.LoanId,
                                        LoanNo = l.LoanNo,   // Correct Loan Number
                                        StaffId = s.StaffId.Value,
                                        SalDate = s.SalDate,
                                        LoanAmtDed = s.LoanAmtDed
                                    }).ToListAsync();

            return recoveries;
        }


        public async Task<IEnumerable<StaffLoanVM>> GetAllLoanAsync()
        {
            try
            {
                var loans = await _unitOfWork.StaffLoans.GetQueryable()
                    .AsNoTracking()
                    .ToListAsync();

                var loanIds = loans.Select(q => q.LoanId).ToList();

                var subItems = await _unitOfWork.StaffLoans.GetQueryable()
                    .Where(s => loanIds.Contains(s.LoanId))
                    .AsNoTracking()
                    .ToListAsync();

                var loanVMs = _mapper.Map<IEnumerable<StaffLoanVM>>(loans);
                return loanVMs;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllLoanAsync");
                return Enumerable.Empty<StaffLoanVM>();
            }
        }

        public async Task<StaffLoanVM?> GetStaffLoanByStaffIdAsync(int staffId)
        {
            var entities = await _unitOfWork.StaffLoans
                .GetQueryable()
                .Where(x =>
                    x.StaffId == staffId &&
                    x.BalanceAmount > 0 &&
                    !x.IsFinished &&
                    x.Status == "Active")
                .OrderBy(x => x.DateOfIssue)
                .ToListAsync();

            if (!entities.Any())
                return null;

            var loanRows = entities.Select((entity, index) =>
            {
                decimal emi = 0;

                if (entity.NumberOfMonthsRecoveries > 0)
                {
                    emi = Math.Round(
                        entity.Amount / entity.NumberOfMonthsRecoveries,
                        2,
                        MidpointRounding.AwayFromZero);
                }

                return new StaffLoanVM
                {
                    SlNo = index + 1,
                    LoanId = entity.LoanId,
                    StaffId = entity.StaffId,
                    DateOfIssue = entity.DateOfIssue,
                    Amount = entity.Amount,
                    BalanceAmount = entity.BalanceAmount,
                    NumberOfMonthsRecoveries =
                        entity.NumberOfMonthsRecoveries,
                    EMIAmount = emi,
                    IsFinished = entity.IsFinished,
                    Status = entity.Status
                };
            }).ToList();

            var vm = _mapper.Map<StaffLoanVM>(entities.First());

            vm.LoanRows = loanRows;

            return vm;
        }

        public async Task<StaffLoan?> GetLastLoanAsync(int staffId)
        {
            try
            {
                return await _unitOfWork.StaffLoans.GetLatestAsync(
                    q => q.StaffId == staffId,
                    q => q.LoanId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in GetLastLoanAsync for StaffId: {staffId}");
                throw new InvalidOperationException("Failed to retrieve last staffloan. Please try again.");
            }
        }

        public async Task<bool> IsDuplicateLoanAsync(string loanNo, int? loanId = null, int? staffId = null)
        {
            try
            {
                return await _unitOfWork.StaffLoans
                    .AnyAsync(s =>
                        s.LoanNo == loanNo &&
                        (!staffId.HasValue || s.LoanId != loanId) &&
                        (!staffId.HasValue || s.StaffId == staffId));
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to check duplicate LoanNo '{loanNo}'");
                throw;
            }
        }

        public async Task<StaffLoanVM> UpsertLoanAsync(StaffLoanVM loanVM)
        {
            if (loanVM == null)
                throw new ArgumentNullException(nameof(loanVM));

            var now = DateTime.Now;
            var currentUser = await _currentUserService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (loanVM.LoanRows == null || !loanVM.LoanRows.Any())
                    throw new Exception("Loan details are required.");

                // Calculate totals
                loanVM.Amount = loanVM.LoanRows.Sum(x => x.Amount);
                loanVM.NumberOfMonthsRecoveries = loanVM.LoanRows.Sum(x => x.NumberOfMonthsRecoveries);

                StaffLoan entity;

                if (loanVM.LoanId == null || loanVM.LoanId == 0)
                {
                    // INSERT
                    entity = _mapper.Map<StaffLoan>(loanVM);

                    entity.CreatedBy = currentUser;
                    entity.CreatedDate = now;
                    entity.Status ??= "Active";
                    entity.BalanceAmount = loanVM.Amount;


                    var nextNumber = await _unitOfWork.StaffLoans.GetLastLoanNoAsync();
                    entity.LoanNo = nextNumber;

                    await _unitOfWork.StaffLoans.CreateAsync(entity);
                }
                else
                {
                    // UPDATE
                    entity = await _unitOfWork.StaffLoans
                        .GetQueryable()
                        .FirstOrDefaultAsync(x => x.LoanId == loanVM.LoanId.Value);

                    if (entity == null)
                        throw new Exception("Loan record not found.");

                    // Update fields manually
                    entity.StaffId = loanVM.StaffId;
                    entity.LoanType = loanVM.LoanType;
                    entity.DateOfIssue = loanVM.DateOfIssue;
                    entity.Amount = loanVM.Amount;
                    entity.NumberOfMonthsRecoveries = loanVM.NumberOfMonthsRecoveries;
                    entity.BalanceAmount = loanVM.BalanceAmount;

                    entity.ModifiedBy = currentUser;
                    entity.ModifiedDate = now;
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();

                return _mapper.Map<StaffLoanVM>(entity);
            }
            catch
            {
                await transaction.RollbackAsync();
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

        public async Task<bool> HasAnySalaryTransactionMadeAsync(int loanId)
        {
            try
            {
                var loanIds = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .Where(s => s.LoanId == loanId)
                    .ToListAsync();

                if (!loanIds.Any())
                    return false;

                return await _unitOfWork.Salaries
                    .GetQueryable()
                    .AnyAsync(qs => qs.LoanId.HasValue);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnySalaryTransactionMadeAsync for LoanId: {loanId}");
                throw;
            }
        }

        public async Task<bool> DeleteStaffLoanByLoanIdAsync(int loanId)
        {
            await using var tx = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var staffloan = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .FirstOrDefaultAsync(a => a.LoanId == loanId);

                if (staffloan == null)
                    return false;

                // 🔴 Check Salary issued
                var salaryExists = await _unitOfWork.Salaries
                    .GetQueryable()
                    .AnyAsync(s =>
                        s.StaffId == staffloan.StaffId &&
                        s.LoanId == staffloan.LoanId &&
                        s.LoanAmtDed == staffloan.Amount);

                if (salaryExists)
                    throw new Exception("Salary already issued. Cannot delete staffloan.");

                await _unitOfWork.StaffLoans.DeleteAsync(staffloan);
                await _unitOfWork.SaveAsync();
                await tx.CommitAsync();

                await _logs.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "StaffLoan",
                    action: "Delete",
                    additionalInfo: $"Deleted Loan Id: {staffloan.LoanId}"
                );

                return true;
            }
            catch (Exception ex)
            {
                //await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to delete StaffLoan: {loanId}");
                throw;
            }
        }

        public async Task<List<StaffLoan>> GetLoanByLoanIdAsync(int loanId)
        {
            try
            {
                var subs = await _unitOfWork.StaffLoans
                    .GetQueryable()
                    .Where(s => s.LoanId == loanId)
                    .OrderBy(s => s.LoanId)
                    .ToListAsync();

                return subs;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error fetching StaffLoan items for LoanId: {loanId}");
                throw new InvalidOperationException("Failed to retrieve loan sub-items. Please try again.");
            }
        }
    }
}
