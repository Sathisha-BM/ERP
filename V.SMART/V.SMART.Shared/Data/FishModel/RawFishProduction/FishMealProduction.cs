using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.RawFishProduction
{
    public class FishMealProduction
    {
        [Key]
        public int FishMealProductionId { get; set; }

        public int FishProductionId { get; set; }

        [ForeignKey(nameof(FishProductionId))]
        public FishProduction? FishProduction { get; set; }

        // Optional direct source reference.
        // Use an allocation table instead if one output batch
        // can consume several raw fish lots.
        public int? FishProductionPlanId { get; set; }

        [ForeignKey(nameof(FishProductionPlanId))]
        public FishProductionPlan? FishProductionPlan { get; set; }

        [Required]
        [MaxLength(50)]
        public string LotNo { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PlannedQtyKg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProducedQtyKg { get; set; }

        public int BagsProduced { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal BagWeightKg { get; set; } = 50m;

        [NotMapped]
        public decimal PackedQtyKg => BagsProduced * BagWeightKg;

        [NotMapped]
        public decimal PackingDifferenceKg => ProducedQtyKg - PackedQtyKg;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public bool ProductionMealTally { get; set; } = false;
    }
}
