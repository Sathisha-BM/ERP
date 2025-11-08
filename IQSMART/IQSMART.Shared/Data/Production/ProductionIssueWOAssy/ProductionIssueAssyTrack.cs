using IQSMART.Shared.Data.Planning.AssyJobOrder;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Production.ProductionIssueWOAssy
{
    public class ProductionIssueAssyTrack
    {
        [Key]
        public int Id { get; set; }

        public int? RefIssueId { get; set; }
        [ForeignKey(nameof(RefIssueId))]
        public virtual ProductionIssueAssy? ProductionIssueAssy { get; set; }

        public int? RefJobOrderId { get; set; }
        [ForeignKey(nameof(RefJobOrderId))]
        public virtual JobOrder? JobOrder { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
