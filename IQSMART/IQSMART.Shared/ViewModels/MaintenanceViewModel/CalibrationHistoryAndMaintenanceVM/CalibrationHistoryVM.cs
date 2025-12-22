using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Maintenance.CalibrationHistoryAndMaintenance
{
    public class CalibrationHistoryVM
    {
        public int? CalibrateId { get; set; }

        public int Id { get; set; }
        [ForeignKey(nameof(Id))]
        public virtual InstrumentDetails? Instrument { get; set; }

        public DateTime? PrevDate { get; set; }

        [Required]
        [StringLength(250)]
        public string? CalibrateNo { get; set; }

        [StringLength(250)]
        public string? CalibrateStat { get; set; }

        [StringLength(250)]
        public string? Authorised { get; set; }

        [StringLength(250)]
        public string? CalibrateDetails { get; set; }

        public DateTime? ExpectedCalibrate { get; set; }

        [StringLength(40)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(40)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
