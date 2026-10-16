using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.DashboadrViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionSummaryService
{
	public  interface ISupplierPoTrackerService
	{
		Task<List<SupplierPoTrackerVM>> GetSupplierTrack();
		//Task<List<SupplierPoTrackerVM>> GetVendorDetails();

		Task<List<Dictionary<string, object>>> GetVendorDetails(string vendorname);


		Task<List<Dictionary<string, object>>> GetLineItemDetails(string poids, string vendorName);


		Task<List<Dictionary<string, object>>> GetVendorDetailsOfTotalNoOfLineItems(string vendorNames);

		Task<List<Dictionary<string, object>>> GetRejectionAnalysis();
		//Abhishek
		Task<List<string>> GetMainRemarksAsync();
		Task<IEnumerable<string>> GetMainRemarksAsyncByDate(DateTime? fromDate,DateTime? toDate);

		Task<IEnumerable<PurchaseValueChartVM>> GetPurchaseValueChartAsync(string mainRemark,DateTime fromDate,DateTime toDate);

		Task<IEnumerable<PurchaseValueChartVM>> GetAllPurchaseValueChartAsync(DateTime fromDate,DateTime toDate);

		// New method
		Task<IEnumerable<ProjectDashboardChartVM>> GetProjectDashboardAsync(DateTime fromDate,DateTime toDate);

		Task<IEnumerable<QuantityDashboardChartVM>> GetQuantityDashboardAsync(DateTime fromDate,DateTime toDate);

		Task<IEnumerable<LineItemDashboardChartVM>> GetLineItemDashboardAsync(DateTime fromDate,DateTime toDate);

		Task<IEnumerable<RejectionReworkDashboardChartVM>> GetRejectionReworkDashboardAsync(DateTime fromDate,DateTime toDate);














	}
}
