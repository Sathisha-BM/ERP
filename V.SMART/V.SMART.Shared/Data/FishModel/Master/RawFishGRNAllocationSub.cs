using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory;
using V.SMART.Shared.ViewModels;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class RawFishGRNAllocationSub
    {
        [Key]
        public int RawFishGRNSubCode { get; set; }

        [Required]
        public int RawFishGRNCode { get; set; }
        [ForeignKey(nameof(RawFishGRNCode))]
        public virtual RawFishGRNAllocation RawFishGRNAllocation { get; set; }

        [Required]
        public int SlNo { get; set; }

        [Required]
        public int ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }


        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal? Qty { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal? BalQty { get; set; }


        [Precision(18, 3)]
        [Range(0, double.MaxValue)]
        public decimal? InvBalQty { get; set; }



        [StringLength(500)]
        public string? Remark { get; set; }
    }
}
