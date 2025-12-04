using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProductionLogViewModel
{
    public class ProductionLogVM
    {
        public long LogId { get; set; }
        public string LogNo { get; set; } = "";
        public string Suffix { get; set; } = "";
        public DateTime LogDate { get; set; } = DateTime.Now;

        // RouteCard
        public int? RouteCardId { get; set; }
        public string? RouteCardNo { get; set; }
        public int? RouteCardProcessId { get; set; }

        // Process
        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }


        // Shift
        public int? ShiftId { get; set; }
        public string? ShiftName { get; set; }
       
        // Time
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal TotalHours { get; set; }
        public decimal MachineIdleTime { get; set; }

        // Machine
        public int? MachineId { get; set; }
        public string? MachineName { get; set; }
      

        // Operator (Saved as Name)
        public string OperatorName { get; set; } = "";   // <-- You requested this

        // Customer
        public int? CustId { get; set; }
        public string? CustomerName { get; set; }
       

        // Items
        public int? ItemIdOut { get; set; }
        public string? ItemOutName { get; set; }
        
        public decimal QtyOut { get; set; }

        public int? ItemIdIn { get; set; }
        public string? ItemInName { get; set; }
        
        public decimal InputQty { get; set; }

        // Result
        public decimal AccQty { get; set; }
        public decimal RejQty { get; set; }
        public string? RejReason { get; set; }

        public decimal RewQty { get; set; }
        public string? RewReason { get; set; }
        public int? RewProcessId { get; set; }

        // Store Movements
        public int? IssueStoreId { get; set; }
        public string? IssueStoreName { get; set; }
        
        public int? AddStoreId { get; set; }
        public string? AddStoreName { get; set; }
       

        // Return without process
        public decimal ReturnQty { get; set; }
        public string? ReturnReason { get; set; }
        public int? ReturnStoreId { get; set; }
        public string? ReturnStoreName { get; set; }

        // Cost Center
        public int? CostId { get; set; }
        public string? CostCenterName { get; set; }


        // QC
        public bool IsQcRequired { get; set; }
        public bool? IsQcPassed { get; set; }
        public string? QcRemarks { get; set; }

        // Tracking
        public bool LogStatus { get; set; }

        // Audit
        public string CreatedBy { get; set; } = "";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // ---------- DISPLAY FIELDS (Not stored in DB) ----------

       
    }
}
