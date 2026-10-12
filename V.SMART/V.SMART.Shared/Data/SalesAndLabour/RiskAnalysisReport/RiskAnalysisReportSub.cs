using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.SalesPo;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Data.SalesAndLabour.SalesEnquiry;

namespace V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport
{
    public class RiskAnalysisReportSub
    {
        [Key]
        public int RiskSubId { get; set; }

        [Required]
        public int RiskId { get; set; }
        [ForeignKey(nameof(RiskId))]
        public virtual RiskAnalysisReport RiskAnalysisReport { get; set; }


        public int? RefEnquirySubId { get; set; }
        [ForeignKey(nameof(RefEnquirySubId))]
        public virtual EnquirySalesSub EnquirySalesSub { get; set; }

        public int? RefPoSubId { get; set; }
        [ForeignKey(nameof(RefPoSubId))]
        public virtual MfgPoSub MfgPoSub { get; set; }

        [Required]
        public int ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal Qty { get; set; }

        public int SlNo { get; set; }
    }
}
