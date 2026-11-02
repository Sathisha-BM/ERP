using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.PoTrackerViewModel
{
    public class PotrackerVM
    {
        //public int? SlNo { get; set; }

        public string? CustomerName { get; set; }

        public int? QuoteId { get; set; }

        public string? ProjectNo { get; set; }
        public string? PONo { get; set; }
        public string? ProjectInitiatedDate { get; set; }
        //public DateTime? Project_FinalShippedDate { get; set; }

        //public string? OverdueDays { get; set; }

        //public string? Priority { get; set; }

        public int? NoofLineItems { get; set; }
        public int? NoofLineItemsAssignedtoVendorPO { get; set; }
        public int? NoofLineItemsAssignedtoVendorWorkOrder { get; set; }
        public int? PendingforAssigning_Diff { get; set; }

        public string? VendorAndQty { get; set; }
        public string? VendorPONos { get; set; }
        public string? Status { get; set; }
        public string? VendorPODate { get; set; }
       

        //Pending Project Related Data  
        public int? SlNo { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? VendorName { get; set; }

        public decimal? QuoteQty { get; set; }
        public decimal? MfgBalQty { get; set; }
        //public DateTime? PODate { get; set; }
        //public string? VendorName { get; set; }
        public DateTime? DueDate { get; set; }

        public decimal? PoQty { get; set; }//PurchPo
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? PurchVal { get; set; }
        public string? createdby { get; set; }
        public string? createddate { get; set; }
        //public string? Createddate { get; set; }
        public string? Authorised { get; set; }
        public bool? IsPurch { get; set; }
        public bool? PoCancl { get; set; }
        public bool? ItemCancel { get; set; }
        public decimal? PurchaseBalQty { get; set; }
        ////
        public DateTime? FinalShippedDate { get; set; }
        public string? OverdueDays { get; set; }

        //public decimal? TotalQty { get; set; }
        //public decimal? Dispatched_Line_item { get; set; }
        //public decimal? Dispatched_Total_Qty { get; set; }
        //public decimal? Balance_Line_Item_to_Dispatch { get; set; }
        //public decimal? Balance_Line_Qty { get; set; }
        //public string? Status { get; set; }

        //public DateTime? ProjectDispatchDate { get; set; }
    }
}
