using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseGRNVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchaseSCNVM
{
    public class PurchaseSCNVM: IValidatableObject
    {
        public int SCNId { get; set; }

        public int? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorGstNo { get; set; }
        public string? VendorContactNo { get; set; }
        public string? KindofAttention { get; set; }

        [Required(ErrorMessage = "SCN Number is required.")]
        [StringLength(15, ErrorMessage = "SCN No Length cannot be exceed 15 Characters")]
        public string SCNNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Suffix is required.")]
        public string Suffix { get; set; } = string.Empty;

        [Required(ErrorMessage = "SCN Date is required.")]
        public DateTime SCNDate { get; set; } = DateTime.Now;
        public DateTime SCNDateNow { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please select  StoreAdd")]
        public int? AddStoreId { get; set; }
        public string? AddStoreName { get; set; }

        [Required(ErrorMessage = "Please select StoreIssue")]
        public int? StoreIssId { get; set; }
        public string? IssueStoreName { get; set; }

        [MaxLength(250, ErrorMessage = "Remark Length cannot be exceed 250 Characters")]
        public string? MainRemarks { get; set; }


        public int NoOfItems => PurchaseSCNSubVMs.Count;
        public bool SCNCancel { get; set; } = false;
        public bool SCNTally { get; set; } = false;

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? CancelReason { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        //for instant search.....................................
        public string? SearchItemCode { get; set; }
        public string? SearchItemName { get; set; }
        public string? SearchHSNCode { get; set; }
        public string? SearchCategoryName { get; set; }
        public string? SearchRefGRNNo { get; set; }
        public DateTime? SearchRefGRNDate { get; set; }
        //.........................................................


        // Approval Fields
        public bool IsLevel1 { get; set; } = false;
        public bool IsLevel2 { get; set; } = false;
        public bool IsLevel3 { get; set; } = false;
        public bool IsLevel4 { get; set; } = false;

        public string? Level1Sign { get; set; }
        public string? Level2Sign { get; set; }
        public string? Level3Sign { get; set; }
        public string? Level4Sign { get; set; }

        public bool Authorized { get; set; } = false;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public bool IsRejected { get; set; } = false;
        public string? RejectReason { get; set; }

        // ---------------- Calculated Totals ----------------
        public decimal TotalQty => PurchaseSCNSubVMs?.Sum(x => x.AcceptQty ?? 0m) ?? 0m;

        // public decimal TotalBalQty => PurchaseSCNSubVMs?.Sum(x => x.BalQty ?? 0m) ?? 0m;

        public decimal AverageUnitPrice => PurchaseSCNSubVMs != null && PurchaseSCNSubVMs.Count > 0
            ? PurchaseSCNSubVMs.Average(x => x.UnitPrice ?? 0m)
            : 0m;



        [MinLength(1, ErrorMessage = "At least one SCN item is required.")]
        [ValidateComplexType]
        public List<PurchaseSCNSubVM> PurchaseSCNSubVMs { get; set; } = new List<PurchaseSCNSubVM>();

        // -----------------------------
        // Custom / Business Validation
        // -----------------------------
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Vendor validation
            if (!VendorCode.HasValue || VendorCode.Value == 0)
            {
                yield return new ValidationResult(
                    "Vendor is required",
                    new[] { nameof(VendorCode) });
            }

            // Issue store (reinforced although already [Required])
            if (!AddStoreId.HasValue || AddStoreId.Value == 0)
            {
                yield return new ValidationResult("Store Add is required.", new[] { nameof(AddStoreId) });
            }

            if (!StoreIssId.HasValue || StoreIssId.Value == 0)
            {
                yield return new ValidationResult("Store Issue is required.", new[] { nameof(StoreIssId) });
            }

            // ✅ Correct comparison: ensure they are not same
            if (StoreIssId.HasValue && AddStoreId.HasValue && StoreIssId.Value == AddStoreId.Value)
            {
                yield return new ValidationResult(
                    "Issue Store and Add Store cannot be the same.",
                    new[] { nameof(StoreIssId), nameof(AddStoreId) });
            }

            // Validate nested items
            if (PurchaseSCNSubVMs != null)
            {
                for (int i = 0; i < PurchaseSCNSubVMs.Count; i++)
                {
                    var sub = PurchaseSCNSubVMs[i];
                    var results = new List<ValidationResult>();
                    var ctx = new ValidationContext(sub, serviceProvider: null, items: null);

                    Validator.TryValidateObject(sub, ctx, results, validateAllProperties: true);
                    results.AddRange(sub.Validate(ctx)); // also run IValidatableObject

                    foreach (var r in results)
                    {
                        var memberNames = r.MemberNames != null && r.MemberNames.Any()
                            ? r.MemberNames.Select(m => $"{nameof(PurchaseSCNSubVMs)}[{i}].{m}")
                            : new[] { $"{nameof(PurchaseSCNSubVMs)}[{i}]" };

                        yield return new ValidationResult(r.ErrorMessage, memberNames);
                    }
                }
            }
        }


    }
}
