using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.ViewModels.PlanningViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IQSMART.Shared.Pages.Planning_Module_Pages.Authorization_Pages.Authorization;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService
{
    public interface IApprovalService
    {
        Task<List<ApprovalVM>> GetPendingApprovalsAsync(string type, string level, string userName);
        Task<bool> ApproveAsync(ApprovalVM record, string type, string level, string userName, UserAuthority authority);
        Task<bool> RejectAsync(ApprovalVM record, string type, string level, string reason, string userName);
        Task<bool> BulkApproveAsync(List<ApprovalVM> records, string type, string level, string username);
        Task<bool> BulkRejectAsync(List<ApprovalVM> records, string type, string level, string reason, string username);
    }

}
