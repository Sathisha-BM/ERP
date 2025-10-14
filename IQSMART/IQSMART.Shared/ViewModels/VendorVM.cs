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
        public string VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? ContactNo { get; set; }
        public string? GSTNo { get; set; }
        public string BusiType { get; set; }
        public int? CurrId { get; set; }
        public string? State { get; set; }
        public int? StateCode { get; set; }
        public string? Pincode { get; set; }
        public double Distance { get; set; }
        public string? Location { get; set; }
        public bool TaxValidate { get; set; }

        public bool IsitPurch { get; set; }
        public bool IsitSubCon { get; set; }
        public bool IsSelected { get; set; } = false;
    }
}
