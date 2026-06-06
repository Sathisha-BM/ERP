using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel
{
    public class ItemModificationReportVM
    {
        public long SlNo { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public string? CategoryName { get; set; }

        public string? MeasureUnit { get; set; }

        public string? HSNCode { get; set; }

        public string? SACCode { get; set; }

        public decimal? Rate { get; set; }

        public decimal? ROL { get; set; }

        public decimal? MOL { get; set; }

        public string? Specification { get; set; }

        public decimal? CGST { get; set; }

        public decimal? SGST { get; set; }

        public decimal? IGST { get; set; }

        public string? Remarks { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? DeletedBy { get; set; }

        public DateTime? ActionDate { get; set; }
    }
}

