using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.PoTrackerViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService
{
    public interface IPoTrackerReportService
    {
        Task<List<PotrackerVM>> GetPotracker();
        //Task<List<PotrackerVM>> GetPotracker(DateTime Fromdate, DateTime Todate);
        Task<List<VendorVM>> GetAllVendors();
        Task<List<PotrackerVM>> GetNooflineItemDetails(string ProjectNo);
        Task<List<PotrackerVM>> ItemsAssignVendorPODetails(string PONo);
        Task<List<PotrackerVM>> PendingforAssigningDiff(string ProjectNo);
        Task<List<PotrackerVM>> PendingProjectDetails();
        
    }
}