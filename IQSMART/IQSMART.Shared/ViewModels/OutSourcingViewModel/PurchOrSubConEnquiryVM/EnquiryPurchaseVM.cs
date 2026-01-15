using System.ComponentModel.DataAnnotations;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    public class EnquiryPurchaseVM : IValidatableObject
    {
        public int EnquiryId { get; set; }

        [Required]
        public bool PurchORSubCon { get; set; } = true;

        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Enquiry number is required.")]
        public string EnquiryNo { get; set; }

        [Required]
        public string Suffix { get; set; }

        [Required]
        public DateTime EnquiryDate { get; set; } = DateTime.Now;

        public DateTime EnquiryDateNow { get; set; } = DateTime.Now;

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

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Contact number must be 10 digits.")]
        public string? POCContactNo { get; set; }

        public DateTime? ExpactedReplayDate { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [Required(ErrorMessage = "Please select at least one vendor.")]
        public List<VendorVM> SelectedVendors { get; set; } = new();

        [Required(ErrorMessage = "At least one item is required.")]
        public List<EnquiryPurchaseSubVM> EnquiryPurchaseSubVMs { get; set; } = new();

        public List<EnquiryPurchaseVendorAssignVM> EnquiryPurchaseVendorAssignVMs { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EnquiryDate > DateTime.Now)
            {
                yield return new ValidationResult(
                    "Enquiry date cannot be in the future.",
                    new[] { nameof(EnquiryDate) }
                );
            }

            if (ExpactedReplayDate.HasValue && ExpactedReplayDate < EnquiryDate)
            {
                yield return new ValidationResult(
                    "Expected reply date cannot be earlier than enquiry date.",
                    new[] { nameof(ExpactedReplayDate) }
                );
            }

            if (EnquiryPurchaseSubVMs == null || EnquiryPurchaseSubVMs.Count == 0)
            {
                yield return new ValidationResult(
                    "At least one enquiry item is required.",
                    new[] { nameof(EnquiryPurchaseSubVMs) }
                );
            }

            if (EnquiryPurchaseSubVMs.Count > 0 && (SelectedVendors == null || SelectedVendors.Count == 0))
            {
                yield return new ValidationResult(
                    "Please select at least one vendor.",
                    new[] { nameof(SelectedVendors) }
                );
            }

            if (Cancel && (EnquiryShortClose || EnquiryTally))
            {
                yield return new ValidationResult(
                    "An enquiry cannot be both Cancelled and Short Closed / Tally Completed.",
                    new[] { nameof(Cancel), nameof(EnquiryShortClose), nameof(EnquiryTally) }
                );
            }

            if (EnquiryShortClose && EnquiryTally)
            {
                yield return new ValidationResult(
                    "Enquiry cannot be Short Closed and Tally Completed at the same time.",
                    new[] { nameof(EnquiryShortClose), nameof(EnquiryTally) }
                );
            }

            if (Cancel)
            {
                if (CancelDate == null)
                {
                    yield return new ValidationResult(
                        "Cancel date is required when enquiry is cancelled.",
                        new[] { nameof(CancelDate) }
                    );
                }

                if (string.IsNullOrWhiteSpace(CancellationRemarks))
                {
                    yield return new ValidationResult(
                        "Cancellation remarks are required when enquiry is cancelled.",
                        new[] { nameof(CancellationRemarks) }
                    );
                }
            }
        }
    }

}
