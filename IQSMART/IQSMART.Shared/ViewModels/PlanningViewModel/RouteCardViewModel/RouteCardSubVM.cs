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

        public decimal PendingQty => TotalQty - (AccQty + RejQty);

        // Process Linking
        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }


        public int? PrevProcessId { get; set; }
        public string? PrevProcessName { get; set; }


        public int? NextProcessId { get; set; }
        public string? NextProcessName { get; set; }


        public int ProcessOrder { get; set; }
        public int? SubProcessId { get; set; }
        public string? SourceType { get; set; }


        // Timeline
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? Remark { get; set; }
    }


}
