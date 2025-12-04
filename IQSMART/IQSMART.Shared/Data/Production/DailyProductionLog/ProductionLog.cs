

using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.Data.Production.DailyProductionLog
{
    public class ProductionLog
    {
        [Key]
        public long LogId { get; set; }

        [Required, StringLength(50)]
        public string LogNo { get; set; }

        [Required, StringLength(50)]
        public string Suffix { get; set; }

        [Required]
        public DateTime LogDate { get; set; } = DateTime.Now;


        // RouteCard References
        public int? RouteCardId { get; set; }
        [ForeignKey(nameof(RouteCardId))]
        public virtual RouteCard? RouteCard { get; set; }

        public int? RouteCardProcessId { get; set; }
        [ForeignKey(nameof(RouteCardProcessId))]
        public virtual RouteCardSub? RouteCardProcess { get; set; }


        // Process
        public int? ProcessId { get; set; }
        [ForeignKey(nameof(ProcessId))]
        public virtual Process? Process { get; set; }


        // Shift
        public int? ShiftId { get; set; }
        [ForeignKey(nameof(ShiftId))]
        public virtual ShiftAllocation? Shift { get; set; }


        // Time
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal TotalHours { get; set; }

        public decimal MachineIdleTime { get; set; }


        // Machine
        public int? MachineId { get; set; }
        [ForeignKey(nameof(MachineId))]
        public virtual Machine? Machine { get; set; }


        // Operator
        public string? Operator { get; set; }


        // Customer
        public int? CustId { get; set; }
        [ForeignKey(nameof(CustId))]
        public virtual Customer? Customer { get; set; }


        // Items (Output + Input)
        public int? ItemIdOut { get; set; }
        [ForeignKey(nameof(ItemIdOut))]
        public virtual Item? ItemOut { get; set; }

        [Precision(18, 3)]
        public decimal QtyOut { get; set; }

        public int? ItemIdIn { get; set; }
        [ForeignKey(nameof(ItemIdIn))]
        public virtual Item? ItemIn { get; set; }

        [Precision(18, 3)]
        public decimal InputQty { get; set; }


        // Result
        [Precision(18, 3)]
        public decimal AccQty { get; set; }

        [Precision(18, 3)]
        public decimal RejQty { get; set; }
        public string? RejReason { get; set; }

        [Precision(18, 3)]
        public decimal RewQty { get; set; }
        public string? RewReason { get; set; }

        public int? RewProcessId { get; set; }
        [ForeignKey(nameof(RewProcessId))]
        public virtual Process? ReworkProcess { get; set; }


        // Store Movements
        public int? IssueStoreId { get; set; }
        [ForeignKey(nameof(IssueStoreId))]
        public virtual Store? IssueStore { get; set; }

        public int? AddStoreId { get; set; }
        [ForeignKey(nameof(AddStoreId))]
        public virtual Store? AddStore { get; set; }


        // NEW - Return without process
        [Precision(18, 3)]
        public decimal ReturnQty { get; set; }
        public string? ReturnReason { get; set; }

        public int? ReturnStoreId { get; set; }
        [ForeignKey(nameof(ReturnStoreId))]
        public virtual Store? ReturnStore { get; set; }



        // Cost Center
        public int? CostId { get; set; }
        [ForeignKey(nameof(CostId))]
        public virtual CostCenter? CostCenter { get; set; }


        // QC
        public bool IsQcRequired { get; set; }
        public bool? IsQcPassed { get; set; }
        public string? QcRemarks { get; set; }


        // Tracking
        public bool LogStatus { get; set; } = false;


        public string CreatedBy { get; set; } = "";
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

}
