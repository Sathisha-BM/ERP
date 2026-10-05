using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.POSummaryVM
{
    public class QuotationDeatilsVM
    {
        public long SlNo { get; set; }

        public string? QuoteNo { get; set; }

        public decimal? QuoteQty { get; set; }

        public string? CustomerName { get; set; }

        public string? ItemName { get; set; }

        public bool? SalesItemCancel { get; set; } = false;

        public int? ItemId { get; set; }

        public string? Specification { get; set; }

        public bool? BtOtorMfg { get; set; }

        public string? AssignRawMaterial { get; set; }

        public string? AssignRawMaterialshape { get; set; }

        public string? RMShape { get; set; }

        public string? PrNo { get; set; }

        public decimal? BalQty { get; set; }

        public decimal? PurchQty { get; set; }

        public DateTime? MreqApprovedDate { get; set; }

        public string? ApprovedBy { get; set; }

        public string? PONo { get; set; }

        public bool? ItemCancel { get; set; }=false;

        public string? VendorName { get; set; }

        public string? PoApprovedBy { get; set; }

        public decimal? PoQty { get; set; }

        public string? GRNNo { get; set; }

        public string? SCNNo { get; set; }

        public string? SupplierName { get; set; }

        public string? SubConDC { get; set; }

        public string? SubConGrn { get; set; }

        public string? SubConScn { get; set; }

        public string? RouteCardNo { get; set; }

        public string? Mfgpo { get; set; }

        public decimal? Qty { get; set; }

        public string? MgInvNo { get; set; }

        public string? ACKNO { get; set; }

        public string? IRNNo { get; set; }

        public string? Status { get; set; }
    }
}
