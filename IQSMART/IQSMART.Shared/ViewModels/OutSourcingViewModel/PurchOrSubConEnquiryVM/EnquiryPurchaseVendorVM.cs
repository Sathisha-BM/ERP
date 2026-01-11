using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    public class EnquiryPurchaseVendorVM
    {
        public int Id { get; set; }
        public int EnquiryId { get; set; }
        public int VendorCode { get; set; }
        public string? Status { get; set; }
        public bool EnquiryShortClose { get; set; } = false;
        // Optional: vendor details for display
        public string? VendorName { get; set; }
       
        public string? VendorPhoneNo { get; set; }
    }

}
