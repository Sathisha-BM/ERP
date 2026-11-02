using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory;

namespace V.SMART.Shared.Data.FishModel.RawFishInspection
{
    public class RawFishInspectionSub
    {
       
            [Key]
            public int InspectionSubId { get; set; }

            [Required]
            public int InspectionId { get; set; }
            [ForeignKey(nameof(InspectionId))]
            public RawFishInspection RawFishInspection { get; set; }

            [Required]
            public int SlNo { get; set; }

            [Required(ErrorMessage = "Please select ItemCode.")]
            public int ItemId { get; set; }
            [ForeignKey(nameof(ItemId))]
            public Item? Item { get; set; }

           
            [Required(ErrorMessage = "Accept Qty is Required")]
            [Range(0.001, double.MaxValue, ErrorMessage = "Accept Qty must be greater than 0.")]
            [Precision(18, 3)]
            public decimal AcceptQty { get; set; }
            public decimal BalQty { get; set; }

            [Precision(18, 3)]
            public decimal RejectQty { get; set; }

            [Precision(18, 3)]
            public decimal ReworkQty { get; set; }

            public decimal Count { get; set; } = 0;

            public decimal Decomposition { get; set; } = 0;

            public string? Blood { get; set; } = string.Empty;

            public decimal Temperature { get; set; } = 0;

            public string? Smell { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? Remark { get; set; }
    }
}
