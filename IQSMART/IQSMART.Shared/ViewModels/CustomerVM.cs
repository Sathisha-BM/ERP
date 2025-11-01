using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class CustomerVM
    {
        public int CustId { get; set; }
        public string CustName { get; set; }
        public string? CustAddress { get; set; }
        public string? ContactNo { get; set; }
        public string? GSTNo { get; set; }
        public string? PANNo { get; set; }
        public string? State { get; set; }
        public int? StateCode { get; set; }
        public string? Pincode { get; set; }
        public double Distance { get; set; }
        public string? Location { get; set; }
        public bool TaxValidate { get; set; }
        public bool? Status { get; set; }
        public string? CustomerType { get; set; }
        public string? BusiType { get; set; }
        public string? StateName { get; set; }
        public string? Email { get; set; }
        public int? CurrId { get; set; }

        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public bool islineId { get; set; }
        public bool isWoNo { get; set; }
        public bool isRejAndRetrack { get; set; }
    }
}
