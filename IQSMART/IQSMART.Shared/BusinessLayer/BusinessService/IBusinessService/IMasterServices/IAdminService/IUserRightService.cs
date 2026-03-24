using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAdminService
{
    public interface IUserRightService
    {
        Task SyncRightsForUserAsync(int userId);
    }
}
