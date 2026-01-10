using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ContractReviewVM
{
    public class ContractReviewMasterVM
    {
        
        public int SlNo { get; set; }

        [Required(ErrorMessage ="Please Enter Description")]
        public string Description { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
