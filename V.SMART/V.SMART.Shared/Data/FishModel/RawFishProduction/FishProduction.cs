using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.RawFishProduction
{
    public class FishProduction
    {

        [Key]
        public int FishProductionId { get; set; }

        [Required]
        [MaxLength(30)]
        public string ProductionNo { get; set; } = string.Empty;

        public string Suffix { get; set; }

        public DateTime ProductionDate { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(50)]
        public string Plant { get; set; } = string.Empty;

        public FishProductionStatus Status { get; set; }= FishProductionStatus.Draft;

        public DateTime? ProductionStartTime { get; set; }

        public DateTime? ProductionEndTime { get; set; }

        [MaxLength(100)]
        public string? CheckedBy { get; set; }

        [MaxLength(100)]
        public string? VerifiedBy { get; set; }

        public DateTime? VerifiedAt { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        // Audit fields
        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }


        public bool ProductionTally { get; set; } = false;

        // Wizard detail collections
        public ICollection<FishProductionPlan> Plans { get; set; }= new List<FishProductionPlan>();

        public ICollection<FishMealProduction> MealProductions { get; set; }= new List<FishMealProduction>();

        public ICollection<FishProductionMaterial> Materials { get; set; }= new List<FishProductionMaterial>();

        public ICollection<FishOilProduction> OilProductions { get; set; } = new List<FishOilProduction>();
    }

    public enum FishProductionStatus
    {
        Draft = 0,
        InProgress = 1,
        PendingVerification = 2,
        Verified = 3,
        Completed = 4,
        Cancelled = 5
    }
}
