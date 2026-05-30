using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;
using Microsoft.Data.SqlClient;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.ViewModels;

namespace IQSMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService
{
    public class ItemWiseReportService : IItemWiseReportService
    {
        private readonly IReportExecutor _report;

        private readonly ICommonService _commonService;

        public ItemWiseReportService(IReportExecutor report,ICommonService commonService)
        {
            _report = report;

            _commonService = commonService;
        }

        public async Task<List<ItemWiseReportVM>> GetItemWiseReport(string itemCode, DateTime fromDate, DateTime toDate)
        {
            var parameters = new[]
            {
                new SqlParameter("@ItemCode", itemCode),
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate)
            };

            try
            {
                var result = await _report.ExecuteAsync<ItemWiseReportVM>("Sp_ItemWiseHistoryReport",parameters);

                return result ?? new List<ItemWiseReportVM>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<ItemVM>> SearchItemAsync(string searchText)
        {
            return await _commonService.SearchItemsAsync(searchText);
        }
    }
}