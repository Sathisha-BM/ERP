using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface ILabourTrackReportService
    {
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);

        Task<List<string>> GetDocumentNumbersAsync(int custId, string docType);

        Task<List<LabourTrackDetailVM>> GetLabourTrackReportAsync(
            int? custId,
            string? docType,
            string? docNo,
            int? itemId);
    }
}
