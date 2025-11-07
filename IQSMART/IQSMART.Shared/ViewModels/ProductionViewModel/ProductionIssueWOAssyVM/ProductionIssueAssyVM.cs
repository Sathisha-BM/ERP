using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM
{
    public class ProductionIssueAssyVM
    {
        public int IssueId { get; set; }

        [Required]
        [MaxLength(50)]
        public string IssueNo { get; set; }

        [Required]
        public string Suffix { get; set; }

        [Required]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Required]
        public DateTime IssueDateNow { get; set; } = DateTime.Now;

        public int? CustId { get; set; }
        public string CustName { get; set; }

        public string? IssueToWhom { get; set; }

        [Required]
        public int? StoreIssId { get; set; }

        public string? StoreIssName { get; set; }


        [Required]
        public int NoOfItems { get; set; }

        [MaxLength(300)]
        public string? MainRemark { get; set; }
        public bool IssueTally { get; set; } = false;


        [Required]
        public int? AssyId { get; set; }
        public string AssyItemCode { get; set; }

        [Required]
        public int? JobId { get; set; }
        public string JobNo { get; set; }

        public string? RefPONo { get; set; }
        public DateTime? RefPODate { get; set; }

        [Precision(18, 3)]
        public decimal JobQty { get; set; }


        /// Audit Fields
        /// 
        [MaxLength(100)]
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public List<ProductionIssueAssySubVM>? ProductionIssueAssySubVMs { get; set; } = new();
    }
}
