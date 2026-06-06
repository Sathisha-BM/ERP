using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel.ItemModificationReportVM;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IItemModificationReportServices
    {
        Task<List<ItemModificationReportVM>> GetReport(DateTime fromDate,DateTime toDate,string reportType);
    }
}
