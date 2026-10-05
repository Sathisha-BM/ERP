using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Production.DailyProductionLog;
using V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionSummaryService
{
	public interface IProductionAnalysisService
	{
		Task<List<ProductionAnalysisVM>> GetProductionAnalysis(DateTime fromDate, DateTime toDate, int reportType);


		Task<List<ProductionLog>> GetDateWiseProductionAnalysis(
		DateTime fromDate,
		DateTime toDate,
		int selectedState);

        
    }
}
