using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel
{
    public class RiskAnalysisMasterVM
    {
        public int RiskMasterId { get; set; }
        public string RiskData { get; set; } = string.Empty;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? ReviewHeaders { get; set; }

        public string Description { get; set; } = string.Empty;
        public string? ReviewJson { get; set; }

        public Dictionary<string, string> ReviewHeaderValues { get; set; } = new();
    }
}
