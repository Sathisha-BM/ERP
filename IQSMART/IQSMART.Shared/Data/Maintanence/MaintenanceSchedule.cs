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
    public class MaintenanceSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [Required]
        public int MachineId { get; set; }
        [ForeignKey(nameof(MachineId))]
        public virtual Machine? Machine { get; set; }

        [Required]
        public int MaintenanceId { get; set; }

        [Required]
        [StringLength(500)]
        public String Description { get; set; }

        [Required]
        public string ScheduleDay { get; set; }

        [Required]
        public string DocNo { get; set; }

        [Required]
        public int RevisionNo { get; set; }

        public DateTime RevisionDate { get; set; }

        // Audit
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; } = null;
        public string CreatedBy { get; set; } = String.Empty;
        public string ModifiedBy { get; set; } = String.Empty;

        // Local use only (not mapped to DB)
        [NotMapped]
        public bool IsEditable { get; set; } = false;

        // Local use only (not mapped to DB)
        [NotMapped]
        public string MaintenanceName { get; set; }

        // Local use only (not mapped to DB)
        [NotMapped]
        public DateTime ScheduleDate { get; set; }
    }
    public class SelectedListItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
