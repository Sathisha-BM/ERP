using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionSummaryService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Data.Production.DailyProductionLog;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM;
using SqlParameter = Microsoft.Data.SqlClient.SqlParameter;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.ProductionSummaryService
{
	public class ProductionAnalysisService : IProductionAnalysisService
	{

		private readonly IReportExecutor _report;
		private readonly ICommonService _commonService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILoggingService _logs;

		public ProductionAnalysisService(IReportExecutor report, ICommonService commonService, IUnitOfWork unitOfWork, ILoggingService logs)
		{
			_report = report;
			_commonService = commonService;
			_unitOfWork = unitOfWork;
			_logs = logs;

		}


		public async Task<List<ProductionAnalysisVM>> GetProductionAnalysis(DateTime fromDate, DateTime toDate, int reportType)
		{
			var parameters = new[]
			{
			new SqlParameter("@FromDate", fromDate),
			new SqlParameter("@ToDate", toDate),
			new SqlParameter("@reportType", reportType)

			};
			var result = await _report.ExecuteAsync<ProductionAnalysisVM>("Sp_ProductionAnalysisDetails", parameters);
			return result ?? new List<ProductionAnalysisVM>(); ;
		}

        

        public async Task<List<ProductionLog>> GetDateWiseProductionAnalysis(DateTime fromDate, DateTime toDate, int selectedState)
		{
			try
			{
				var query = _unitOfWork.ProductionLogs
					.GetQueryable()
					.AsNoTracking()
					.Include(x => x.Process)
					.Include(x => x.RouteCard)
                    .Include(x => x.Machine)									
                    .Include(x => x.ItemIn)									
					.Where(x =>
						x.LogDate >= fromDate &&
						x.LogDate < toDate.AddDays(1));

				// State 6 = Rejection Qty
				if (selectedState == 6)
				{
					query = query.Where(x => x.RejQty > 0);
				}

				// State 7 = Production Qty Cost
				else if (selectedState == 7)
				{
					query = query.Where(x =>
						x.AccQty > 0 &&
						x.ProcessCost > 0);
				}



				// State 8 = Rejection Qty Cost
				else if (selectedState == 8)
				{
					query = query.Where(x =>
						x.RejQty > 0 &&
						x.ProcessCost > 0);
				}
				else if (selectedState == 9)
				{
					query = query.Where(x => x.AccQty > 0);
				}
				else if (selectedState == 10)
				{
					query = query.Where(x => x.RejQty > 0);
				}
                else if (selectedState == 14)
                {
                    query = query.Where(x => x.RejQty > 0);
                }
                // Other states = Production Qty
                else
				{
					query = query.Where(x => x.AccQty > 0);
				}

				var data = await query
					.OrderBy(x => x.LogDate)
					.ThenBy(x => x.MachineId)
                    //.ThenBy(x => x.LogNo + x.Suffix)
                    .ThenBy(x => x.LogNo)
                    .ThenBy(x => x.Suffix)
					.ThenBy(x => x.RouteCard.Suffix)
                    .ToListAsync();


                return data;
			}
			catch (Exception ex)
			{
				Console.WriteLine(
					$"Error in GetDateWiseProductionAnalysis: {ex.Message}");

				return new List<ProductionLog>();
			}
		}

		
	}
}
