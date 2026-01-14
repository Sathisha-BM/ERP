using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    public class EnquiryPurchaseVM : IValidatableObject
    {
        public int EnquiryId { get; set; }
        public bool PurchORSubCon { get; set; } = true;

        public string? Prefix { get; set; }
        public string EnquiryNo { get; set; }
        public string Suffix { get; set; }
        public DateTime EnquiryDate { get; set; } = DateTime.Now;
        public DateTime EnquiryDateNow { get; set; } = DateTime.Now;

        public List<VendorVM> SelectedVendors { get; set; } = new();

        public int NoOfItems => EnquiryPurchaseSubVMs?.Count ?? 0;

        public string? MainRemarks { get; set; }
        public string? KindOfAttention { get; set; }
        public decimal TotalValue { get; set; }

        public bool EnquiryShortClose { get; set; }
        public bool EnquiryTally { get; set; }
        public bool Cancel { get; set; }
        public DateTime? CancelDate { get; set; }

        public string? CancellationRemarks { get; set; }

        public string? POCName { get; set; }
        public string? POCContactNo { get; set; }
        public DateTime? ExpactedReplayDate { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public List<EnquiryPurchaseSubVM> EnquiryPurchaseSubVMs { get; set; } = new();
        public List<EnquiryPurchaseVendorAssignVM> EnquiryPurchaseVendorAssignVMs { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        { 
            if (EnquiryDate > DateTime.Now)
            { 
                yield return new ValidationResult("Enquiry date cannot be in the future.", new[] 
                { 
                    nameof(EnquiryDate) 
                }); 
            } 
            if (ExpactedReplayDate.HasValue && ExpactedReplayDate < EnquiryDate)
            { 
                yield return new ValidationResult("Expected reply date cannot be earlier than the enquiry date.", 
                    new[] { nameof(ExpactedReplayDate) }); }
        }
    }

}
