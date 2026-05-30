using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IDashboardService;
using V.SMART.Shared.Data.SalesAndLabour.SalesInvoice;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.DashboadrViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.MfgInvVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.DashboardService
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public DashboardService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        #region Summary Cards

        public async Task<DashboardSummaryDto> GetSummaryAsync(DashboardFilterDto filter)
        {
            try
            {
                var from = filter.FromDate.Date;
                var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                // ───────────────── PAYMENT ─────────────────

                var payments = await _unitOfWork.Payments.GetQueryable()
                    .Where(p =>
                        p.CreatedDate.HasValue &&
                        p.CreatedDate.Value >= from &&
                        p.CreatedDate.Value <= to)
                    .ToListAsync();

                // ───────────────── RECEIPT ─────────────────

                var receipts = await _unitOfWork.Receiptss.GetQueryable()
                    .Where(r =>
                        r.CreatedDate >= from &&
                        r.CreatedDate <= to)
                    .ToListAsync();

                // ───────────────── ENQUIRY ─────────────────

                var enquiries = await _unitOfWork.EnquirySaless.GetQueryable()
                    .Where(e =>
                        e.EnquiryDate >= from &&
                        e.EnquiryDate <= to)
                    .ToListAsync();

                // ───────────────── QUOTATION ───────────────

                var quotations = await _unitOfWork.MfgQuotes.GetQueryable()
                    .Where(q =>
                        q.QuoteDate >= from &&
                        q.QuoteDate <= to)
                    .ToListAsync();

                // ───────────────── SALES ───────────────────

                var salesPOs = await _unitOfWork.MfgPos.GetQueryable()
                    .Where(s =>
                        !s.MfgORLab &&
                        s.PODateNow >= from &&
                        s.PODateNow <= to)
                    .ToListAsync();

                var salesInvs = await _unitOfWork.MfgInvs.GetQueryable()
                    .Where(i =>
                        i.InvDateNow >= from &&
                        i.InvDateNow <= to)
                    .ToListAsync();

                // ───────────────── LABOUR ──────────────────

                var labPOs = await _unitOfWork.MfgPos.GetQueryable()
                    .Where(s =>
                        s.MfgORLab &&
                        s.PODateNow >= from &&
                        s.PODateNow <= to)
                    .ToListAsync();

                var labInvs = await _unitOfWork.LabInvs.GetQueryable()
                    .Where(i =>
                        i.LabInvDateNow >= from &&
                        i.LabInvDateNow <= to)
                    .ToListAsync();

                // ───────────────── PURCHASE ────────────────

                var purPOs = await _unitOfWork.PurchPos.GetQueryable()
                    .Where(p =>
                        !p.PurchORSubCon &&
                        p.PODateNow >= from &&
                        p.PODateNow <= to)
                    .ToListAsync();

                var purInvs = await _unitOfWork.PurchaseInvoices.GetQueryable()
                    .Where(i =>
                        i.InvDateNow >= from &&
                        i.InvDateNow <= to)
                    .ToListAsync();

                // ───────────────── SUB-CONTRACT ────────────

                var subconPOs = await _unitOfWork.PurchPos.GetQueryable()
                    .Where(p =>
                        p.PurchORSubCon &&
                        p.PODateNow >= from &&
                        p.PODateNow <= to)
                    .ToListAsync();

                var subconInvs = await _unitOfWork.SubConInvs.GetQueryable()
                    .Where(i =>
                        i.InvDateNow >= from &&
                        i.InvDateNow <= to)
                    .ToListAsync();

                // ───────────────── EXPORT ──────────────────

                var expPOs = await _unitOfWork.MfgPos.GetQueryable()
                    .Where(e =>
                        !e.MfgORLab &&
                        e.PODateNow >= from &&
                        e.PODateNow <= to)
                    .ToListAsync();

                var expInvs = await _unitOfWork.ExpInvs.GetQueryable()
                    .Where(i =>
                        i.ExpInvDateNow >= from &&
                        i.ExpInvDateNow <= to)
                    .ToListAsync();

                // ───────────────── PENDING COUNTS ──────────

                var noOfPayments =
                (
                    purInvs.Count(x =>
                        x.Balance > 0 &&
                        x.InvCancel == false)

                    +

                    subconInvs.Count(x =>
                        x.Balance > 0 &&
                        x.InvCancel == false)

                ).ToString();

                var noOfReceipts =
                (
                    salesInvs.Count(x =>
                        x.Balance > 0 &&
                        x.IsCancel == false)

                    +

                    labInvs.Count(x =>
                        x.Balance > 0 &&
                        x.InvCancel == false)

                ).ToString();

                // ───────────────── PENDING AMOUNTS ─────────

                var pendingPayAmount =
                (
                    purInvs
                        .Where(x =>
                            x.Balance > 0 &&
                            x.InvCancel == false)
                        .Sum(x => x.Balance)

                    +

                    subconInvs
                        .Where(x =>
                            x.Balance > 0 &&
                            x.InvCancel == false)
                        .Sum(x => x.Balance)

                );

                var pendingReceiveAmount =
                (
                    salesInvs
                        .Where(x =>
                            x.Balance > 0 &&
                            x.IsCancel == false)
                        .Sum(x => x.Balance)

                    +

                    labInvs
                        .Where(x =>
                            x.Balance > 0 &&
                            x.InvCancel == false)
                        .Sum(x => x.Balance)

                );

                // ───────────────── PAYMENT CARD ────────────

                var paymentCard = new SummaryCardDto
                {
                    V1 = payments.Count.ToString(),

                    V2 = FormatCurrency(
                        payments.Sum(x => x.Amount)),

                    V3 = noOfPayments,

                    V4 = FormatCurrency(pendingPayAmount),
                };

                // ───────────────── RECEIPT CARD ────────────

                var receiptCard = new SummaryCardDto
                {
                    V1 = receipts.Count.ToString(),

                    V2 = FormatCurrency(
                        receipts.Sum(x => x.Amount)),

                    V3 = noOfReceipts,

                    V4 = FormatCurrency(pendingReceiveAmount),
                };

                // ───────────────── ENQUIRY / QUOTE ─────────

                var seqCard = new SummaryCardDto
                {
                    V1 = enquiries.Count.ToString(),

                    V2 = enquiries.Count(x =>
                            !x.EnquiryTally &&
                            !x.Cancel &&
                            !x.ShortClose)
                        .ToString(),

                    V3 = quotations.Count.ToString(),

                    V4 = FormatCurrency(
                        quotations.Sum(x => x.GrandTotal)),
                };

                // ───────────────── SALES CARD ──────────────

                var salesCard = new SummaryCardDto
                {
                    V1 = salesPOs.Count.ToString(),

                    V2 = FormatCurrency(
                        salesPOs.Sum(x => x.GrandTotal)),

                    V3 = salesInvs.Count.ToString(),

                    V4 = FormatCurrency(
                        salesInvs.Sum(x => x.GrandTotal)),
                };

                // ───────────────── LABOUR CARD ─────────────

                var labourCard = new SummaryCardDto
                {
                    V1 = labPOs.Count.ToString(),

                    V2 = FormatCurrency(
                        labPOs.Sum(x => x.GrandTotal)),

                    V3 = labInvs.Count.ToString(),

                    V4 = FormatCurrency(
                        labInvs.Sum(x => x.GrandTotal)),
                };

                // ───────────────── PURCHASE CARD ───────────

                var purchaseCard = new SummaryCardDto
                {
                    V1 = purPOs.Count.ToString(),

                    V2 = FormatCurrency(
                        purPOs.Sum(x => x.GrandTotal)),

                    V3 = purInvs.Count.ToString(),

                    V4 = FormatCurrency(
                        purInvs.Sum(x => x.GrandTotal)),
                };

                // ───────────────── SUB-CONTRACT CARD ──────

                var subContractCard = new SummaryCardDto
                {
                    V1 = subconPOs.Count.ToString(),

                    V2 = FormatCurrency(
                        subconPOs.Sum(x => x.GrandTotal)),

                    V3 = subconInvs.Count.ToString(),

                    V4 = FormatCurrency(
                        subconInvs.Sum(x => x.GrandTotal)),
                };

                // ───────────────── EXPORT CARD ─────────────

                var expCard = new SummaryCardDto
                {
                    V1 = expPOs.Count.ToString(),

                    V2 = FormatCurrency(
                        expPOs.Sum(x => x.GrandTotal)),

                    V3 = expInvs.Count.ToString(),

                    V4 = FormatCurrency(
                        expInvs.Sum(x => x.GrandTotal)),
                };

                // ───────────────── RETURN ──────────────────

                return new DashboardSummaryDto
                {
                    Payment = paymentCard,
                    Receipt = receiptCard,
                    SalesEnquiryQuote = seqCard,
                    Sales = salesCard,
                    Labour = labourCard,
                    Purchase = purchaseCard,
                    SubContract = subContractCard,
                    Export = expCard,
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex,"Error occurred while loading dashboard summary.");
                throw;
            }
        }

        #endregion Summary Cards

        #region OVERVIEW TAB
        public async Task<OverviewDto> GetOverviewAsync(DashboardFilterDto filter)
        {
            try
            {
                var from = filter.FromDate.Date;
                var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                // ── 1. FETCH ALL 5 INVOICE TYPES ──────────────────────────────

                var mfgInvs = await _unitOfWork.MfgInvs.GetQueryable()
                    .Where(i => i.InvDateNow >= from && i.InvDateNow <= to)
                    .Select(i => new
                    {
                        Date = i.InvDateNow,
                        i.GrandTotal,
                        Customer = i.Customer != null ? i.Customer.CustName : "-",
                        DocNo = i.InvNo
                    })
                    .ToListAsync();

                var purInvs = await _unitOfWork.PurchaseInvoices.GetQueryable()
                    .Where(i => i.InvDateNow >= from && i.InvDateNow <= to)
                    .Select(i => new
                    {
                        Date = i.InvDateNow,
                        i.GrandTotal,
                        DocNo = i.InvNo
                    })
                    .ToListAsync();

                var expInvs = await _unitOfWork.ExpInvs.GetQueryable()
                    .Where(i => i.ExpInvDateNow >= from && i.ExpInvDateNow <= to)
                    .Select(i => new
                    {
                        Date = i.ExpInvDateNow,
                        i.GrandTotal,
                        DocNo = i.ExpInvNo
                    })
                    .ToListAsync();

                var labInvs = await _unitOfWork.LabInvs.GetQueryable()
                    .Where(i => i.LabInvDateNow >= from && i.LabInvDateNow <= to)
                    .Select(i => new
                    {
                        Date = i.LabInvDateNow,
                        i.GrandTotal,
                        DocNo = i.LabInvNo
                    })
                    .ToListAsync();

                var subconInvs = await _unitOfWork.SubConInvs.GetQueryable()
                    .Where(i => i.InvDateNow >= from && i.InvDateNow <= to)
                    .Select(i => new
                    {
                        Date = i.InvDateNow,
                        i.GrandTotal,
                        DocNo = i.InvNo
                    })
                    .ToListAsync();

                var slots = BuildSlots(from, to, filter.GroupBy);

                // ── 3. HELPER: slot key for a given DateTime ──────────────────
                string GetSlotKey(DateTime dt) => filter.GroupBy switch
                {
                    "Hour" => $"{from:yyyy-MM-dd} {dt.Hour:00}",
                    "Day" => dt.ToString("ddd"),
                    "Week" => $"W{GetWeekNumber(dt, from)}",
                    "Month" => dt.ToString("MMM"),
                    _ => dt.Date.ToString("yyyy-MM-dd")
                };

                // ── 4. LOCAL HELPER: build a chart series from any invoice list
                List<ChartPointDto> BuildSeries<T>(
                    IEnumerable<T> source,
                    Func<T, DateTime> dateSelector,
                    Func<T, decimal> valueSelector)
                {
                    var grouped = source
                        .GroupBy(x => GetSlotKey(dateSelector(x)))
                        .ToDictionary(g => g.Key, g => g.Sum(valueSelector));

                    return slots.Select(slot => new ChartPointDto
                    {
                        Label = slot.Label,
                        Value = grouped.TryGetValue(slot.Key, out var v) ? v : 0m
                    }).ToList();
                }

                // ── 5. MULTI-SERIES LINE CHART ────────────────────────────────
                var salesTrend = new List<ChartSeriesDto>
                {
                    new() { Name = "Sales",    Data = BuildSeries(mfgInvs,    x => x.Date, x => x.GrandTotal) },
                    new() { Name = "Purchase", Data = BuildSeries(purInvs,    x => x.Date, x => x.GrandTotal) },
                    new() { Name = "Export",   Data = BuildSeries(expInvs,    x => x.Date, x => x.GrandTotal) },
                    new() { Name = "Labour",   Data = BuildSeries(labInvs,    x => x.Date, x => x.GrandTotal) },
                    new() { Name = "Sub-Con",  Data = BuildSeries(subconInvs, x => x.Date, x => x.GrandTotal) },
                };

                // ── 6. DONUT CATEGORY SPLIT ───────────────────────────────────
                var businessSplit = new List<BusinessDataDto>
                {
                    new() { Category = "Sales",    Value = mfgInvs.Sum(x => x.GrandTotal)    },
                    new() { Category = "Purchase", Value = purInvs.Sum(x => x.GrandTotal)    },
                    new() { Category = "Export",   Value = expInvs.Sum(x => x.GrandTotal)    },
                    new() { Category = "Labour",   Value = labInvs.Sum(x => x.GrandTotal)    },
                    new() { Category = "Sub-Con",  Value = subconInvs.Sum(x => x.GrandTotal) },
                }
                .Where(b => b.Value > 0)
                .ToList();

                // ── 7. COMBINED RECENT TRANSACTIONS ───────────────────────────
                var txList = new List<TransactionDto>();

                txList.AddRange(mfgInvs.Select(i => new TransactionDto
                {
                    DocNo = i.DocNo,
                    Party = i.Customer,
                    Type = "Sales",
                    Date = i.Date.ToString("dd-MMM-yyyy"),
                    Amount = FormatCurrency(i.GrandTotal),
                    Status = "Completed",
                    StatusClass = "done"
                }));

                txList.AddRange(purInvs.Select(i => new TransactionDto
                {
                    DocNo = i.DocNo,
                    Party = "Vendor",
                    Type = "Purchase",
                    Date = i.Date.ToString("dd-MMM-yyyy"),
                    Amount = FormatCurrency(i.GrandTotal),
                    Status = "Completed",
                    StatusClass = "done"
                }));

                txList.AddRange(expInvs.Select(i => new TransactionDto
                {
                    DocNo = i.DocNo,
                    Party = "-",
                    Type = "Export",
                    Date = i.Date.ToString("dd-MMM-yyyy"),
                    Amount = FormatCurrency(i.GrandTotal),
                    Status = "Completed",
                    StatusClass = "done"
                }));

                txList.AddRange(labInvs.Select(i => new TransactionDto
                {
                    DocNo = i.DocNo,
                    Party = "-",
                    Type = "Labour",
                    Date = i.Date.ToString("dd-MMM-yyyy"),
                    Amount = FormatCurrency(i.GrandTotal),
                    Status = "Completed",
                    StatusClass = "done"
                }));

                txList.AddRange(subconInvs.Select(i => new TransactionDto
                {
                    DocNo = i.DocNo,
                    Party = "-",
                    Type = "Sub-Con",
                    Date = i.Date.ToString("dd-MMM-yyyy"),
                    Amount = FormatCurrency(i.GrandTotal),
                    Status = "Completed",
                    StatusClass = "done"
                }));

                var recentTx = txList
                    .OrderByDescending(t =>
                        DateTime.ParseExact(t.Date, "dd-MMM-yyyy", CultureInfo.InvariantCulture))
                    .Take(10)
                    .ToList();

                return new OverviewDto
                {
                    SalesTrend = salesTrend,
                    BusinessSplit = businessSplit,
                    Transactions = recentTx,
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error occurred while loading dashboard overview.");
                return new OverviewDto
                {
                    SalesTrend = new List<ChartSeriesDto>(),
                    BusinessSplit = new List<BusinessDataDto>(),
                    Transactions = new List<TransactionDto>()
                };
            }
        }

        #endregion OVERVIEW TAB


        // ─────────────────────────────────────────────────────────────────────
        //  PRODUCTION TAB
        // ─────────────────────────────────────────────────────────────────────
        public async Task<ProductionDto> GetProductionAsync(DashboardFilterDto filter)
        {
            //var from = filter.FromDate.Date;
            //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

            //// TODO: replace _db.WorkOrders and column names (.CreatedDate, .StatusName, .ProductName, .PlannedQty)
            //var workOrders = await _db.WorkOrders
            //    .Where(w => w.CreatedDate >= from && w.CreatedDate <= to)
            //    .ToListAsync();

            //var outputChart = await _db.WorkOrders
            //    .Where(w => w.CreatedDate >= from && w.CreatedDate <= to && w.StatusName == "Completed")
            //    .GroupBy(w => w.CreatedDate.Month)
            //    .Select(g => new ChartPointDto
            //    {
            //        Label = new DateTime(DateTime.Today.Year, g.Key, 1).ToString("MMM"),
            //        Value = g.Sum(w => w.PlannedQty)
            //    })
            //    .OrderBy(p => p.Label)
            //    .ToListAsync();

            //return new ProductionDto
            //{
            //    TotalWorkOrders = workOrders.Count,
            //    Completed = workOrders.Count(w => w.StatusName == "Completed"),
            //    InProgress = workOrders.Count(w => w.StatusName == "In Progress"),
            //    OnHold = workOrders.Count(w => w.StatusName == "On Hold"),
            //    OutputChart = outputChart,
            //    WorkOrders = workOrders.Take(10).Select(w => new WorkOrderDto
            //    {
            //        Id = w.WorkOrderNo,
            //        Product = w.ProductName,
            //        Status = w.StatusName,
            //        StatusClass = MapStatusClass(w.StatusName),
            //    }).ToList(),
            //};
            return new ProductionDto();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  INVENTORY TAB
        // ─────────────────────────────────────────────────────────────────────
        public async Task<InventoryDto> GetInventoryAsync(DashboardFilterDto filter)
        {
            //var from = filter.FromDate.Date;
            //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

            //// TODO: replace _db.InventoryItems and column names
            ////       (.ItemCode, .ItemName, .Category, .QtyIn, .QtyOut, .ClosingBalance, .Location, .CurrentStock)
            //var items = await _db.InventoryItems
            //    .Where(i => i.TransactionDate >= from && i.TransactionDate <= to)
            //    .Select(i => new InventoryItemDto
            //    {
            //        Code = i.ItemCode,
            //        Name = i.ItemName,
            //        Category = i.Category,
            //        In = i.QtyIn,
            //        Out = i.QtyOut,
            //        Balance = i.ClosingBalance,
            //        Location = i.Location,
            //    })
            //    .ToListAsync();

            //// Low-stock alerts: items whose current stock is below threshold
            //// TODO: replace _db.Items and threshold column
            //var lowStock = await _db.Items
            //    .Where(i => i.CurrentStock <= i.ReorderLevel)
            //    .OrderBy(i => i.CurrentStock)
            //    .Take(10)
            //    .Select(i => new StockAlertDto
            //    {
            //        Name = i.ItemName,
            //        Qty = i.CurrentStock,
            //    })
            //    .ToListAsync();

            //// Chart: stock per category
            //var levelChart = await _db.Items
            //    .GroupBy(i => i.Category)
            //    .Select(g => new ChartPointDto
            //    {
            //        Label = g.Key,
            //        Value = g.Sum(i => i.CurrentStock),
            //    })
            //    .ToListAsync();

            //return new InventoryDto
            //{
            //    LevelChart = levelChart,
            //    LowStock = lowStock,
            //    Items = items,
            //};

            return new InventoryDto();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  FINANCE TAB
        // ─────────────────────────────────────────────────────────────────────
        public async Task<FinanceDto> GetFinanceAsync(DashboardFilterDto filter)
        {
            //var from = filter.FromDate.Date;
            //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

            //// TODO: replace _db.Receipts, _db.Payments, _db.Expenses
            ////       and column names (.ReceiptDate, .Amount, .PaymentDate, .ExpenseDate, .Category)
            //var totalIncome = await _db.Receipts.Where(r => r.ReceiptDate >= from && r.ReceiptDate <= to).SumAsync(r => r.Amount);
            //var totalExpense = await _db.Payments.Where(p => p.PaymentDate >= from && p.PaymentDate <= to).SumAsync(p => p.Amount);
            //var arPending = await _db.Receipts.Where(r => !r.IsSettled).SumAsync(r => r.Amount);
            //var apPending = await _db.Payments.Where(p => !p.IsPaid).SumAsync(p => p.Amount);

            //// Monthly cashflow
            //var cashflowIn = await _db.Receipts
            //    .Where(r => r.ReceiptDate >= from && r.ReceiptDate <= to)
            //    .GroupBy(r => r.ReceiptDate.Month)
            //    .Select(g => new ChartPointDto
            //    {
            //        Label = new DateTime(DateTime.Today.Year, g.Key, 1).ToString("MMM"),
            //        Value = g.Sum(r => r.Amount) / 100000m, // convert to Lakhs
            //    })
            //    .OrderBy(p => p.Label)
            //    .ToListAsync();

            //var cashflowOut = await _db.Payments
            //    .Where(p => p.PaymentDate >= from && p.PaymentDate <= to)
            //    .GroupBy(p => p.PaymentDate.Month)
            //    .Select(g => new ChartPointDto
            //    {
            //        Label = new DateTime(DateTime.Today.Year, g.Key, 1).ToString("MMM"),
            //        Value = g.Sum(p => p.Amount) / 100000m,
            //    })
            //    .OrderBy(p => p.Label)
            //    .ToListAsync();

            //// Expense breakdown by category
            //var expenseBreak = await _db.Expenses
            //    .Where(e => e.ExpenseDate >= from && e.ExpenseDate <= to)
            //    .GroupBy(e => e.Category)
            //    .Select(g => new BusinessDataDto
            //    {
            //        Category = g.Key,
            //        Value = g.Sum(e => e.Amount),
            //    })
            //    .ToListAsync();

            //return new FinanceDto
            //{
            //    NetProfit = FormatCurrency(totalIncome - totalExpense),
            //    TotalExpense = FormatCurrency(totalExpense),
            //    ArPending = FormatCurrency(arPending),
            //    ApPending = FormatCurrency(apPending),
            //    CashflowIn = cashflowIn,
            //    CashflowOut = cashflowOut,
            //    ExpenseBreak = expenseBreak,
            //};
            return new FinanceDto();
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HR TAB
        // ─────────────────────────────────────────────────────────────────────
        public async Task<HrDto> GetHrAsync(DashboardFilterDto filter)
        {
            //var from = filter.FromDate.Date;
            //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

            //// TODO: replace _db.Employees, _db.Attendance and column names
            //var deptSplit = await _db.Employees
            //    .Where(e => e.IsActive)
            //    .GroupBy(e => e.Department)
            //    .Select(g => new BusinessDataDto
            //    {
            //        Category = g.Key,
            //        Value = g.Count(),
            //    })
            //    .ToListAsync();

            //// Attendance % per day this week
            //var attendanceWeek = await _db.Attendance
            //    .Where(a => a.AttendanceDate >= from && a.AttendanceDate <= to)
            //    .GroupBy(a => a.AttendanceDate)
            //    .Select(g => new ChartPointDto
            //    {
            //        Label = g.Key.ToString("ddd"),
            //        Value = (decimal)g.Count(a => a.IsPresent) / g.Count() * 100,
            //    })
            //    .OrderBy(p => p.Label)
            //    .ToListAsync();

            //var employees = await _db.Employees
            //    .Where(e => e.IsActive)
            //    .OrderBy(e => e.Name)
            //    .Select(e => new EmployeeDto
            //    {
            //        Name = e.Name,
            //        Dept = e.Department,
            //        Role = e.Designation,
            //        Status = e.EmploymentStatus,
            //        StatusClass = MapStatusClass(e.EmploymentStatus),
            //        Attendance = e.AttendancePercent,
            //    })
            //    .ToListAsync();

            //return new HrDto
            //{
            //    DeptSplit = deptSplit,
            //    AttendanceWeek = attendanceWeek,
            //    Employees = employees,
            //};
            return new HrDto();
        }

        #region SALES TAB

        public async Task<SalesDto> GetSalesAsync(DashboardFilterDto filter)
        {
            try
            {
                var from = filter.FromDate.Date;
                var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                // ───────────────── SALES INVOICES ─────────────────

                var salesInvs = await _unitOfWork.MfgInvs.GetQueryable()
                    .Where(s =>
                        s.InvDateNow >= from &&
                        s.InvDateNow <= to)
                    .ToListAsync();

                // ───────────────── ACTUAL SALES CHART ─────────────

                var actualSales = salesInvs
                    .GroupBy(s => s.InvDateNow.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Value = g.Sum(x => x.GrandTotal) / 100000m
                    })
                    .OrderBy(x => x.Date)
                    .Select(x => new ChartPointDto
                    {
                        Label = x.Date.ToString("dd/MMM"),
                        Value = x.Value
                    })
                    .ToList();

                // ───────────────── TARGET SALES CHART ─────────────

                var targetSalesRaw = await _unitOfWork.MfgPos.GetQueryable()
                    .Where(t =>
                        t.PODateNow >= from &&
                        t.PODateNow <= to)
                    .GroupBy(t => t.PODateNow.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Value = g.Sum(x => x.GrandTotal) / 100000m
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                var targetSales = targetSalesRaw
                    .Select(x => new ChartPointDto
                    {
                        Label = x.Date.ToString("dd/MMM"),
                        Value = x.Value
                    })
                    .ToList();

                // ───────────────── TOP CUSTOMERS ──────────────────

                var topCustomersRaw = await _unitOfWork.MfgInvs.GetQueryable()
                    .Where(s =>
                        s.InvDateNow >= from &&
                        s.InvDateNow <= to)
                    .GroupBy(s => s.Customer.CustName)
                    .Select(g => new
                    {
                        Name = g.Key,
                        Orders = g.Count(),
                        Revenue = g.Sum(x => x.GrandTotal)
                    })
                    .OrderByDescending(x => x.Revenue)
                    .Take(5)
                    .ToListAsync();

                var topCustomers = topCustomersRaw
                    .Select(x => new TopCustomerDto
                    {
                        Name = x.Name,
                        Orders = x.Orders,
                        Revenue = FormatCurrency(x.Revenue)
                    })
                    .ToList();

                // ───────────────── RECENT SALES ORDERS ────────────

                var recentTransactions = await _unitOfWork.MfgInvs.GetQueryable()
                    .Where(o =>
                        o.InvDateNow >= from &&
                        o.InvDateNow <= to)
                    .OrderByDescending(o => o.InvDateNow)
                    .Take(20)
                    .Select(o => new MfgInvVM
                    {
                        InvNo = $"{o.Prefix}{o.InvNo}{o.Suffix}",
                        InvDate = o.InvDate,
                        CustName = o.Customer.CustName,
                        NoOfItems = o.NoOfItems,
                        GrandTotal = o.GrandTotal,
                        InvTally = o.InvTally,
                        PoShortClose = o.PoShortClose,
                        IsCancel = o.IsCancel,
                        Balance = o.Balance
                    })
                    .ToListAsync();

                // ───────────────── PAYMENT STATUS COUNTS ──────────

                var total = salesInvs.Count;

                var completed = salesInvs.Count(x =>
                    x.Balance == 0 &&
                    !x.IsCancel);

                var pending = salesInvs.Count(x =>
                    x.Balance > 0 &&
                    !x.IsCancel);

                var cancelled = salesInvs.Count(x =>
                    x.IsCancel);

                // ───────────────── RETURN ─────────────────────────

                return new SalesDto
                {
                    Total = total,

                    PayDone = completed,

                    PayPending = pending,

                    Cancelled = cancelled,

                    ActualSales = actualSales,

                    TargetSales = targetSales,

                    TopCustomers = topCustomers,

                    Orders = recentTransactions
                };
            }

            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Error occurred while loading sales dashboard.");

                return new SalesDto
                {
                    Total = 0,

                    PayDone = 0,

                    PayPending = 0,

                    Cancelled = 0,

                    ActualSales = new List<ChartPointDto>(),

                    TargetSales = new List<ChartPointDto>(),

                    TopCustomers = new List<TopCustomerDto>(),

                    Orders = new List<MfgInvVM>()
                };
            }
        }

        #endregion SALES TAB


        // ═════════════════════════════════════════════════════════════════════
        //  LABOUR / JOB WORK TAB
        // ═════════════════════════════════════════════════════════════════════
        public async Task<LabourDto> GetLabourAsync(DashboardFilterDto filter)
        {
            try
            {
                //var from = filter.FromDate.Date;
                //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                //// ── Fetch Labour POs (MfgPOs with MfgORLab == true) ───────────
                //var labPOs = await _unitOfWork.MfgPos.GetQueryable()
                //    .Where(p => p.MfgORLab && p.PODateNow >= from && p.PODateNow <= to)
                //    .Select(p => new
                //    {
                //        Date = p.PODateNow,
                //        p.GrandTotal,
                //        PONo = p.PONo,
                //        Customer = p.Customer != null ? p.Customer.CustName : "-",
                //    })
                //    .ToListAsync();

                //// ── Fetch Labour Invoices ─────────────────────────────────────
                //var labInvs = await _unitOfWork.LabInvs.GetQueryable()
                //    .Where(i => i.LabInvDateNow >= from && i.LabInvDateNow <= to)
                //    .Select(i => new
                //    {
                //        Date = i.LabInvDateNow,
                //        i.GrandTotal,
                //        i.Balance,
                //        i.InvCancel,
                //        InvNo = i.LabInvNo,
                //        PONo = i.LabPO != null ? i.LabPO.PONo : "-",
                //        Customer = i.LabPO != null && i.LabPO.Customer != null
                //                        ? i.LabPO.Customer.CustName
                //                        : "-",
                //    })
                //    .ToListAsync();

                //// ── Build time-series slots ───────────────────────────────────
                //var slots = BuildSlots(from, to, filter.GroupBy);
                //string GetSlotKey(DateTime dt) => filter.GroupBy switch
                //{
                //    "Hour" => $"{from:yyyy-MM-dd} {dt.Hour:00}",
                //    "Day" => dt.ToString("ddd"),
                //    "Week" => $"W{GetWeekNumber(dt, from)}",
                //    "Month" => dt.ToString("MMM"),
                //    _ => dt.Date.ToString("yyyy-MM-dd")
                //};

                //var poTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = labPOs
                //        .Where(p => GetSlotKey(p.Date) == s.Key)
                //        .Sum(p => p.GrandTotal)
                //}).ToList();

                //var invTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = labInvs
                //        .Where(i => GetSlotKey(i.Date) == s.Key)
                //        .Sum(i => i.GrandTotal)
                //}).ToList();

                //// ── Payment split: Paid vs Pending ────────────────────────────
                //var paid = labInvs.Where(i => i.Balance == 0 && !i.InvCancel).Sum(i => i.GrandTotal);
                //var pending = labInvs.Where(i => i.Balance > 0 && !i.InvCancel).Sum(i => i.Balance);

                //var paymentSplit = new List<BusinessDataDto>
                //{
                //    new() { Category = "Paid",    Value = paid    },
                //    new() { Category = "Pending", Value = pending },
                //}
                //.Where(b => b.Value > 0)
                //.ToList();

                //// ── Pending amount ────────────────────────────────────────────
                //var pendingAmount = labInvs
                //    .Where(i => i.Balance > 0 && !i.InvCancel)
                //    .Sum(i => i.Balance);

                //// ── Invoice rows ──────────────────────────────────────────────
                //var invoiceRows = labInvs
                //    .OrderByDescending(i => i.Date)
                //    .Take(20)
                //    .Select(i => new GenericInvRowDto
                //    {
                //        InvNo = i.InvNo,
                //        PONo = i.PONo,
                //        Date = i.Date.ToString("dd-MMM-yyyy"),
                //        Customer = i.Customer,
                //        GrandTotal = FormatCurrency(i.GrandTotal),
                //        Balance = FormatCurrency(i.Balance),
                //        Status = i.InvCancel ? "Cancelled" : i.Balance == 0 ? "Paid" : "Pending",
                //        StatusClass = i.InvCancel ? "failed" : i.Balance == 0 ? "done" : "pending",
                //    })
                //    .ToList();

                //return new LabourDto
                //{
                //    TotalOrders = labPOs.Count,
                //    TotalInvoices = labInvs.Count,
                //    TotalValue = FormatCurrency(labPOs.Sum(p => p.GrandTotal)),
                //    PendingAmount = FormatCurrency(pendingAmount),
                //    POTrend = poTrend,
                //    InvTrend = invTrend,
                //    PaymentSplit = paymentSplit,
                //    Invoices = invoiceRows,
                //};

                return new LabourDto();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "GetLabourAsync failed.");
                return new LabourDto
                {
                    POTrend = new(),
                    InvTrend = new(),
                    PaymentSplit = new(),
                    Invoices = new(),
                };
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  PURCHASE TAB
        // ═════════════════════════════════════════════════════════════════════
        public async Task<PurchaseDto> GetPurchaseAsync(DashboardFilterDto filter)
        {
            try
            {
                //var from = filter.FromDate.Date;
                //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                //// ── Purchase POs (PurchORSubCon == false) ─────────────────────
                //var purPOs = await _unitOfWork.PurchPos.GetQueryable()
                //    .Where(p => !p.PurchORSubCon && p.PODateNow >= from && p.PODateNow <= to)
                //    .Select(p => new
                //    {
                //        Date = p.PODateNow,
                //        p.GrandTotal,
                //        PONo = p.PONo,
                //        Vendor = p.Vendor != null ? p.Vendor.VendorName : "-",
                //    })
                //    .ToListAsync();

                //// ── Purchase Invoices ─────────────────────────────────────────
                //var purInvs = await _unitOfWork.PurchaseInvoices.GetQueryable()
                //    .Where(i => i.InvDateNow >= from && i.InvDateNow <= to)
                //    .Select(i => new
                //    {
                //        Date = i.InvDateNow,
                //        i.GrandTotal,
                //        i.Balance,
                //        i.InvCancel,
                //        InvNo = i.InvNo,
                //        PONo = i.PurchPO != null ? i.PurchPO.PONo : "-",
                //        Vendor = i.PurchPO != null && i.PurchPO.Vendor != null
                //                        ? i.PurchPO.Vendor.VendorName
                //                        : "-",
                //    })
                //    .ToListAsync();

                //// ── Time-series ───────────────────────────────────────────────
                //var slots = BuildSlots(from, to, filter.GroupBy);
                //string GetSlotKey(DateTime dt) => filter.GroupBy switch
                //{
                //    "Hour" => $"{from:yyyy-MM-dd} {dt.Hour:00}",
                //    "Day" => dt.ToString("ddd"),
                //    "Week" => $"W{GetWeekNumber(dt, from)}",
                //    "Month" => dt.ToString("MMM"),
                //    _ => dt.Date.ToString("yyyy-MM-dd")
                //};

                //var poTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = purPOs.Where(p => GetSlotKey(p.Date) == s.Key).Sum(p => p.GrandTotal)
                //}).ToList();

                //var invTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = purInvs.Where(i => GetSlotKey(i.Date) == s.Key).Sum(i => i.GrandTotal)
                //}).ToList();

                //// ── Vendor split (top 6 vendors by invoice value) ─────────────
                //var vendorSplit = purInvs
                //    .GroupBy(i => i.Vendor)
                //    .Select(g => new BusinessDataDto
                //    {
                //        Category = g.Key,
                //        Value = g.Sum(x => x.GrandTotal)
                //    })
                //    .Where(b => b.Value > 0)
                //    .OrderByDescending(b => b.Value)
                //    .Take(6)
                //    .ToList();

                //// ── Pending ───────────────────────────────────────────────────
                //var pendingAmount = purInvs
                //    .Where(i => i.Balance > 0 && !i.InvCancel)
                //    .Sum(i => i.Balance);

                //// ── Invoice rows ──────────────────────────────────────────────
                //var invoiceRows = purInvs
                //    .OrderByDescending(i => i.Date)
                //    .Take(20)
                //    .Select(i => new GenericInvRowDto
                //    {
                //        InvNo = i.InvNo,
                //        PONo = i.PONo,
                //        Date = i.Date.ToString("dd-MMM-yyyy"),
                //        Vendor = i.Vendor,
                //        GrandTotal = FormatCurrency(i.GrandTotal),
                //        Balance = FormatCurrency(i.Balance),
                //        Status = i.InvCancel ? "Cancelled" : i.Balance == 0 ? "Paid" : "Pending",
                //        StatusClass = i.InvCancel ? "failed" : i.Balance == 0 ? "done" : "pending",
                //    })
                //    .ToList();

                //return new PurchaseDto
                //{
                //    TotalOrders = purPOs.Count,
                //    TotalInvoices = purInvs.Count,
                //    TotalValue = FormatCurrency(purPOs.Sum(p => p.GrandTotal)),
                //    PendingAmount = FormatCurrency(pendingAmount),
                //    POTrend = poTrend,
                //    InvTrend = invTrend,
                //    VendorSplit = vendorSplit,
                //    Invoices = invoiceRows,
                //};
                return new PurchaseDto();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "GetPurchaseAsync failed.");
                return new PurchaseDto
                {
                    POTrend = new(),
                    InvTrend = new(),
                    VendorSplit = new(),
                    Invoices = new(),
                };
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  SUBCONTRACT TAB
        // ═════════════════════════════════════════════════════════════════════
        public async Task<SubcontractDto> GetSubcontractAsync(DashboardFilterDto filter)
        {
            try
            {
                //var from = filter.FromDate.Date;
                //var to = filter.ToDate.Date.AddDays(1).AddTicks(-1);

                //// ── Subcontract POs (PurchORSubCon == true) ───────────────────
                //var subPOs = await _unitOfWork.PurchPos.GetQueryable()
                //    .Where(p => p.PurchORSubCon && p.PODateNow >= from && p.PODateNow <= to)
                //    .Select(p => new
                //    {
                //        Date = p.PODateNow,
                //        p.GrandTotal,
                //        PONo = p.PONo,
                //        Contractor = p.Vendor != null ? p.Vendor.VendorName : "-",
                //    })
                //    .ToListAsync();

                //// ── Subcontract Invoices ───────────────────────────────────────
                //var subInvs = await _unitOfWork.SubConInvs.GetQueryable()
                //    .Where(i => i.InvDateNow >= from && i.InvDateNow <= to)
                //    .Select(i => new
                //    {
                //        Date = i.InvDateNow,
                //        i.GrandTotal,
                //        i.Balance,
                //        i.InvCancel,
                //        InvNo = i.InvNo,
                //        //PONo = i.SubConPO != null ? i.SubConPO.PONo : "-",
                //        //Contractor = i.SubConPO != null && i.SubConPO.Vendor != null
                //        //                ? i.SubConPO.Vendor.VendorName
                //        //                : "-",
                //    })
                //    .ToListAsync();

                //// ── Time-series ───────────────────────────────────────────────
                //var slots = BuildSlots(from, to, filter.GroupBy);
                //string GetSlotKey(DateTime dt) => filter.GroupBy switch
                //{
                //    "Hour" => $"{from:yyyy-MM-dd} {dt.Hour:00}",
                //    "Day" => dt.ToString("ddd"),
                //    "Week" => $"W{GetWeekNumber(dt, from)}",
                //    "Month" => dt.ToString("MMM"),
                //    _ => dt.Date.ToString("yyyy-MM-dd")
                //};

                //var poTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = subPOs.Where(p => GetSlotKey(p.Date) == s.Key).Sum(p => p.GrandTotal)
                //}).ToList();

                //var invTrend = slots.Select(s => new ChartPointDto
                //{
                //    Label = s.Label,
                //    Value = subInvs.Where(i => GetSlotKey(i.Date) == s.Key).Sum(i => i.GrandTotal)
                //}).ToList();

                //// ── Contractor split ──────────────────────────────────────────
                //var contractorSplit = subInvs
                //    .GroupBy(i => i.Contractor)
                //    .Select(g => new BusinessDataDto
                //    {
                //        Category = g.Key,
                //        Value = g.Sum(x => x.GrandTotal)
                //    })
                //    .Where(b => b.Value > 0)
                //    .OrderByDescending(b => b.Value)
                //    .Take(6)
                //    .ToList();

                //// ── Pending ───────────────────────────────────────────────────
                //var pendingAmount = subInvs
                //    .Where(i => i.Balance > 0 && !i.InvCancel)
                //    .Sum(i => i.Balance);

                //// ── Invoice rows ──────────────────────────────────────────────
                //var invoiceRows = subInvs
                //    .OrderByDescending(i => i.Date)
                //    .Take(20)
                //    .Select(i => new GenericInvRowDto
                //    {
                //        InvNo = i.InvNo,
                //        PONo = i.PONo,
                //        Date = i.Date.ToString("dd-MMM-yyyy"),
                //        Contractor = i.Contractor,
                //        GrandTotal = FormatCurrency(i.GrandTotal),
                //        Balance = FormatCurrency(i.Balance),
                //        Status = i.InvCancel ? "Cancelled" : i.Balance == 0 ? "Paid" : "Pending",
                //        StatusClass = i.InvCancel ? "failed" : i.Balance == 0 ? "done" : "pending",
                //    })
                //    .ToList();

                //return new SubcontractDto
                //{
                //    TotalOrders = subPOs.Count,
                //    TotalInvoices = subInvs.Count,
                //    ContractValue = FormatCurrency(subPOs.Sum(p => p.GrandTotal)),
                //    PendingAmount = FormatCurrency(pendingAmount),
                //    POTrend = poTrend,
                //    InvTrend = invTrend,
                //    ContractorSplit = contractorSplit,
                //    Invoices = invoiceRows,
                //};
                return new SubcontractDto();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "GetSubcontractAsync failed.");
                return new SubcontractDto
                {
                    POTrend = new(),
                    InvTrend = new(),
                    ContractorSplit = new(),
                    Invoices = new(),
                };
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Converts a decimal to a compact Indian-currency string.
        /// e.g. 3,44,43,029 → "₹3.44Cr"  |  84,000 → "₹84K"
        /// </summary>
        private static string FormatCurrency(decimal value)
        {
            return value switch
            {
                >= 10_000_000 => $"₹{value / 10_000_000m:0.##}Cr",
                >= 100_000 => $"₹{value / 100_000m:0.##}L",
                >= 1_000 => $"₹{value / 1_000m:0.##}K",
                _ => $"₹{value:0.##}",
            };
        }

        /// <summary>
        /// Maps status strings to CSS class names used in the Razor UI.
        /// Extend the switch as needed to cover your status values.
        /// </summary>
        private static string MapStatusClass(string status) => status?.ToLower() switch
        {
            "completed" or "done" or "shipped" or "active" => "done",
            "in progress" or "processing" or "confirmed"
                         or "pending" or "on leave" => "pending",
            "on hold" or "failed" or "cancelled" => "failed",
            _ => "pending",
        };

        private static List<(string Key, string Label)> BuildSlots(
            DateTime from, DateTime to, string groupBy)
        {
            var slots = new List<(string Key, string Label)>();

            switch (groupBy)
            {
                case "Hour":
                    // 24 hours of the selected day (or starting day for multi-day)
                    for (int h = 0; h < 24; h++)
                    {
                        var dt = from.AddHours(h);
                        var key = $"{from:yyyy-MM-dd} {h:00}";
                        var lbl = dt.ToString("hh tt", CultureInfo.InvariantCulture); // 12 AM … 11 PM
                        slots.Add((key, lbl));
                    }
                    break;

                case "Day":
                    // One slot per distinct day-of-week in the range (Mon, Tue, …)
                    var daysSeen = new HashSet<string>();
                    for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                    {
                        var key = d.ToString("ddd");
                        if (daysSeen.Add(key))
                            slots.Add((key, key)); // Label = "Mon", "Tue" …
                    }
                    break;

                case "Week":
                    // Week 1 = days 0-6 from 'from', Week 2 = days 7-13, …
                    var weekStart = from.Date;
                    int wNum = 1;
                    while (weekStart <= to.Date)
                    {
                        slots.Add(($"W{wNum}", $"Week {wNum}"));
                        weekStart = weekStart.AddDays(7);
                        wNum++;
                    }
                    break;

                case "Month":
                    // One slot per calendar month in the range
                    var month = new DateTime(from.Year, from.Month, 1);
                    while (month <= to)
                    {
                        var key = month.ToString("MMM");
                        slots.Add((key, key)); // Label = "Jan", "Feb" …
                        month = month.AddMonths(1);
                    }
                    break;

                default:
                    // Daily fallback — "01 May", "02 May" …
                    for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                        slots.Add((d.ToString("yyyy-MM-dd"), d.ToString("dd MMM")));
                    break;
            }

            return slots;
        }

        /// <summary>
        /// Returns the 1-based week number of <paramref name="dt"/> relative to
        /// the filter start date (week 1 = days 0-6, week 2 = days 7-13, …).
        /// </summary>
        private static int GetWeekNumber(DateTime dt, DateTime from)
            => (int)Math.Floor((dt.Date - from.Date).TotalDays / 7) + 1;


    }
}