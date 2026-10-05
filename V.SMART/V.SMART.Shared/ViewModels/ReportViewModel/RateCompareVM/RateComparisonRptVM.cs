using System;

namespace V.SMART.Shared.ViewModels.ReportViewModel.RateCompareVM
{
    public class RateComparisonRptVM
    {
        public long SlNo { get; set; }

        // Enquiry
        public string? EnquiryNo { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public decimal EnquiryQty { get; set; }

        // Item
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }

        // Vendor
        public string? Vendor { get; set; }
        

        // Quotation
        public string? QuoteNo { get; set; }
        public DateTime? QuoteDate { get; set; }
        public decimal? QuoteQty { get; set; }
        public decimal? UnitPrice { get; set; }

        // Purchase Order
        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }
        public decimal? POQty { get; set; }
        public decimal? PORate { get; set; }

        // Terms
        public string? DeliveryTerms { get; set; }
        public string? PaymentTerms { get; set; }

        // Status
        public string? Status { get; set; }
    }
}