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
    public class ProductionIssueAssyTrackVM
    {

        public int Id { get; set; }

        public int? RefIssueId { get; set; }

        public int? RefIssueSubId { get; set; }

        [Required(ErrorMessage = "Job Number Selection is required.")]
        public int? RefJobOrderId { get; set; }

        public string? RefJobNo { get; set; }

        public int? ItemId { get; set; }

        [Precision(18, 3)]
        public decimal IssuedQty { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
