using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public int? SeqNo { get; set; }

        public int ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? ItemIdIn { get; set; }
        public string? ItemCodeIn { get; set; }

        public int? ItemIdOut { get; set; }
        public string? ItemCodeOut { get; set; }


        [Precision(18, 3)]
        public decimal? TotalQty { get; set; }

        [Precision(18, 3)]
        public decimal? BalQty { get; set; }



        [Precision(18, 3)]
        public decimal IssuedQty { get; set; }

        [Precision(18, 3)]
        public decimal? AccQty { get; set; }

        [Precision(18, 3)]
        public decimal? RejQty { get; set; }

        [Precision(18, 3)]
        public decimal? RewQty { get; set; }

        [Precision(18, 3)]
        public decimal? NextProcessQty { get; set; }


        public int? MachineId { get; set; }
        public string? MachineName { get; set; }

        public int? VendorId { get; set; }
        public string? VendorName { get; set; }

        public decimal? ProcessCost { get; set; }

        public TimeSpan? CycleTime { get; set; }
        public TimeSpan? SettingTime { get; set; }

        public bool IsBOM { get; set; }
        public bool IsInspection { get; set; }
        public bool IsProcessSkip { get; set; }
        public bool IsFinalProcess { get; set; }

        public byte ProcessStatus { get; set; }
    }



}
