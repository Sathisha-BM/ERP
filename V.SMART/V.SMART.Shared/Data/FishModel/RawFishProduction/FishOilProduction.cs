using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.RawFishProduction
{
    public class FishOilProduction
    {
        [Key]
        public int FishOilProductionId { get; set; }

        public int FishProductionId { get; set; }

        [ForeignKey(nameof(FishProductionId))]
        public FishProduction? FishProduction { get; set; }

        [Required]
        [MaxLength(50)]
        public string LotNo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string FishType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RawQtyKg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PlannedOilQtyKg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProducedOilQtyKg { get; set; }

        [NotMapped]
        public decimal YieldPercent =>
            RawQtyKg > 0
                ? ProducedOilQtyKg / RawQtyKg * 100m
                : 0m;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public bool ProductionOilTally { get; set; } = false;
    }
}
