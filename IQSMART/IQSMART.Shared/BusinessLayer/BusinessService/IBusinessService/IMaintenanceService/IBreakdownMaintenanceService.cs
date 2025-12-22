
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService
{
    public interface IBreakdownMaintenanceService
    {

        Task<List<Machine>> GetAllActiveMachinesAsync();


        Task<List<BreakdownMaintenance>> GetAllBreakdownMaintenances();

        Task<bool> FindDuplicateMaintenanceRecords(int machineId, DateTime breakdownDate, int? excludeId = null);
        
       Task<BreakdownMaintenance> GetBreakdownMaintenanceById(int id);
        Task CreateBreakdownMaintenance(BreakdownMaintenance breakdownMaintenance);
        Task<BreakdownMaintenance> UpdateBreakdownMaintenance(BreakdownMaintenance breakdownMaintenance);
        Task<bool> DeleteBreakdownMaintenance(int id);

       
    }
}
