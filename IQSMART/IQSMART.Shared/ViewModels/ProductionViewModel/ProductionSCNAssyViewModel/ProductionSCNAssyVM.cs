using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ProductionViewModel.ProductionSCNAssyViewModel
{
    public class ProductionSCNAssyVM
    {
        public int SCNId { get; set; }

        public string SCNNo { get; set; } = string.Empty;

        public string Suffix { get; set; } = string.Empty;

        public DateTime SCNDate { get; set; } = DateTime.Now;

        public DateTime SCNDateNow { get; set; } = DateTime.Now;

        public string? MainRemark { get; set; }

        public int? AddStoreId { get; set; }
        public string? AddStoreName { get; set; }

        public int? IssueStoreId { get; set; }
        public string? IssueStoreName { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Sub list
        public List<ProductionSCNAssySubVM> ProductionSCNAssySubVMs { get; set; } = new();

    }
}
