using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MasterViewModel.InventoryViewModel
{
    public class ProcessFlowMultiMachineVM
    {
        public int Id { get; set; }

        // CompMaster.Id
        public int CompId { get; set; }

        // ProcessFlowChart.SubId
        public int ProcessFlowChartSubId { get; set; }

        // ProcessFlowChart.ProcId
        public int ProcId { get; set; }

        public string? ProcessName { get; set; }

        [Required(ErrorMessage = "SlNo is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "SlNo must be 1 or greater.")]
        public int SlNo { get; set; }

        // Additional Machine
        public int? MachId { get; set; }

        public string? MachineName { get; set; }


        // Program
        public string? Program { get; set; }


        // Cycle Time
        public TimeSpan? CycleTime { get; set; }

        // Setting Time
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


        // Price
        public decimal? UnitPrice { get; set; }

        // Remarks
        public string? Remarks { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsEditable { get; set; } = false;

        public bool IsProdDaily { get; set; }

    }
}
