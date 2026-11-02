using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class RawFishGRN
    {
       
            [Key]
            public int RawFishGRNCode { get; set; }


            // Auto generated GRN number
            [Required]
            [MaxLength(50)]
            public string GRNNo { get; set; } = string.Empty;

            // GRN Date
            [Required]
            public DateTime GRNDate { get; set; }

            public bool GRNTally { get; set; }



        [Required(ErrorMessage = "Please select supplier category")]
            public int? VendorCategoryCode { get; set; }

            [ForeignKey(nameof(VendorCategoryCode))]
            public virtual VendorCategory? Vendorcategory { get; set; }



          [Required(ErrorMessage = "Please Select the supplier Name!..")]
            public int? SupplierId { get; set; }

            [ForeignKey(nameof(SupplierId))]
            public virtual Vendor? Vendor { get; set; }

       

            [MaxLength(500)]
            public string? Address { get; set; }

            [MaxLength(50)]
            public string? VehicleNo { get; set; }

            [MaxLength(100)]
            public string? Plant { get; set; }

            // Bill Information
            [MaxLength(100)]
            public string? BillNo { get; set; }

            public DateTime? BillDate { get; set; }

            // Verification
            [MaxLength(200)]
            public string? CheckedBy { get; set; }

            [MaxLength(200)]
            public string? VerifiedBy { get; set; }

            // Audit
            [MaxLength(200)]
            public string? CreatedBy { get; set; }

            public DateTime? CreatedDate { get; set; }

            [MaxLength(200)]
            public string? ModifiedBy { get; set; }

            public DateTime? ModifiedDate { get; set; }

           public ICollection<RawFishGRNAllocation> RawFishGRNAllocations { get; set; }
    }
    
}
