using FastReport.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.POSummaryVM
{
    public class POSummaryVM
    {
        public int? SlNo { get; set; }

        public string? CustomerName { get; set; }

        public int? QuoteId  { get; set; }

        public string? ProjectNo { get; set; }

        public int? POId { get; set; }
        public string? PONo { get; set; }
        public DateTime? Project_Initiated_Date { get; set; }
        public DateTime? Project_FinalShippedDate { get; set; }
       
        public string? OverdueDays { get; set; }

        public string? Priority { get; set; }

        public int? No_of_Line_Items { get; set; }
        public decimal? TotalQty  { get; set; }
        public int? Dispatched_Line_item { get; set; }
        public decimal? Dispatched_Total_Qty { get; set; }
        public int? Balance_Line_Item_to_Dispatch { get; set; }
        public decimal? Balance_Line_Qty   { get; set; }
        public string? Status { get; set; }

        public DateTime? ProjectDispatchDate   { get; set; }
        public bool IsSelected { get; set; }=false;

    }
}
