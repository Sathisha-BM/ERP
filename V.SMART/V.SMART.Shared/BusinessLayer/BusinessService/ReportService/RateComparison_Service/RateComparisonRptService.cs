using Microsoft.Data.SqlClient;
using System.Data;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IRateComparison_Service;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.ViewModels.ReportViewModel.RateCompareVM;



namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.RateComparison_Service
{
    public class RateComparisonRptService : IRateComparisonRptService
    {
        private readonly IReportExecutor _reportExecutor;

        public RateComparisonRptService(IReportExecutor reportExecutor)
        {
            _reportExecutor = reportExecutor;
        }

        public async Task<List<RateComparisonRptVM>> GetRateComparisonAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@FromDate", SqlDbType.Date)
                    {
                        Value = fromDate.Date
                    },

                    new SqlParameter("@ToDate", SqlDbType.Date)
                    {
                        Value = toDate.Date
                    }

                };

                var result = await _reportExecutor.ExecuteAsync<RateComparisonRptVM>("Sp_RateComparison", parameters);

                return result?.ToList() ?? new List<RateComparisonRptVM>();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}