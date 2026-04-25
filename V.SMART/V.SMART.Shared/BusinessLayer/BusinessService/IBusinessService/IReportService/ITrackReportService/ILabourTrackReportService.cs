using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.ReportViewModel.PoPendingModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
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

        Task<List<PurchasePoPendingListVM>> GetPurchasePoListReport(string status);
    }
}
