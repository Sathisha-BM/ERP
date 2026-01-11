using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry
{
    public class EnquiryPurchaseVendorSub
    {
        [Key]
        public int Id { get; set; }
        public int EnquiryId { get; set; }
        public int EnquirySubId { get; set; }
        public int VendorCode { get; set; }
        public decimal? Qty { get; set; }
        public decimal? BalQty { get; set; }
        public decimal? Rate { get; set; }
        public string? Remarks { get; set; }
        public string? ItemStatus { get; set; }
        public EnquiryPurchase? Enquiry { get; set; }
    }
}
