using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    public class EnquiryPurchaseVendorSubVM
    {
        public int EnquiryId { get; set; }
        public int EnquirySubId { get; set; }
        public int VendorCode { get; set; }
        public decimal? Qty { get; set; }
        public decimal? BalQty { get; set; }
        public decimal? Rate { get; set; }
        public string? Remarks { get; set; }
        public string? ItemStatus { get; set; }
    }
}
