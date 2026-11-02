using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishProduction;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class FishMealOilFinalAnalysisReport
    {
        public int Id { get; set; }

        // Common Report Details
        public string? FARNo { get; set; }

        public DateTime? FARDate { get; set; }

        public int refFishProductionId { get; set; }
        [ForeignKey(nameof(refFishProductionId))]
        public virtual FishMealProduction? FishMealProduction { get; set; }



        // ================= FISH MEAL =================

        public string? LotNumber { get; set; }

        public int? FishMealQuantityOfBags { get; set; }

        public decimal? FishMealMoisture { get; set; }

        public decimal? Protein { get; set; }

        public decimal? Fat { get; set; }

        public decimal? Ash { get; set; }

        public string? FishMealPhysicalForm { get; set; }

        public string? FishMealMouldFormation { get; set; }

        public string? Salmonella { get; set; }

        public string? Enterobacteriaceae { get; set; }

        public decimal? TVBN { get; set; }

        public decimal? SandAndSilica { get; set; }

        public decimal? Density { get; set; }

        public string? FishMealOdour { get; set; }

        public string? FishMealColour { get; set; }

        public string? FishMealContamination { get; set; }

        public string? ClostridiumPerfringens { get; set; }

        public string? FishMealAnalystName { get; set; }

        public string? FishMealDecision { get; set; }




        // ================= FISH OIL =================

        public string? BatchNumber { get; set; }

        public int? FishOilQuantityOfBags { get; set; }

        public string? ProcessingPlant { get; set; }

        public decimal? FishOilMoisture { get; set; }

        public decimal? FFA { get; set; }

        public decimal? IodineValue { get; set; }

        public decimal? PeroxideValue { get; set; }

        public decimal? Saponificationvalue { get; set; }

        public string? OilTransferredto { get; set; }

        public decimal? FishOilTVBN { get; set; }

        public decimal? FishOilSandAndSilica { get; set; }

        public string? FishOilMouldFormation { get; set; }

        public string? FishOilPhysicalForm { get; set; }

        public string? FishOilOdour { get; set; }

        public string? FishOilColour { get; set; }

        public string? FishOilContamination { get; set; }


        public string? FishOilAnalystName { get; set; }

        public string? FishOilDecision { get; set; }

        // Audit Fields
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }


        public string? CheckedBy { get; set; }

        public string? VerifiedBy { get; set; }
    }
}
