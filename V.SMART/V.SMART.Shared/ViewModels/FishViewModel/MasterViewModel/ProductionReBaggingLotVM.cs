using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;

namespace V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel
{
    public class ProductionReBaggingLotVM
    {
        public int Id { get; set; }

        public string LotNo { get; set; } = string.Empty;

        public decimal BalQty { get; set; }

        [Key]
        public int ReBaggingMixingFishMealId { get; set; }

        public DateTime RBFMDate { get; set; } = DateTime.Today;

        public string? RBFMNo { get; set; }

        public string? CodeNo { get; set; }

        public string? BatchNo { get; set; }

        [Required(ErrorMessage = "Checked By is required.")]
        [StringLength(
           200,
           ErrorMessage = "Checked By cannot exceed 200 characters.")]

        public string? CheckedBy { get; set; }


        [Required(ErrorMessage = "Verified By is required.")]
        [StringLength(
           200,
           ErrorMessage = "Verified By cannot exceed 200 characters.")]

        public string? VerifiedBy { get; set; }


        public string? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public List<ProductionReBaggingLotSubVM> SelectedLots
        {
            get => ProductionReBaggingLotSubVM;
            set => ProductionReBaggingLotSubVM = value ?? new();
        }

        public ICollection<PackingRow> PackingRows { get; set; } = new List<PackingRow>();

        public List<ProductionReBaggingLotSubVM> ProductionReBaggingLotSubVM { get; set; } = new();


    }
}
