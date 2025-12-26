using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Production.ProductionComponent
{
    public class ProductionIssueCompSub
    {
        [Key]
        public int IssueSubId { get; set; }

        [Required]
        public int IssueId { get; set; }
        [ForeignKey(nameof(IssueId))]
        public virtual ProductionIssueComp ProductionIssueCompParent { get; set; } = null!;

        [Required]
        public int SlNo { get; set; }

        public decimal? BaseSlNo { get; set; }   // Logical row number
        public string? TranType { get; set; }    // "OUT" or "IN"



        // IN Item
        [Required]
        public int ItemInId { get; set; }
        [ForeignKey(nameof(ItemInId))]
        public virtual Item IncomingItem { get; set; } = null!;

        [Precision(18, 3)]
        public decimal QtyIn { get; set; }

        // OUT Item
        [Required]
        public int ItemOutId { get; set; }
        [ForeignKey(nameof(ItemOutId))]
        public virtual Item OutgoingItem { get; set; } = null!;

        [Precision(18, 3)]
        public decimal QtyOut { get; set; }

        [Precision(18, 3)]
        public decimal BalQty { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        [MaxLength(300)]
        public string? Remark { get; set; }

        [MaxLength(100)]
        public string? ItemInBatchNo { get; set; }

        public string? HeatNo { get; set; }

        // References
        public int? RefPoId { get; set; }
        [ForeignKey(nameof(RefPoId))]
        public virtual MfgPo? PODetails { get; set; }

        public int? RCSubId { get; set; }
        [ForeignKey(nameof(RCSubId))]
        public virtual RouteCardSub? RoutecardSub { get; set; }

        public int? CostId { get; set; }
        [ForeignKey(nameof(CostId))]
        public virtual CostCenter? CostCenter { get; set; }

        public int? GroupId { get; set; }
        public bool IsFirstInGroup { get; set; }
        public int? TempId { get; set; }

    }

}
