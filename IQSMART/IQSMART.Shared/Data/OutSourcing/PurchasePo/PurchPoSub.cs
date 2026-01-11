using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.PurchaseAndSubcontract.Purchase_Quote;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.OutSourcing.PurchasePo
{
    public class PurchPoSub
    {

        [Key]
        public int PoSubId { get; set; }

        [Required]
        public int PoId { get; set; }

        [ForeignKey(nameof(PoId))]
        public virtual PurchPo PurchPo { get; set; }

        [Required]
        public int SlNo { get; set; }
        public int? LineNo { get; set; }

        [Required]
        public int ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        public int? RefQuoteSubId { get; set; }
        [ForeignKey(nameof(RefQuoteSubId))]
        public virtual PurchaseQuoteSub PurchaseQuoteSub { get; set; }

        public string? RefQuoteNo { get; set; }
        public DateTime? RefQuoteDate { get; set; }

        [StringLength(50)]
        public string? RefMReqNo { get; set; }

        public DateTime? RefMReqDate { get; set; }

        public int? RefMReqSubId { get; set; }

        [ForeignKey(nameof(RefMReqSubId))]
        public virtual MaterialReqSub MaterialReqSub { get; set; }


        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal Qty { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal BalQty { get; set; }

        [Precision(18, 4)]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Precision(18, 4)]
        public decimal LineGross { get; set; }

        [Precision(18, 3)]
        public decimal? LineDiscountPercent { get; set; }

        [Precision(18, 4)]
        public decimal? LineDiscountAmount { get; set; }

        [Precision(18, 4)]
        public decimal LineBasicAmount { get; set; }

        [Precision(18, 4)]
        public decimal? LineCGSTRate { get; set; }

        [Precision(18, 4)]
        public decimal? LineSGSTRate { get; set; }

        [Precision(18, 4)]
        public decimal? LineIGSTRate { get; set; }

        [Required]
        public DateTime DueDate { get; set; } = DateTime.Now;

        public bool ItemCancel { get; set; } = false;
        public bool IsAnnexure { get; set; }

        public int? CostId { get; set; }
        [ForeignKey(nameof(CostId))]
        public virtual CostCenter CostCenter { get; set; }

        [StringLength(500)]
        public string? Remark { get; set; }

        [StringLength(500)]
        public string? CancellationRemarksItem { get; set; }

    }
}
