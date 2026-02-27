using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService
{
    public interface ICustomerService
    {
        Task<bool> CheckGstinExists(string gstNo);
        Task<(bool CanDelete, string Message)> CanDeleteCustomerAsync(int custId);
        Task<(List<CustomerVM> customerVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<bool> DeleteCustomerByCustIdAsync(int custId);


    }
}
