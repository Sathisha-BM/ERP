using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.DashboadrViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IDashboardService
{
    public interface IDashboardService
    {
        Task<DashBordSummaryVM> GetSummaryAsync();
    }
}
