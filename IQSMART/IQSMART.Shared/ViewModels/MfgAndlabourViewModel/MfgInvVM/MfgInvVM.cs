using IQSMART.Shared.Utility_Constants;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.MfgInvVM
{
    public class MfgInvVM : ICalculationDocument
    {
        public int InvId { get; set; }

        [StringLength(10,ErrorMessage="Prefix should be 10 characters")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage="Invoice Number is required")]
        public string InvNo { get; set; }

        [Required]
        public string Suffix { get; set; }

        [Required]
        public DateTime InvDate { get; set; } = DateTime.Now;
        public DateTime InvDateNow { get; set; } = DateTime.Now;

        [Required]
        public int? CustId { get; set; }
        public CustomerVM? SelectedCustomer { get; set; }
        public string? CustName { get; set; }
        public string? CustAddress { get; set; }

        [Phone(ErrorMessage = "Invalid contact number.")]
        public string? ContactNo { get; set; }

        public string? GSTNo { get; set; }
        public string? PANNo { get; set; }
        public string? KindOfAttention { get; set; }
        public bool IsSameAsShipping { get; set; } = true;
        public bool QuotationTally { get; set; } = false;
        public int? ShipAddrsId { get; set; }
        public string? ShippingName { get; set; }
        public string? ShippingAddress { get; set; }
        public string? ShippingGstin { get; set; }
        public string? ShippingContactNo { get; set; }


        public int? NoOfItems { get; set; }
        public string? MainRemark { get; set; }

        [Required(ErrorMessage = "Please Select the Currency!..")]
        public int CurrId { get; set; } = 1;
        public string? CurrName { get; set; }


        public decimal TodayVal { get; set; }
        public bool IsCancel { get; set; } = false;
        public string? CancelReason { get; set; }

        // Calculation fields
        [Precision(18, 4)]
        public decimal TotalGrossAmount { get; set; }

        public bool IsItemWiseDiscAmtOrPerReq { get; set; } = false;

        public bool DiscAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal DiscountPercent { get; set; }

        [Precision(18, 4)]
        public decimal DiscountAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalBasicAmount { get; set; }

        [Precision(18, 4)]
        public decimal FreightCharges { get; set; }

        public bool PackingAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal PackingPercent { get; set; }

        [Precision(18, 4)]
        public decimal PackingCharges { get; set; }

        public bool InsuranceAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal InsurancePercent { get; set; }

        [Precision(18, 4)]
        public decimal InsuranceCharges { get; set; }

        [Precision(18, 3)]
        public decimal CGstRate { get; set; }

        [Precision(18, 3)]
        public decimal SGstRate { get; set; }

        [Precision(18, 3)]
        public decimal IGstRate { get; set; }

        [Precision(18, 4)]
        public decimal TotalCGSTAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalSGSTAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalIGSTAmount { get; set; }

        [Precision(18, 4)]
        public decimal OtherCharges { get; set; }

        public bool TCSAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal TCSPercent { get; set; }

        [Precision(18, 4)]
        public decimal TCSAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalTaxable { get; set; }
        public bool IsRoundOffEnabled { get; set; } = true;

        [Precision(18, 4)]
        public decimal RoundOff { get; set; }
        public decimal GrandTotal { get; set; }



        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [MinLength(1, ErrorMessage = "At least one Invoice item is required.")]
        [ValidateComplexType]
        public List<MfgInvSubVM> MfgSubInvVMs { get; set; } = new();

        // ICalculationDocument implementation
        // Use this attribute to tell the validator to check the collection.
        public IEnumerable<ICalculationDocumentSubItem> CalculationDocumentSubItem => MfgSubInvVMs;
        public bool HasItemWiseTax =>
            CalculationDocumentSubItem?.Any(i => i.LineCGSTRate > 0 || i.LineSGSTRate > 0 || i.LineIGSTRate > 0) == true;


        public decimal TotalQty => MfgSubInvVMs?.Sum(x => x.Qty) ?? 0;
        public decimal AvgUnitPrice => (MfgSubInvVMs?.Any() == true ? MfgSubInvVMs.Average(x => x.UnitPrice) : 0) ?? 0;
        public decimal TotalLineGross => MfgSubInvVMs?.Sum(x => x.LineGross) ?? 0;
        public decimal TotalLineDiscountAmount => MfgSubInvVMs?.Sum(x => x.LineDiscountAmount) ?? 0;
        public decimal TotalLineBasicAmount => MfgSubInvVMs?.Sum(x => x.LineBasicAmount) ?? 0;
    }
}
