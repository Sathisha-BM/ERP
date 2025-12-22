using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MaintenanceViewModel.BreakdownMaintenanceVM
{
    public class BreakdownMaintenanceVM
    {
        public int BreakdownId { get; set; }


        public int MachineId { get; set; }
        [ForeignKey(nameof(MachineId))]
        public virtual Machine? Machine { get; set; }

        public DateTime BreakdownDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage="BreakDown Description is Required")]
        [StringLength(500,ErrorMessage = "BreakDown Description cannot Exceed 500 characters.")]
        public String? BreakdownDescription { get; set; }

        public DateTime ResolutionDate { get; set; } = DateTime.Now; 

        [Required(ErrorMessage ="Corrective Action Taken is REquired")]
        [StringLength(500,ErrorMessage="Corrective Action Taken cannot Exceed 500 characters.")]
        public String? ResolutionDescription { get; set; }

        public Decimal? Amount { get; set; }

        public Decimal? Idlecost { get; set; }

        [StringLength(500,ErrorMessage ="Remarks cannot Exceed 500 characters")]
        public String? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public String CreatedBy { get; set; } = String.Empty;
        public DateTime? ModifiedDate { get; set; } = null;

        public String ModifiedBy { get; set; } = String.Empty;
    }
}
