using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.AnalysisReportViewModel
{
    public class SummaryGraphVM
    {
        public DateTime FromDate { get; set; } = DateTime.Today.AddDays(-30);
        public DateTime ToDate { get; set; } = DateTime.Today;

        public string SelectedTopic { get; set; } = "";
        public string SelectedCategory { get; set; } = "";
        public string SelectedChartType { get; set; } = "";

        public bool Summary { get; set; }
        public bool Detail { get; set; } = true;

        public bool ColumnMode { get; set; }
        public bool RowMode { get; set; }

        public string ChartTitle { get; set; } = "";
        public string XAxisTitle { get; set; } = "";
        public string YAxisTitle { get; set; } = "";
    }
}
