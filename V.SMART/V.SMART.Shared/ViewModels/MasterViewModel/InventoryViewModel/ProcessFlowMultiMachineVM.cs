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

        public string CycleTimeText
        {
            get => CycleTime.HasValue
                ? CycleTime.Value.ToString(@"hh\:mm")
                : "";

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    CycleTime = null;
                    return;
                }

                if (int.TryParse(value, out int minutes))
                {
                    CycleTime = TimeSpan.FromMinutes(minutes);
                    return;
                }

                if (TimeSpan.TryParse(value, out TimeSpan ts))
                {
                    CycleTime = ts;
                    return;
                }

                CycleTime = null;
            }
        }


        // Setting Time
        public TimeSpan? SettingTime { get; set; }

        public string SettingTimeText
        {
            get => SettingTime.HasValue
                ? SettingTime.Value.ToString(@"hh\:mm")
                : "";

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    SettingTime = null;
                    return;
                }

                if (int.TryParse(value, out int minutes))
                {
                    SettingTime = TimeSpan.FromMinutes(minutes);
                    return;
                }

                if (TimeSpan.TryParse(value, out TimeSpan ts))
                {
                    SettingTime = ts;
                    return;
                }

                SettingTime = null;
            }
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
