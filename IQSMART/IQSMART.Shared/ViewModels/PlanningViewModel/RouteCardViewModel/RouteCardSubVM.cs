using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.PlanningViewModel.RouteCardViewModel
{
    public class RouteCardSubVM
    {
        public int RCSubId { get; set; }
        public int? RCId { get; set; }

        public int SlNo { get; set; }

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        // Item Info
        public int? ItemIdIn { get; set; }
        public string? ItemCodeIn { get; set; }
        public int? ItemIdOut { get; set; }
        public string? ItemCodeOut { get; set; }

        // Production Quantities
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


        [Precision(18, 3)]
        public decimal WIPQty { get; set; }


        [Precision(18, 4)]
        public decimal ProcessCost { get; set; }
        public bool IsProcessSkip { get; set; } = false;
        public bool IsFinalProcess { get; set; } = false;

        public byte ProcessStatus { get; set; } // 0=Pending  1=InProgress  2=Completed  3=Cancelled

    }


}
