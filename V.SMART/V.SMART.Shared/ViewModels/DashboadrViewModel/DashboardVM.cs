using System;
using System.Collections.Generic;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.MfgInvVM;

namespace V.SMART.Shared.ViewModels.DashboadrViewModel
{
    // ─── Period Filter ────────────────────────────────────────────────────────
    public class DashboardFilterDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Period { get; set; } = "This Week";

        /// <summary>
        /// Controls how chart X-axis is grouped.
        /// "Hour"  → 12 AM, 01 AM … 11 PM       (Today)
        /// "Day"   → Mon, Tue, Wed …              (This Week)
        /// "Week"  → Week 1, Week 2 …             (This Month)
        /// "Month" → Jan, Feb, Mar …              (Quarter / Year)
        /// </summary>
        public string GroupBy { get; set; } = "Day";
    }

    // ─── Summary Cards ────────────────────────────────────────────────────────
    public class DashboardSummaryDto
    {
        public SummaryCardDto Payment { get; set; } = new();
        public SummaryCardDto Receipt { get; set; } = new();
        public SummaryCardDto SalesEnquiryQuote { get; set; } = new();
        public SummaryCardDto Sales { get; set; } = new();
        public SummaryCardDto Labour { get; set; } = new();
        public SummaryCardDto Purchase { get; set; } = new();
        public SummaryCardDto SubContract { get; set; } = new();
        public SummaryCardDto Export { get; set; } = new();
    }

    public class SummaryCardDto
    {
        public string V1 { get; set; } = "0";
        public string V2 { get; set; } = "₹0";
        public string V3 { get; set; } = "0";
        public string V4 { get; set; } = "₹0";
    }

    // ─── Chart Points ─────────────────────────────────────────────────────────
    public class ChartPointDto
    {
        public string Label { get; set; } = "";
        public decimal Value { get; set; }
    }

    // ─── Multi-Series (Line Chart) ────────────────────────────────────────────
    public class ChartSeriesDto
    {
        public string Name { get; set; } = "";
        public List<ChartPointDto> Data { get; set; } = new();
    }

    // ─── Overview ─────────────────────────────────────────────────────────────
    public class OverviewDto
    {
        /// <summary>One series per trade type: Sales, Purchase, Export, Labour, Sub-Con</summary>
        public List<ChartSeriesDto> SalesTrend { get; set; } = new();
        public List<BusinessDataDto> BusinessSplit { get; set; } = new();
        public List<TransactionDto> Transactions { get; set; } = new();
    }

    public class BusinessDataDto
    {
        public string Category { get; set; } = "";
        public decimal Value { get; set; }
    }

    public class TransactionDto
    {
        public string DocNo { get; set; } = "";
        public string Party { get; set; } = "";
        public string Type { get; set; } = "";
        public string Date { get; set; } = "";
        public string Amount { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusClass { get; set; } = ""; // done | pending | failed
    }

    // ─── Production ───────────────────────────────────────────────────────────
    public class ProductionDto
    {
        public int TotalWorkOrders { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int OnHold { get; set; }

        public List<ChartPointDto> OutputChart { get; set; } = new();
        public List<WorkOrderDto> WorkOrders { get; set; } = new();
    }

    public class WorkOrderDto
    {
        public string Id { get; set; } = "";
        public string Product { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusClass { get; set; } = "";
    }

    // ─── Inventory ────────────────────────────────────────────────────────────
    public class InventoryDto
    {
        public List<ChartPointDto> LevelChart { get; set; } = new();
        public List<StockAlertDto> LowStock { get; set; } = new();
        public List<InventoryItemDto> Items { get; set; } = new();
    }

    public class StockAlertDto
    {
        public string Name { get; set; } = "";
        public int Qty { get; set; }
    }

    public class InventoryItemDto
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public int In { get; set; }
        public int Out { get; set; }
        public int Balance { get; set; }
        public string Location { get; set; } = "";
    }

    // ─── Finance ──────────────────────────────────────────────────────────────
    public class FinanceDto
    {
        public string NetProfit { get; set; } = "₹0";
        public string TotalExpense { get; set; } = "₹0";
        public string ArPending { get; set; } = "₹0";
        public string ApPending { get; set; } = "₹0";

        public List<ChartPointDto> CashflowIn { get; set; } = new();
        public List<ChartPointDto> CashflowOut { get; set; } = new();
        public List<BusinessDataDto> ExpenseBreak { get; set; } = new();
    }

    // ─── HR ───────────────────────────────────────────────────────────────────
    public class HrDto
    {
        public List<BusinessDataDto> DeptSplit { get; set; } = new();
        public List<ChartPointDto> AttendanceWeek { get; set; } = new();
        public List<EmployeeDto> Employees { get; set; } = new();
    }

    public class EmployeeDto
    {
        public string Name { get; set; } = "";
        public string Dept { get; set; } = "";
        public string Role { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusClass { get; set; } = "";
        public int Attendance { get; set; }
    }

    // ─── Sales ────────────────────────────────────────────────────────────────

    public class SalesDto
    {
        public int TotalPo { get; set; } = 0;
        public int CompltedPo { get; set; } = 0;
        public int PoPending { get; set; } = 0;
        public int PoCancelled { get; set; } = 0;
        public int PoShortClosed { get; set; } = 0;


        public int Total { get; set; } = 0;
        public int PayDone { get; set; } = 0;
        public int PayPending { get; set; } = 0;
        public int Cancelled { get; set; } = 0;
        public List<ChartPointDto> ActualSales { get; set; } = new();
        public List<ChartPointDto> TargetSales { get; set; } = new();
        public List<TopCustomerDto> TopCustomers { get; set; } = new();
        public List<MfgInvVM> Orders { get; set; } = new();
    }

    public class TopCustomerDto
    {
        public string Name { get; set; } = "";
        public int Orders { get; set; }
        public string Revenue { get; set; } = "";
    }


    // ── NEW: Generic invoice row for Labour / Purchase / Subcontract tables ──
    public class GenericInvRowDto
    {
        public string? InvNo { get; set; }
        public string? PONo { get; set; }
        public string? Date { get; set; }
        public string? Customer { get; set; }   // Labour: job customer
        public string? Vendor { get; set; }   // Purchase: vendor name
        public string? Contractor { get; set; }   // Subcontract: contractor name
        public string GrandTotal { get; set; } = "—";
        public string Balance { get; set; } = "—";
        public string? Status { get; set; }
        public string? StatusClass { get; set; }
    }

    // ── NEW: LabourDto ───────────────────────────────────────────────────────
    public class LabourDto
    {
        public int TotalOrders { get; set; }
        public int TotalInvoices { get; set; }
        public string TotalValue { get; set; } = "—";
        public string PendingAmount { get; set; } = "—";

        public List<ChartPointDto> POTrend { get; set; } = new();
        public List<ChartPointDto> InvTrend { get; set; } = new();
        public List<BusinessDataDto> PaymentSplit { get; set; } = new();
        public List<GenericInvRowDto> Invoices { get; set; } = new();
    }

    // ── NEW: PurchaseDto ─────────────────────────────────────────────────────
    public class PurchaseDto
    {
        public int TotalOrders { get; set; }
        public int TotalInvoices { get; set; }
        public string TotalValue { get; set; } = "—";
        public string PendingAmount { get; set; } = "—";

        public List<ChartPointDto> POTrend { get; set; } = new();
        public List<ChartPointDto> InvTrend { get; set; } = new();
        public List<BusinessDataDto> VendorSplit { get; set; } = new();
        public List<GenericInvRowDto> Invoices { get; set; } = new();
    }

    // ── NEW: SubcontractDto ──────────────────────────────────────────────────
    public class SubcontractDto
    {
        public int TotalOrders { get; set; }
        public int TotalInvoices { get; set; }
        public string ContractValue { get; set; } = "—";
        public string PendingAmount { get; set; } = "—";

        public List<ChartPointDto> POTrend { get; set; } = new();
        public List<ChartPointDto> InvTrend { get; set; } = new();
        public List<BusinessDataDto> ContractorSplit { get; set; } = new();
        public List<GenericInvRowDto> Invoices { get; set; } = new();
    }

}
