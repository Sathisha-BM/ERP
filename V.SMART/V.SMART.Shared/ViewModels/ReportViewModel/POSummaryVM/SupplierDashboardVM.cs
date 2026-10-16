using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.SupplierDashboardViewModel
{
    public class SupplierDashboardVM
    {
        public class SuppDashboardSummaryDto
        {
            public SupSummaryCardDto Total_Line_Item { get; set; } = new();
            public SupSummaryCardDto Total_Qty { get; set; } = new();
            public SupSummaryCardDto Total_Purchase { get; set; } = new();
            public SupSummaryCardDto OTD { get; set; } = new();
            public SupSummaryCardDto Rej_Rew_Qty { get; set; } = new();
            public SupSummaryCardDto Rej_RewPer { get; set; } = new();
            
        }
        public class SupSummaryCardDto
        {
            public string V1 { get; set; } = "0";
            public string V2 { get; set; } = "₹0";
            public string V3 { get; set; } = "0";
            public string V4 { get; set; } = "₹0";
        }

        public class SuppDashboardFilterDto
        {
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string Period { get; set; } = "This Week";
     
            public string GroupBy { get; set; } = "Day";

            public string Tab { get; set; } = "Overview";
            public int vendcode { get; set; }
        }
        public class OverviewDto
        {
            /// <summary>One series per trade type: Sales, Purchase, Export, Labour, Sub-Con</summary>
            public List<ChartSeriesDto> SalesTrend { get; set; } = new();
                        
        }
        public class ChartSeriesDto
        {
            public string Name { get; set; } = "";
            public List<ChartPointDto> Data { get; set; } = new();
        }
        public class ChartPointDto
        {
            public string Label { get; set; } = "";
            public decimal Value { get; set; }
        }
        public class ChartDataDto
        {
            public DateTime Date { get; set; }

            public decimal Value { get; set; }
        }

    }
}
