using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.Data.SalesAndLabour.Labour_SCN;

namespace V.SMART.Shared.Data.SalesAndLabour.SharadaRouteCard
{
    public class SharadaRouteCardSub
    {
        [Key]
        public int RcSubId { get; set; }

        [Required]
        public int RCId { get; set; }
        [ForeignKey(nameof(RCId))]
        public SharadaRouteCard SharadaRouteCard { get; set; }

        [Required]
        public int SlNo { get; set; }

        [Required(ErrorMessage = "Please select ItemCode.")]
        public int ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public Item? Item { get; set; }

        [Precision(18, 3)]
        public decimal UnitConvert { get; set; }

        [Required(ErrorMessage = "Accept Qty is Required")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Accept Qty must be greater than 0.")]
        [Precision(18, 3)]
        public decimal AcceptQty { get; set; }
        public decimal BalQty { get; set; }


        public int? RefLabScnSubid { get; set; } = null;

        [ForeignKey(nameof(RefLabScnSubid))]
        public LabourSCNSub? LabourSCNSub { get; set; }


        [MaxLength(500)]
        public string? Remark { get; set; }


        [MaxLength(30)]
        public string? BatchNo { get; set; }
    }
}
