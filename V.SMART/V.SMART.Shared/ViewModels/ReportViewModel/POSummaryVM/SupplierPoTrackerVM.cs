using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM
{
	public  class SupplierPoTrackerVM
	{

		public long SlNo { get; set; }
		public string? VendorName { get; set; }
		public string? Scope { get; set; }
		public int? NoOfProjects { get; set; }
		public int? NoOfLineItems { get; set; }
		public decimal TotalQuantity { get; set; }
		public string? ProjectNos { get; set; }
	}
}
