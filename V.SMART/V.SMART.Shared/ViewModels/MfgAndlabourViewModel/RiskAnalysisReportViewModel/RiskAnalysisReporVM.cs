using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.ViewModels.MfgAndlabourViewModel.RiskAnalysisReportViewModel
{
    public class RiskAnalysisReporVM
    {
        
        public int RiskId { get; set; }

        public string? Prefix { get; set; }


        [Required(ErrorMessage = "Risk Analysis Report Number is required.")]
        [StringLength(100)]
        public string RiskNo { get; set; } = string.Empty;

        [Required]
        public DateTime? RiskDate { get; set; } = DateTime.Now;

        //[Required]
        //public int? CustId { get; set; }

        //[ForeignKey(nameof(CustId))]
        //public virtual Customer? Customer { get; set; }

        [Required]
        public int? CustId { get; set; }
        public CustomerVM? SelectedCustomer { get; set; }
        public string? CustName { get; set; }

        public string? RevieJson { get; set; }

        public string? PoNo { get; set; }
        public string? Suffix { get; set; }
        public DateTime? PoDate { get; set; }

        public int PoId { get; set; }


        //[Required]
        //public int ItemId { get; set; }
        //[ForeignKey(nameof(ItemId))]
        //public virtual Item Item { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        

        public ICollection<RiskAnalysisReporSubVM> RiskAnalysisReporSubVM { get; set; } = new List<RiskAnalysisReporSubVM>();
        
    }
}
