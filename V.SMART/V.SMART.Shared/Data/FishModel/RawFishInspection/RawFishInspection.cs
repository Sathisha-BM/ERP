using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General;

namespace V.SMART.Shared.Data.FishModel.RawFishInspection
{
    public class RawFishInspection
    {
        [Key]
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
        [ForeignKey(nameof(Vendorcode))]
        public virtual Vendor? Vendor { get; set; }

        public string? Decision { get; set; } = string.Empty;

        public bool InspectionTally { get; set; } = false;

        public int RefRawFishGRNCode { get; set; }
        [ForeignKey(nameof(RefRawFishGRNCode))]
        public virtual RawFishGRNAllocation? RefRawFishGRN { get; set; }

        public TimeOnly StartTime { get; set; }

        [StringLength(300)]
        public string? MainRemarks { get; set; }

        [Range(0, 9999)]
        public int NoOfItems { get; set; }

        [Required]
        public string? CheckedBy { get; set; }


        [Required]
        public string? VerifiedBy { get; set; }


        [MaxLength(50)]
        public string? CreatedBy { get; set; } = string.Empty;

        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public ICollection<RawFishInspectionSub>? RawInspectionsubs { get; set; } = new List<RawFishInspectionSub>();
    }
}
