using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel
{
    public class ReBaggingVM
    {
        public int ReBaggingId { get; set; }
        public string? RBFMNo { get; set; }
        public DateTime RBFMDate { get; set; } = DateTime.Today;
        public string? CodeNo { get; set; }
        public string? BatchNo { get; set; }
        public string? CheckedBy { get; set; }
        public string? VerifiedBy { get; set; }
    }
}
