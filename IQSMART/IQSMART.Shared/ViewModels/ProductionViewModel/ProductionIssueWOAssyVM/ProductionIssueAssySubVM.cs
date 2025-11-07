using IQSMART.Shared.Data.Master.Accounts_Module;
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
    public class ProductionIssueAssySubVM
    {
        public int IssueSubId { get; set; }

        [Required]
        public int IssueId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string MeasureUnit { get; set; }



        [Required]
        public int SlNo { get; set; }

        [Required]
        public int? ItemId { get; set; }

        [Precision(18, 3)]
        public decimal? IssueQty { get; set; }

        [Precision(18, 3)]
        public decimal? BalQty { get; set; }

        [Precision(18, 3)]
        public decimal? StockQty { get; set; }



        [MaxLength(300)]
        public string? Remark { get; set; }

        [MaxLength(100)]
        public string? BatchNo { get; set; }

        public int? CostId { get; set; }
        public string? ProjectNo { get; set; }

        public int RefJobOrderSubId { get; set; }


        public bool IsEditable { get; set; } = false;

    }
}
