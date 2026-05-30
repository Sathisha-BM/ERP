using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;
using V.SMART.Shared.ViewModels;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IItemWiseReportService
    {
        Task<List<ItemWiseReportVM>> GetItemWiseReport(string itemCode,DateTime fromDate,DateTime toDate);

        Task<IEnumerable<ItemVM>> SearchItemAsync(string searchText);
    }
}