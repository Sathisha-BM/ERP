using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel
{
    public class MaterialReqSubVM
    {
        public int MreqSubId { get; set; }

        [Required(ErrorMessage = "Material Request reference is missing.")]
        public int MreqId { get; set; }

        [Required(ErrorMessage = "Serial number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Serial number must be greater than zero.")]
        [Display(Name = "Sl. No.")]
        public int SlNo { get; set; }

        [Required(ErrorMessage = "Please select an item.")]
        [Display(Name = "Item")]
        public int? ItemId { get; set; }
        public ItemVM? SelectedItemVM { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? UOM { get; set; }
        public string? CategoryName { get; set; }

        [Precision (18,3)]
        [Required(ErrorMessage = "Required quantity is mandatory.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Required quantity must be greater than zero.")]
        [Display(Name = "Required Qty")]
        public decimal? QtyReq { get; set; }

        [Precision(18, 3)]
        [Display(Name = "Purchase Qty")]
        [Range(0, double.MaxValue, ErrorMessage = "Purchase quantity cannot be negative.")]
        public decimal? PurchQty { get; set; }

        [Precision(18, 3)]
        [Display(Name = "Balance Qty")]
        [Range(0, double.MaxValue, ErrorMessage = "Balance quantity cannot be negative.")]
        public decimal? BalQty { get; set; }

        [Precision(18, 3)]
        [Display(Name = "Stock Qty")]
        public decimal? StockQty { get; set; }

        [Display(Name = "Unit Price")]
        [Range(0, double.MaxValue, ErrorMessage = "Unit price cannot be negative.")]
        public decimal? UnitPrice { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Due date is required.")]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Now;

        [Display(Name = "Item Cancelled")]
        public bool ItemCancel { get; set; } = false;
        public string? ItemCancelReason { get; set; }


        public VendorVM? SelectedVendorVM { get; set; }

        [Display(Name = "Vendor")]
        public int? VendorCode { get; set; }
        public string? VendorName { get; set; }



        [Display(Name = "Cost Center")]
        public int? CostId { get; set; }
        public string? CostName { get; set; }

        public int? RefPoSubId { get; set; }
        public int? RefPoId { get; set; }

        public string? RefPoNo { get; set; }
        public DateTime? RefPoDate { get; set; }


        [Display(Name = "Total Gross")]
        [Range(0, double.MaxValue, ErrorMessage = "Total gross value cannot be negative.")]
        public decimal TotalGross => PurchQty ?? 0 * UnitPrice ?? 0;

        [StringLength(500, ErrorMessage = "Remark cannot exceed 500 characters.")]
        [Display(Name = "Remark / Notes")]
        public string? Remark { get; set; }
        public int? MainAssyId { get; set; }
        public int? RefBomId { get; set; }

        public decimal MfgPoIndentQty { get; set; }

        public bool IsEditable { get; set; } = false;
    }

}
