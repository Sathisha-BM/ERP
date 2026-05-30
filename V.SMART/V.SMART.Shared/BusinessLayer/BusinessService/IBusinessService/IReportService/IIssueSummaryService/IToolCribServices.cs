using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IToolCribServices
    {
        Task<List<ToolCribVM>> GetReport(
            DateTime? fromDate,
            DateTime? toDate,
            string? type);
    }
}