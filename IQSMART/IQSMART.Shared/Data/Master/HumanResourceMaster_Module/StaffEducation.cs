using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.Data.Master.HumanResourceMaster_Module
{
    public class StaffEducation
    {
        [Key]
        public int Slno { get; set; }

        [Required]
        public int StaffID { get; set; }
        [ForeignKey(nameof(StaffID))]
        public Staff? Staff { get; set; }

        [StringLength(50)]
        public string? Degree { get; set; }

        [StringLength(150)]
        public string? Institution { get; set; }

        [StringLength(4)]
        public string? FromYear { get; set; }

        [StringLength(4)]
        public string? ToYear { get; set; }
    }
}
