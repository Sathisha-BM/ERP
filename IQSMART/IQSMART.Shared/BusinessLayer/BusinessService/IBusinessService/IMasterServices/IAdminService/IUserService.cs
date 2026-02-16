using IQSMART.Shared.Data.Enum;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.AdminViewmodel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAdminService
{
    public interface IUserService
    {
        Task<List<State>> GetStatesAsync();

        Task<UserVM> UpsertUserAsync(UserVM vm);
        Task<(List<UserVM> userVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<(bool CanDelete, string Message)> CanDeleteUserAsync(int userId);

        Task<bool> DeleteUserbyUserIdAsync(int userId);
        Task<UserRole> GetCurrentUserRoleAsync(ClaimsPrincipal user);
        Task<UserVM?> GetUserForEditAsync(int userId);
        Task<UserVM> GetNewUserAsync();
        Task<List<Staff>> GetAvailableStaffAsync();
        Task<bool> IsAssignStatesFeatureEnabledAsync();
    }
}
