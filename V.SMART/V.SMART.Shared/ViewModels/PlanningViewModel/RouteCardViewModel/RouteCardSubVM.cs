using V.SMART.Shared.Data.Planning.ComponentRouteCard;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.PlanningViewModel.RouteCardViewModel
{
    public class RouteCardSubVM //: IValidatableObject
    {
        public int RCSubId { get; set; }

        [Required(ErrorMessage = "RcId is No Binding the Sub Items")]
        public int? RCId { get; set; }

        [Required(ErrorMessage = "SlNo is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "SlNo must be 1 or greater.")]
        public int SlNo { get; set; }

        public bool UseSameSeq { get; set; } = false;
        public string? GroupKey { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "SeqNo must be 1 or greater.")]
        [Required(ErrorMessage = "SeqNo is Required")]
        public int? SeqNo { get; set; }

        [Required(ErrorMessage = "Valid Process Selection is Required.")]
        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        [Required(ErrorMessage = "Incoming Item is Not Mapping the Sub Table")]
        public int? ItemIdIn { get; set; }
        public string? ItemCodeIn { get; set; }

        [Required(ErrorMessage = "Outgoing Item is Not Mapping the Sub Table")]
        public int? ItemIdOut { get; set; }
        public string? ItemCodeOut { get; set; }

        [Precision(18, 3)]
        public decimal? TotalQty { get; set; }

        [Precision(18, 3)]
        public decimal? BalQty { get; set; }


        [Precision(18, 3)]
        public decimal IssuedQty { get; set; }

        [Precision(18, 3)]
        public decimal WipQty { get; set; }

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

        [Required(ErrorMessage = "Process Cost is Required")]
        public decimal? ProcessCost { get; set; }

        [Required(ErrorMessage = "Cycle Time is Required")]
        public TimeSpan? CycleTime { get; set; }
        public TimeSpan? SettingTime { get; set; }


        public string CycleTimeText
        {
            get => CycleTime.HasValue
                ? FormatTime(CycleTime.Value)
                : "";

            set => CycleTime = ParseTime(value);
        }

        public string SettingTimeText
        {
            get => SettingTime.HasValue
                ? FormatTime(SettingTime.Value)
                : "";

            set => SettingTime = ParseTime(value);
        }

        private static string FormatTime(TimeSpan time)
        {
            // Display total hours, including hours beyond 24
            return $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }

        private static TimeSpan? ParseTime(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();

            // A single number represents seconds: 30 = 00:00:30
            if (int.TryParse(value, out int seconds))
            {
                if (seconds < 0)
                    return null;

                return TimeSpan.FromSeconds(seconds);
            }

            string[] parts = value.Split(':');

            // MM:SS
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int minutes) &&
                int.TryParse(parts[1], out int secs) &&
                minutes >= 0 && secs >= 0 && secs < 60)
            {
                return new TimeSpan(0, minutes, secs);
            }

            // HH:MM:SS
            if (parts.Length == 3 &&
                int.TryParse(parts[0], out int hours) &&
                int.TryParse(parts[1], out int mins) &&
                int.TryParse(parts[2], out int secondsPart) &&
                hours >= 0 &&
                mins >= 0 && mins < 60 &&
                secondsPart >= 0 && secondsPart < 60)
            {
                return new TimeSpan(hours, mins, secondsPart);
            }

            return null;
        }


        public bool IsBOM { get; set; }
        public bool IsInspection { get; set; }
        public bool IsProcessSkip { get; set; }
        public bool IsFinalProcess { get; set; }

        [StringLength(250, ErrorMessage = "The reason provided is too long. Maximum allowed length is 250 characters.")]
        public string? ProcessSkipReason { get; set; }


        public byte ProcessStatus { get; set; }

        public bool IsReworkProcess { get; set; } = false;
        public bool IsEditable { get; set; } = false;

        public bool IsMultiMachineEnable { get; set; } = false;
        public int? ProcessflowchartSubId { get; set; }

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    // Either Machine or Vendor must be selected
        //    if (MachineId == null && VendorId == null)
        //    {
        //        yield return new ValidationResult(
        //            "Either Machine or Vendor selection is required.",
        //            new[] { nameof(MachineId), nameof(VendorId) }
        //        );
        //    }

        //}

    }
}
