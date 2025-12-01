using IQSMART.Shared.Data.Master.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Planning.ComponentRouteCard
{
    public class RouteCardSub
    {
        [Key]
        public int RCSubId { get; set; }

        public int? RCId { get; set; }
        [ForeignKey(nameof(RCId))]
        public virtual RouteCard RouteCard { get; set; }

        public int SlNo { get; set; }
        //public int? ItemId { get; set; }
        //[ForeignKey(nameof(ItemId))]
        //public virtual Item? Item { get; set; }

        public int? ItemInId { get; set; }
        public virtual Item? ItemIn { get; set; }

        public int? ItemOutId { get; set; }
        public virtual Item? ItemOut { get; set; }



        [Precision(18, 3)]
        public decimal TotalQty { get; set; }

        [Precision(18, 3)]
        public decimal IssueQty { get; set; }

        [Precision(18, 3)]
        public decimal AccQty { get; set; }

        [Precision(18, 3)]
        public decimal RejQty { get; set; }
        public string? RejReason { get; set; }

        [Precision(18, 3)]
        public decimal RewQty { get; set; }
        public string? RewReason { get; set; }

        public decimal PendingQty => TotalQty - (AccQty + RejQty);


        // Process
        public int? ProcessId { get; set; }
        [ForeignKey(nameof(ProcessId))]
        public virtual Process? Process { get; set; }

        public int ProcessOrder { get; set; }
        public int? SubProcessId { get; set; }


        public int? PrevProcessId { get; set; }
        [ForeignKey(nameof(PrevProcessId))]
        public virtual Process? PreviousProcess { get; set; }

        public int? NextProcessId { get; set; }
        [ForeignKey(nameof(NextProcessId))]
        public virtual Process? NextProcess { get; set; }
        public bool IsFinalProcess { get; set; }


        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? Remark { get; set; }
    }

}
