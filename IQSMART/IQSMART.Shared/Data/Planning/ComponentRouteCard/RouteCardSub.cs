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
        public int? ProcessId { get; set; }
        [ForeignKey(nameof(ProcessId))]
        public virtual Process? Process { get; set; }
        

        public virtual Item? Item { get; set; }
        public int? ItemInId { get; set; }
        public virtual Item? ItemIn { get; set; }

        public int? ItemOutId { get; set; }
        public virtual Item? ItemOut { get; set; }



        [Precision(18, 3)]
        public decimal TotalQty { get; set; }

        [Precision(18, 3)]
        public decimal AccQty { get; set; }

        [Precision(18, 3)]
        public decimal RejQty { get; set; }
        public string? RejReason { get; set; }

        [Precision(18, 3)]
        public decimal RewQty { get; set; }
        public string? RewReason { get; set; }

        [Precision(18,3)]
        public decimal WIPQty { get; set; }



        [Precision(18, 4)]
        public decimal ProcessCost { get; set; }
        public bool IsProcessSkip { get; set; } = false;
        public bool IsFinalProcess { get; set; } = false;

        public byte ProcessStatus { get; set; } // 0=Pending 1=InProgress 2=Completed 3=Cancelled

    }

}
