using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM
{
    public class EnquiryPurchaseSubVM
    {
        public int EnquirySubId { get; set; }

        [Required(ErrorMessage = "Enquiry ID is required.")]
        public int EnquiryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Serial number must be greater than zero.")]
        public int SlNo { get; set; }

        public ItemVM? SelectedItem { get; set; }

        [Required(ErrorMessage = "Item selection is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item.")]
        public int? ItemId { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }

        [StringLength(20)]
        public string? UOM { get; set; } 
        public string? HsnCode { get; set; }


        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal? Qty { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Balance quantity cannot be negative.")]
        public decimal? BalQty { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Unit price cannot be negative.")]
        public decimal UnitPrice { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? Remark { get; set; }

        public string? RefMReqNo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? RefMReqDate { get; set; }

        public int? RefMReqSubId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        public int? CostCenterId { get; set; }

        public string? ProjectNo { get; set; }

        public bool IsEditable { get; set; } = false; // UI flag for enabling/disabling editing
        public bool ItemCancel { get; set; } = false;

        [StringLength(500)]
        public string? CancellationRemarksItem { get; set; }
    }

}
