using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel
{
    public class RawFishInspectioVm
    {
            public int InspectionId { get; set; }

            [Required]
            [StringLength(10)]
            public string Suffix { get; set; } = string.Empty;


            [Required(ErrorMessage = "Inspection Number is required?,Inspection No. should not be empty")]
            [StringLength(15)]
            public string InspectionNo { get; set; } = string.Empty;

            [Required]
            public DateTime InspectionDate { get; set; } = DateTime.Now;

            public DateTime InspectionDateNow { get; set; } = DateTime.Now;


            [Required(ErrorMessage = "Please select a Supplier first.")]
            public int Vendorcode { get; set; }
  
            public string Vendorname { get; set; }

            public  string VendorAddress {  get; set; }
        


            public string suppliercategory {  get; set; }

            public string? Decision { get; set; } = string.Empty;

            public bool InspectionTally { get; set; } = false;

            public int RefRawFishGRNCode { get; set; }

            public int? VendorCategoryCode { get; set; }

            public string GRNNo { get; set; }

            public DateTime GRNDate { get; set; }

            public string LotNo { get; set; }

            public string? VehicleNo { get; set; }

            public DateTime LotDate { get; set; }

            public TimeOnly StartTime { get; set; }

            [StringLength(300)]
            public string? MainRemarks { get; set; }

            [Range(0, 9999)]
            public int NoOfItems { get; set; }

            [Required(ErrorMessage = "Checked By is required.")]
            [StringLength(200, ErrorMessage = "Checked By cannot exceed 200 characters.")]
            public string? CheckedBy { get; set; }


            [Required(ErrorMessage = "Verified By is required.")]
            [StringLength(200, ErrorMessage = "Verified By cannot exceed 200 characters.")]
            public string? VerifiedBy { get; set; }

            [MaxLength(50)]
            public string? CreatedBy { get; set; } = string.Empty;

            public DateTime? CreatedDate { get; set; } = DateTime.Now;

            [MaxLength(50)]
            public string? ModifiedBy { get; set; }

            public DateTime? ModifiedDate { get; set; }

            public ICollection<RawFishInspectioSubVm>? RawInspectionsubs { get; set; } = new List<RawFishInspectioSubVm>();
    }
}
