using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.Master.General_Module
{
    public class RiskAnalysisMaster
    {
        [Key]
        public int RiskMasterId { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? RiskData { get; set; }

        //[Column(TypeName = "nvarchar(max)")]
        //public string RiskData? { get; set; } 

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? ReviewHeaders { get; set; }
        [Required]
        [Column(TypeName = "nvarchar(max)")]
       public string Description { get; set; } = string.Empty;
    }
}
