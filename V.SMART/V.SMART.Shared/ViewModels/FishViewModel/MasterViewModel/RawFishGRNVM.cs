using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel
{
    public class RawFishGRNVM
    {
        public int RawFishGRNCode { get; set; }

        // =====================================================
        // GRN
        // =====================================================

        public string GRNNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "GRN Date is required.")]
        public DateTime GRNDate { get; set; } = DateTime.Today;

        public int? VendorCategoryCode { get; set; }


        public bool GRNTally { get; set; }


        // =====================================================
        // SUPPLIER
        // =====================================================

        [Required(ErrorMessage = "Supplier Category is required.")]
        [StringLength(
            100,
            ErrorMessage = "Supplier Category cannot exceed 100 characters.")]
        public string? SupplierCategory { get; set; }


        [Required(ErrorMessage = "Supplier Name is required.")]
        [StringLength(
            200,
            ErrorMessage = "Supplier Name cannot exceed 200 characters.")]
        public string? SupplierName { get; set; }


        [Required(ErrorMessage = "Address is required.")]
        [StringLength(
            500,
            ErrorMessage = "Address cannot exceed 500 characters.")]
        public string? Address { get; set; }


        [Required(ErrorMessage = "Vehicle No is required.")]
        [StringLength( 13, ErrorMessage = "Vehicle No cannot exceed 50 characters.")]
        [RegularExpression(@"^$|^[A-Z]{2}[ -]?\d{1,2}[ -]?[A-Z]{1,2}[ -]?\d{4}$", ErrorMessage = "Invalid vehicle number format (e.g., KA01AB1234)")]
        public string? VehicleNo { get; set; }


        [Required(ErrorMessage = "Plant is required.")]
        [StringLength(
            100,
            ErrorMessage = "Plant cannot exceed 100 characters.")]
        public string? Plant { get; set; }


        // =====================================================
        // BILL
        // =====================================================

        [Required(ErrorMessage = "Bill No is required.")]
        [StringLength(
            100,
            ErrorMessage = "Bill No cannot exceed 100 characters.")]
        public string? BillNo { get; set; }


        public DateTime? BillDate { get; set; } = DateTime.Today;


        // =====================================================
        // VERIFICATION
        // =====================================================

        [Required(ErrorMessage = "Checked By is required.")]
        [StringLength(
            200,
            ErrorMessage = "Checked By cannot exceed 200 characters.")]
        public string? CheckedBy { get; set; }


        [Required(ErrorMessage = "Verified By is required.")]
        [StringLength(
            200,
            ErrorMessage = "Verified By cannot exceed 200 characters.")]
        public string? VerifiedBy { get; set; }


        // =====================================================
        // AUDIT
        // =====================================================

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public int SupplierId { get; set; }
    }
}
