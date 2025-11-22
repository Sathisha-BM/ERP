using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProductionReturnAssyViewModel
{
    public class ProductionReturnAssyVM
    {
        public int ReturnId { get; set; }

        public bool IsNoInspection { get; set; } = false;
        public bool Rejection { get; set; } = false;
        public bool Return { get; set; } = false;

        [Required(ErrorMessage = "Return Number is required.")]
        [MaxLength(50)]
        public string ReturnNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Suffix is required.")]
        [MaxLength(10)]
        public string Suffix { get; set; } = string.Empty;

        [Required(ErrorMessage = "Return Date is required.")]
        public DateTime ReturnDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Current Return Date is required.")]
        public DateTime ReturnDateNow { get; set; } = DateTime.Now;

        [MaxLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? MainRemark { get; set; }

        public string ReturnBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Add Store is required.")]
        public int? AddStoreId { get; set; }
        public string? AddStoreName { get; set; }

        public bool ReturnTally { get; set; } = false;

        [MaxLength(50)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        [MaxLength(50)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public List<ProductionReturnAssySubVM> ProductionReturnAssySubVMs { get; set; } = new();
        public List<ProductionReturnAssyTrackVM> ProductionReturnAssyTrackVMs { get; set; } = new();

        // For selection UI
        public List<int> SelectedIssueIds { get; set; } = new();
        public List<int> SelectedIssueSubIds { get; set; } = new();
        public List<int> SelectedJobOrderIds { get; set; } = new();
    }

}
