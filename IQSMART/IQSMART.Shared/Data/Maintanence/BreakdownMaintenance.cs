using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Maintanence
{
    public class BreakdownMaintenance
    {
        [Key]
        public int BreakdownId { get; set; }

        [Required(ErrorMessage = "Please Select The Machine")]
        public int? MachineId { get; set; }

        [ForeignKey(nameof(MachineId))]
        public virtual Machine? Machine { get; set; }

        public DateTime BreakdownDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(500)]
        public String? BreakdownDescription { get; set; }

        public DateTime ResolutionDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Corrective Action Taken Field is Required")]
        [StringLength(500)]
        public String? ResolutionDescription { get; set; }

        [Required(ErrorMessage = "Please Enter The Amount Spent")]
        public Decimal? Amount { get; set; }

        [Required(ErrorMessage = "Please Enter The Idle Cost")]
        public Decimal? Idlecost { get; set; }

        [StringLength(500)]
        public String? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public String CreatedBy { get; set; } = String.Empty;
        public DateTime? ModifiedDate { get; set; } = null;

        public String ModifiedBy { get; set; } = String.Empty;
    }
}
