using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface IProcessService
    {
        Task<(List<Process> processes, int TotalCount)>
            SearchWithDynamicFilterAsync(int pageNumber, int pageSize,
            Dictionary<string, object>? filters);
        Task<(bool CanDelete, string Message)> CanDeleteProcessAsync(int processId);

        Task<bool> DeleteProcessAsync(int processId);

    }
}
