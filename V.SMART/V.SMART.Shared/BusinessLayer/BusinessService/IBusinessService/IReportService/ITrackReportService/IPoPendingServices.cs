
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Threading.Tasks;

using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IPoPendingServices
    {

        Task<List<ComboModelVM>> GetCustomerList(int? custId, DateTime? fromDate, DateTime? toDate, string subType);

        Task<List<ComboModelVM>> GetVendorList(int? vendorId, DateTime? fromDate, DateTime? toDate, string subType);

        Task<List<PoPendingDetailsVM>> GetPoPendingDetails(string type, int id, DateTime? fromDate, DateTime? toDate, string subType);

    }
}