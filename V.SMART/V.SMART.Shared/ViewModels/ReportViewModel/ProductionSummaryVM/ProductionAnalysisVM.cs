using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM
{
	public class ProductionAnalysisVM
	{

		public long SLNo { get; set; }

		public int MachineId { get; set; }
		public int StaffId { get; set; }
		public int ProcessId { get; set; }

		public string Name { get; set; }
		public string Process { get; set; }

		public int LogYear { get; set; }

		public int LogMonth { get; set; }

		public decimal Qty { get; set; }
		public decimal Total { get; set; }

		public string? ItemCode { get; set; }


		public Dictionary<string, decimal> MonthData { get; set; }= new Dictionary<string, decimal>();
		public Dictionary<string, object?> GroupColumns { get; set; } = new();

		//public long SLNo { get; set; }

		////public int Code { get; set; } 

		//public string Name { get; set; } = "";

		//public decimal Jan { get; set; }
		//public decimal Feb { get; set; }
		//public decimal Mar { get; set; }
		//public decimal Apr { get; set; }
		//public decimal May { get; set; }
		//public decimal Jun { get; set; }
		//public decimal Jul { get; set; }
		//public decimal Aug { get; set; }
		//public decimal Sep { get; set; }
		//public decimal Oct { get; set; }
		//public decimal Nov { get; set; }
		//public decimal Dec { get; set; }

		//// Dynamic month values
		//public Dictionary<string, decimal> MonthData { get; set; } = new();

	}
}
