using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory;

namespace V.SMART.Shared.Data.Master.Inventory_module
{
    public class ProcessFlowMultiMachine
    {
        [Key]
        public int Id { get; set; }

        // CompMaster.Id
        [Required]
        public int CompId { get; set; }

        [ForeignKey(nameof(CompId))]
        public CompMaster? CompMaster { get; set; }


        // ProcessFlowChart.SubId
        [Required]
        public int ProcessFlowChartSubId { get; set; }

        [ForeignKey(nameof(ProcessFlowChartSubId))]
        public ProcessFlowChart? ProcessFlowChart { get; set; }


        // ProcessFlowChart.ProcId
        [Required]
        public int ProcId { get; set; }

        [ForeignKey(nameof(ProcId))]
        public Process? Process { get; set; }


        // Additional machine
        [Required]
        public int MachineId { get; set; }

        [ForeignKey(nameof(MachineId))]
        public Machine? Machine { get; set; }


        public string? Program { get; set; }

        public TimeSpan CycleTime { get; set; }

        public TimeSpan SettingTime { get; set; }


        [Precision(18, 2)]
        public decimal UnitPrice { get; set; }

        public string? Remarks { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
