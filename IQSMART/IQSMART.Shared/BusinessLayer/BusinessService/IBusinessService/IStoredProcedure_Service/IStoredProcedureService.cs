using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IStoredProcedure_Service
{
    public interface IStoredProcedureService
    {
        Task SyncProceduresAsync();
    }
}
