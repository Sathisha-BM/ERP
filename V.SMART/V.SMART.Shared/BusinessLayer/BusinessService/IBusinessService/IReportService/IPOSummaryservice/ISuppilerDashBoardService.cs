using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using static V.SMART.Shared.ViewModels.SupplierDashboardViewModel.SupplierDashboardVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISupplierDashBoardService
{
    public interface ISuppilerDashBoardService
    {
        Task<List<VendorVM>> GetSuppliersByDateRangeAsync(DateTime? fromDate, DateTime? toDate);

        Task<SuppDashboardSummaryDto> GetSummaryAsync(SuppDashboardFilterDto filter);

        Task<OverviewDto> GetOverviewAsync(SuppDashboardFilterDto filter);
    }
}
