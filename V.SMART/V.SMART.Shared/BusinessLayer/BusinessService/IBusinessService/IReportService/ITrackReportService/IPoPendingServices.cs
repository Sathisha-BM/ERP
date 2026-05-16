using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Threading.Tasks;
using IQSMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IPoPendingServices
    {
        // 🔹 Customer Dropdown
        Task<List<ComboModelVM>> GetCustomerList(int? custId);

        // 🔹 Vendor Dropdown
        Task<List<ComboModelVM>> GetVendorList(int? vendorId);

        // 🔥 PO Pending Details
        Task<List<PoPendingDetailsVM>> GetPoPendingDetails(string type, int id);
    }
}