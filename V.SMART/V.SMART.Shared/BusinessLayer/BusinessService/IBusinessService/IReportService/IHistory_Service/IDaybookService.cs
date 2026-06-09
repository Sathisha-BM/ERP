using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IDaybookService
    {
        Task<List<DaybookVM>> GetDayBookAsync(
    DateTime fromDate,
    DateTime toDate);
    }
}
