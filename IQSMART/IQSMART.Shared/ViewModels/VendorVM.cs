using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class VendorVM
    {

        public int VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? GSTNo { get; set; }
        public string? PANNo { get; set; }
        public string? Pincode { get; set; }
        public string? ContactNo { get; set; }
        public string? Email { get; set; }

        public string? StateName { get; set; }

        public string? State { get; set; }
        public string? Country { get; set; }
        public int? StateCode { get; set; }

        public double Distance { get; set; }
        public string? Location { get; set; }
        public bool TaxValidate { get; set; }
        public string? BusiType { get; set; }
        public bool? Status { get; set; }
        public int? CurrId { get; set; }
        public bool IsitPurch { get; set; }
        public bool IsitSubCon { get; set; }

        public bool IsSelected { get; set; } = false;
        public bool isRejAndRetrack { get; set; }
        public bool IsAssigned { get; set; } // used for checkbox and highlighting
        public decimal OpeningBalance { get; set; }
        public decimal OpeningBalancePending { get; set; }
        public decimal Advance { get; set; }
        public bool RejectRetrackSCN { get; set; }


        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
       
    }
}
