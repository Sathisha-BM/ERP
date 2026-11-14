using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General;

namespace V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport
{
    public class RiskAnalysisReport
    {
        [Key]
        public int RiskId { get; set; }

        [StringLength(12)]
        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Risk Analysis Report Number is required.")]
        [StringLength(100)]
        public string RiskNo { get; set; } = string.Empty;

        [Required]
        public DateTime? RiskDate { get; set; }

        [Required]
        public int? CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        public virtual Customer? Customer { get; set; }

        public string? RevieJson { get; set; }

        //[Required]
        //public int ItemId { get; set; }
        //[ForeignKey(nameof(ItemId))]
        //public virtual Item Item { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ICollection<RiskAnalysisReportSub> RiskAnalysisReportSub { get; set; } = new List<RiskAnalysisReportSub>();
    }
}
