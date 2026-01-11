using IQSMART.Shared.Data.Master.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry
{
    public class EnquiryPurchaseVendor
    {
        [Key]
        public int Id { get; set; }
        public int EnquiryId { get; set; }
        public int VendorCode { get; set; }
        public string Status { get; set; } = "Assigned";
        public bool EnquiryShortClose { get; set; } = false;

        [ForeignKey(nameof(EnquiryId))]
        public virtual EnquiryPurchase Enquiry { get; set; }

        [ForeignKey(nameof(VendorCode))]
        public virtual Vendor? Vendor { get; set; }
    }
}
