


using V.SMART.Shared.ViewModels.ReportViewModel.RateCompareVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IRateComparison_Service
{
    public interface IRateComparisonRptService
    {
        Task<List<RateComparisonRptVM>> GetRateComparisonAsync(DateTime fromDate,DateTime toDate);
    }
}