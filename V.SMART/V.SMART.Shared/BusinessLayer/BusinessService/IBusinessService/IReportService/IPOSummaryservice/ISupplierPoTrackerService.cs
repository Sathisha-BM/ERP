using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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






    }
}
