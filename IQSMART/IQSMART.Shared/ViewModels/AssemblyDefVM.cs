using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class AssemblyDefVM : IValidatableObject
    {
        public int Id { get; set; }

        public bool IsSelected { get; set; }


        [Required(ErrorMessage = "Assembly-Code selection is required")]
        [Display(Name = "Assembly ID")]
        public int? AssmblyID { get; set; }

        [Display(Name = "Assembly Item Code")]
        public string? AssemblyItemCode { get; set; }

        [Display(Name = "Assembly Item Name")]
        public string? AssemblyItemName { get; set; }
        public ItemVM? SelectedAssyItemVMs { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Serial number must be at least 1.")]
        [Display(Name = "Serial No")]
        public int SlNo { get; set; }

        [Required(ErrorMessage = "Part Item ID is required.")]
        [Display(Name = "Part Item ID")]
        public int? ItemId { get; set; }

        [Display(Name = "Part Item Code")]
        public string? PartItemCode { get; set; }

        [Display(Name = "Part Item Name")]
        public string? PartItemName { get; set; }
        public ItemVM? SelectedItemVMs { get; set; }
        public string? UOM { get; set; }


        [Required(ErrorMessage = "Utilization Quantity is required.")]
        [Precision(18, 3)]
        [Range(0.001, 999999999999.999, ErrorMessage = "Utilization Quantity must be greater than 0.")]
        [Display(Name = "Utilization Qty")]
        public decimal? UtilQty { get; set; }

        [Required(ErrorMessage = "Balance Quantity is required.")]
        [Precision(18, 3)]
        [Range(0, 999999999999.999, ErrorMessage = "Balance Quantity cannot be negative.")]
        [Display(Name = "Balance Qty")]
        public decimal? BalQty { get; set; }

        public decimal? ReqQty { get; set; }

        public string? ItemType { get; set; }
        public string? CategoryName { get; set; }


        [Display(Name = "Completed")]
        public bool Completed { get; set; } = false;

        [Display(Name = "Cancelled")]
        public bool Cancel { get; set; } = false;


        [Display(Name = "Cost Center ID")]
        public int? CostCentreID { get; set; }

        [Display(Name = "Cost Center Name")]
        public string? CostCenterName { get; set; }

        public bool IsComponent { get; set; } = false;

        [Display(Name = "Process ID")]
        public int? ProcessId { get; set; }

        [Display(Name = "Process Name")]
        public string? ProcessName { get; set; }

        public decimal StockConvertedQty { get; set; }
        public decimal PRConvertedQty { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }


        [StringLength(50, ErrorMessage = "Created By cannot exceed 50 characters.")]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }

        [StringLength(50, ErrorMessage = "Modified By cannot exceed 50 characters.")]
        [Display(Name = "Modified By")]
        public string? ModifiedBy { get; set; }

        [Display(Name = "Modified Date")]
        public DateTime? ModifiedDate { get; set; }

        public bool IsEditable { get; set; } = false;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (IsComponent)
            {
                if (!ProcessId.HasValue || ProcessId.Value <= 0)
                {
                    yield return new ValidationResult(
                        "Please select a Process.",
                        new[] { nameof(ProcessId) }
                    );
                }
            }

            if (IsSelected)
            {
                if (!ReqQty.HasValue || ReqQty.Value <= 0.001m)
                {
                    yield return new ValidationResult(
                        "Required Quantity must be greater than 0.001 when selected.",
                        new[] { nameof(ReqQty) }
                    );
                }
            }
        }
    }
}
