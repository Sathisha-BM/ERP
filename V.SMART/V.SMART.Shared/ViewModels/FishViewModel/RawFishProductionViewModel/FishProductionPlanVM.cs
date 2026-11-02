using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishProduction;

namespace V.SMART.Shared.ViewModels.FishViewModel.RawFishViewModel
{
    public class FishProductionPlanVM
    {
        public int FishProductionPlanId { get; set; }

        public int FishProductionId { get; set; }

        [ForeignKey(nameof(FishProductionId))]
        public FishProduction? FishProduction { get; set; }

        // Link these to the existing raw fish GRN records.
        // Adjust the type to match your existing primary keys.
        public int? RefinspectionSubid { get; set; }

        [Required]
        [MaxLength(50)]
        public string LotNo { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? VehicleNo { get; set; }

        public int? ItemId { get; set; }

        [MaxLength(100)]
        public string FishType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PlannedQtyKg { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ActualQtyKg { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

    }
}
