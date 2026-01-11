using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    using IQSMART.Shared.Data.OutSourcing.PurchasePo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class EnquiryPurchaseVM : IValidatableObject
    {
        public int EnquiryId { get; set; }

        [Required(ErrorMessage = "Please specify whether this enquiry is for Purchase or Subcontract.")]
        public bool PurchORSubCon { get; set; } = true;

        [StringLength(10, ErrorMessage = "Prefix cannot exceed 10 characters.")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Enquiry number is required.")]
        [StringLength(30, ErrorMessage = "Enquiry number cannot exceed 30 characters.")]
        [RegularExpression(@"^(?![\/-]+$)[0-9\/-]+$",
            ErrorMessage = "Enquiry number can only contain digits, '/' and '-', and must include at least one digit.")]
        public string EnquiryNo { get; set; }

        [Required(ErrorMessage = "Suffix is required.")]
        public string Suffix { get; set; }

        [Required(ErrorMessage = "Enquiry date is required.")]
        public DateTime EnquiryDate { get; set; } = DateTime.Now;

        public DateTime EnquiryDateNow { get; set; } = DateTime.Now;

        // 🔹 Vendor Details
        public int VendorCode { get; set; }

        public string? VendorName { get; set; }

        public string? VendorAddress { get; set; }

        [Phone(ErrorMessage = "Please enter a valid vendor phone number.")]
        public string? VendorPhoneNo { get; set; }

        public string? VendorGSTNO { get; set; }

        public int NoOfItems => EnquiryPurchaseSubVMs?.Count ?? 0;

        [StringLength(250, ErrorMessage = "Main remarks cannot exceed 250 characters.")]
        public string? MainRemarks { get; set; }

        [StringLength(80, ErrorMessage = "Kind of attention cannot exceed 80 characters.")]
        public string? KindOfAttention { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Total value cannot be negative.")]
        public decimal TotalValue { get; set; }

        public bool EnquiryShortClose { get; set; } = false;
        public bool EnquiryTally { get; set; }
        public bool Cancel { get; set; }
        public DateTime? CancelDate { get; set; }

        
        [StringLength(500, ErrorMessage = "Kind of attention cannot exceed 500 characters.")]
        public string? CancellationRemarks { get; set; }

        public string? POCName { get; set; }

        [Phone(ErrorMessage = "Please enter a valid POC contact number.")]
        public string? POCContactNo { get; set; }

        public DateTime? ExpactedReplayDate { get; set; }

        // 🔹 Audit Fields
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


        // 🔹 Conditional Vendor assignment flag
        public bool IsVendorAssign { get; set; } = false;

      



        // 🔹 Sub-items validation
        [MinLength(1, ErrorMessage = "At least one enquiry item is required.")]
        [ValidateComplexType]
        public List<EnquiryPurchaseSubVM?> EnquiryPurchaseSubVMs { get; set; } = new();
        public List<EnquiryPurchaseVendorVM?> EnquiryVendors { get; set; } = new();
        public List<EnquiryPurchaseVendorSubVM?> EnquiryVendorSubs { get; set; } = new();

        public List<VendorVM> SelectedVendors { get; set; } = new();
        public String ItemStatus { get; set; }

        // 🔹 Custom Conditional Validation Logic
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            
            if (!IsVendorAssign && VendorCode <= 0)
            {
                yield return new ValidationResult(
                    "Vendor selection is required when 'Is Vendor Assign' is not checked.",
                    new[] { nameof(VendorCode) });
            }
            if (EnquiryDate > DateTime.Now)
            {
                yield return new ValidationResult(
                    "Enquiry date cannot be in the future.",
                    new[] { nameof(EnquiryDate) });
            }

           
            if (ExpactedReplayDate.HasValue && ExpactedReplayDate < EnquiryDate)
            {
                yield return new ValidationResult(
                    "Expected reply date cannot be earlier than the enquiry date.",
                    new[] { nameof(ExpactedReplayDate) });
            }
        }
    }
}
