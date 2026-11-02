
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Data.OutSourcing.Debit_Note;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class PurchaseRowFishInvoiceSub
    {
        [Key]
        public int InvSubId { get; set; } // PK

        [Required]
        public int InvId { get; set; }
        [ForeignKey(nameof(InvId))]
        public PurchaseRowFishInvoice PurchaseRowFishInvoice { get; set; }// FK → PurchaseInvoice



        public int? RawFishGRNSubCode { get; set; }
        [ForeignKey(nameof(RawFishGRNSubCode))]
        public virtual RawFishGRNAllocationSub? RawFishGRNAllocationSub { get; set; }

        [Required]
        public int SlNo { get; set; }

        [Required(ErrorMessage = "Please select ItemCode.")]
        public int ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public virtual Item? Item { get; set; }



        // -------- Quantities --------

        [Required(ErrorMessage = "Qty is Required")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        [Precision(18, 3)]
        public decimal Qty { get; set; }

        [Precision(18, 3)]
        public decimal BalQty { get; set; }

        // -------- Pricing --------
        [Required(ErrorMessage = "UnitPrice is Required")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "UnitPrice must be greater than 0.")]
        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }


        // -------- Line Discounts --------
        [Precision(18, 3)]
        public decimal? LineDiscountPercent { get; set; }

        [Precision(18, 3)]
        public decimal? LineDiscountAmount { get; set; }

        [Precision(18, 3)]
        public decimal LineBasicAmount { get; set; }

        // -------- Line GST --------
        [Precision(18, 3)]
        public decimal? LineCGSTRate { get; set; }

        [Precision(18, 3)]
        public decimal? LineSGSTRate { get; set; }

        [Precision(18, 3)]
        public decimal? LineIGSTRate { get; set; }

        // -------- Remark --------
        [MaxLength(300)]
        public string? Remarks { get; set; }

        public bool ItemCancel { get; set; } = false;
        [MaxLength(200)]
        public string? CancelItemReason { get; set; }//CostId

        public decimal? Count { get; set; }

        public decimal? ICEDeducted { get; set; }

        public decimal? BoxNos { get; set; }

        public ICollection<DebitNoteSub> DebitNoteSubs { get; set; }
    }
}
