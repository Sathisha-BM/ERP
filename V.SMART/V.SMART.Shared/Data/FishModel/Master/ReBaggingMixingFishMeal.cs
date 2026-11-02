using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.FishModel.Master
{
    public class ReBaggingMixingFishMeal
    {
        [Key]
        public int ReBaggingMixingFishMealId { get; set; }

        public DateTime RBFMDate { get; set; } = DateTime.Today;

        public string? RBFMNo { get; set; }

        public string? CodeNo { get; set; }

        public string? BatchNo { get; set; }

        public string? CheckedBy { get; set; }

        public string? VerifiedBy { get; set; }


        public string? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public ICollection<PackingRow> PackingRows { get; set; } = new List<PackingRow>();

        public ICollection<ReBaggingMixingFishMealSub> ReBaggingMixingFishMealSubs { get; set; } = new List<ReBaggingMixingFishMealSub>();
    }
}
