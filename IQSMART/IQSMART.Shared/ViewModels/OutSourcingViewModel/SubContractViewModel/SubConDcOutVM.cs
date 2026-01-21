using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.OutSourcingViewModel.SubContractViewModel
{
    public class SubConDcOutVM
    {
        public int DcId { get; set; }

        [StringLength(20, ErrorMessage = "Prefix cannot exceed 20 characters.")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Delivery Challan number is required.")]
        [StringLength(50, ErrorMessage = "Delivery Challan number cannot exceed 50 characters.")]
        public string DcNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Suffix is required.")]
        [StringLength(25, ErrorMessage = "Suffix cannot exceed 25 characters.")]
        public string Suffix { get; set; } = string.Empty;

        [Required(ErrorMessage = "Delivery Challan date is required.")]
        [DataType(DataType.Date)]
        public DateTime DcDate { get; set; } = DateTime.Now;

        public DateTime DcDateNow { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Issue store is required.")]
        public int? StoreIssId { get; set; }
        public string? StoreIssueName { get; set; }

        [Required(ErrorMessage = "Number of items is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of items must be greater than zero.")]
        public int NoOfItems => SubConDcOutSubVMs?.Count ?? 0;

        [Range(0.001, double.MaxValue, ErrorMessage = "Issued quantity must be greater than zero.")]
        public decimal Qty { get; set; }




        [Required(ErrorMessage = "Subcontract vendor is required.")]
        public int? VendorCode { get; set; }
        public VendorVM? SelectedVendor { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorGstNo { get; set; }
        public string? VendorContactNo { get; set; }

        // 🔹 Shipping
        public bool IsSameAsShipping { get; set; } = true;

        public int? ShipAddrsId { get; set; }
        public string? ShippingName { get; set; }
        public string? ShippingAddress { get; set; }
        public string? ShippingGstin { get; set; }
        public string? ShippingContactNo { get; set; }


        [StringLength(300, ErrorMessage = "Remarks cannot exceed 300 characters.")]
        public string? MainRemark { get; set; }

        // Transport
        [StringLength(13, ErrorMessage = "Vehicle number cannot exceed 13 characters.")]
        [RegularExpression(@"^$|^[A-Z]{2}[ -]?\d{1,2}[ -]?[A-Z]{1,2}[ -]?\d{4}$",ErrorMessage = "Invalid vehicle number format (Example: KA01AB1234).")]
        public string? VehicleNo { get; set; }

        public int? ModeOfTransportId { get; set; }

        [StringLength(25, ErrorMessage = "From location cannot exceed 25 characters.")]
        public string? TransFrom { get; set; }

        [StringLength(25, ErrorMessage = "To location cannot exceed 25 characters.")]
        public string? TransTo { get; set; }

        // 🔹 Sub-Supply Details
        public int? SubSupplyType { get; set; }

        [StringLength(200, ErrorMessage = "Sub-supply description cannot exceed 200 characters.")]
        public string? SubSupplyDesc { get; set; }

        // 🔹 E-Way Bill
        [StringLength(20, ErrorMessage = "E-Way transport ID cannot exceed 20 characters.")]
        public string? EwayTransId { get; set; }

        [StringLength(100, ErrorMessage = "E-Way transport name cannot exceed 100 characters.")]
        public string? EwayTransName { get; set; }

        [StringLength(15, ErrorMessage = "E-Way document number cannot exceed 15 characters.")]
        public string? EwayTransDocNo { get; set; }
        public DateTime? EwayBillDate { get; set; }

        [StringLength(150, ErrorMessage = "E-Way bill number cannot exceed 150 characters.")]
        public string? EwayBillNumber { get; set; }


        // 🔹 Value
        [Range(0, double.MaxValue, ErrorMessage = "Delivery Challan value cannot be negative.")]
        public double? DcVal { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? MainRemarks { get; set; }

        // 🔹 Flags
        public bool IsVendor { get; set; }
        public bool DiffItemsOutIn { get; set; }
        public bool IsWithoutPoDc { get; set; }

        // 🔹 Contact
        [StringLength(50, ErrorMessage = "Contact person name cannot exceed 50 characters.")]
        public string? ContactPerson { get; set; }

        [StringLength(13, ErrorMessage = "Contact number cannot exceed 13 digits.")]
        public string? ContactNumber { get; set; }

        // 🔹 Status
        public bool DcSign { get; set; }
        public bool DcTally { get; set; }
        public bool Cancel { get; set; }

        [StringLength(250, ErrorMessage = "Cancel reason cannot exceed 250 characters.")]
        public string? CancelReason { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [MinLength(1, ErrorMessage = "At least one Suncontract DC-Out item is required.")]
        [ValidateComplexType]
        public List<SubConDcOutSubVM> SubConDcOutSubVMs { get; set; } = new();
    }
}
