using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Production.ProductionIssueWOAssy
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.EntityFrameworkCore;

    public class ProductionIssueAssy
    {
        [Key]
        public int IssueId { get; set; }

        [Required, MaxLength(50)]
        public string IssueNo { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Suffix { get; set; }

        [Required]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Required]
        public DateTime IssueDateNow { get; set; } = DateTime.Now;


        public int? CustId { get; set; }
        [ForeignKey(nameof(CustId))]
        public virtual Customer? Customer { get; set; }
        public string? IssueToWhom { get; set; }

        [Required]
        public int? StoreIssId { get; set; }  
        [ForeignKey(nameof(StoreIssId))]
        public virtual Store? StoreIssue { get; set; }

        [Required]
        public int NoOfItems { get; set; }

        [MaxLength(300)]
        public string? MainRemark { get; set; }

        public bool IssueTally { get; set; } = false;

        [Required]
        public int? AssyId { get; set; }
        [ForeignKey(nameof(AssyId))]
        public virtual Item? AssyItem { get; set; }

        [Required]
        public int? JobId { get; set; }
        [ForeignKey(nameof(JobId))]
        public virtual JobOrder? JobOrder { get; set; }

        [Precision(18, 3)]
        public decimal IssueQty { get; set; }

        [Required, MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public virtual ICollection<ProductionIssueAssySub> ProductionIssueAssySubs { get; set; }
    }

}
