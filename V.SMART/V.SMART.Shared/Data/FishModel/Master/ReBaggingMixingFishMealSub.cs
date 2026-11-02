using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class ReBaggingMixingFishMealSub
    {
        [Key]
        public int ReBaggingMixingFishMealSubId { get; set; }

        public int ReBaggingMixingFishMealId { get; set; }

        public int RawFishGRNSubCode { get; set; }
        [ForeignKey(nameof(RawFishGRNSubCode))]
        public FishMealOilFinalAnalysisReport? RawFishGRNAllocationSub { get; set; }

        public string? LotNo { get; set; }

        public decimal AvailableBags { get; set; }

        public decimal SelectedBags { get; set; }

        public decimal Quantity { get; set; }

        // Navigation properties
        [ForeignKey(nameof(ReBaggingMixingFishMealId))]
        public ReBaggingMixingFishMeal? ReBaggingMixingFishMeal { get; set; }

      
    }
}
