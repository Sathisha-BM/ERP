using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.OutSourcing.PurchasePo;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IQSMART.Shared.Data.OutSourcing.SubContractDC
{
    public class SubConDcOutSub
    {
        [Key]
        public int DcSubId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int SlNo { get; set; }

        [Required]
        public int? DcId { get; set; }
        [ForeignKey(nameof(DcId))]
        public virtual SubConDcOut? SubConDcOut { get; set; }


        [Required]
        public string TransType { get; set; } = "Out";

        [Required]
        public int? ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public virtual Item? Item { get; set; }

        [Required, Precision(18, 3)]
        public decimal? Qty { get; set; }

        [Precision(18, 3)]
        public decimal? BalQty { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        [Precision(18, 4)]
        public decimal ProcessCost { get; set; }

        // References
        public int? RcSubId { get; set; }
        [ForeignKey(nameof(RcSubId))]
        public virtual RouteCardSub? ComponentRouteCardSub { get; set; }


        public int? ProcessId { get; set; }
        [ForeignKey(nameof(ProcessId))]
        public virtual Process? Process { get; set; }


        public int? MachineId { get; set; }
        [ForeignKey(nameof(MachineId))]
        public virtual Machine? Machine { get; set; }


        public int? RefPoSubId { get; set; }
        [ForeignKey(nameof(RefPoSubId))]
        public virtual PurchPoSub? PurchPoSub { get; set; }


        public int? CostId { get; set; }
        [ForeignKey(nameof(CostId))]
        public virtual CostCenter? CostCenter { get; set; }


        [MaxLength(300)]
        public string? Remark { get; set; }

        [MaxLength(100)]
        public string? BatchNo { get; set; }

        public string? HeatNo { get; set; }
    }
}
