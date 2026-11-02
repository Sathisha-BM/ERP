using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.RawFishProduction
{
    public class FishProductionMaterial
    {
        [Key]
        public int FishProductionMaterialId { get; set; }

        public int FishProductionId { get; set; }

        [ForeignKey(nameof(FishProductionId))]
        public FishProduction? FishProduction { get; set; }

        // Link to your existing item/material master.
        public int? ItemId { get; set; }

        [Required]
        [MaxLength(150)]
        public string MaterialName { get; set; } = string.Empty;

        [MaxLength(30)]
        public string LotNo { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? BatchNo { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal PlannedQty { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal UsedQty { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [NotMapped]
        public decimal StockQty { get; set; }
    }
}
