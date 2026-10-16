using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.DashboadrViewModel
{
	public class PurchaseValueChartVM
	{
		public int Year { get; set; }

		public int Month { get; set; }

		public string MonthName { get; set; } = string.Empty;

		public decimal PurchaseValue { get; set; }
	}
	public class ProjectDashboardChartVM
	{
		public string Category { get; set; }

		public string MonthName { get; set; }

		public decimal ReleasedCount { get; set; }

		public decimal UsedCount { get; set; }
	}
	public class QuantityDashboardChartVM
	{
		public string Category { get; set; } = string.Empty;

		public string MonthName { get; set; } = string.Empty;

		public decimal ReleasedQty { get; set; }

		public decimal PurchaseQty { get; set; }
	}
	public class LineItemDashboardChartVM
	{
		public string Category { get; set; }

		public string MonthName { get; set; }

		public int ReleasedLineItems { get; set; }

		public int PurchaseLineItems { get; set; }
	}
	public class RejectionReworkDashboardChartVM
	{
		public string MonthName { get; set; } = "";
		
		public decimal RejectQty { get; set; }

		public decimal ReworkQty { get; set; }
	}

	public class DashboardChartSliceVM
	{
		public string Category { get; set; }= string.Empty;
		public decimal Value { get; set; }
	}


}

