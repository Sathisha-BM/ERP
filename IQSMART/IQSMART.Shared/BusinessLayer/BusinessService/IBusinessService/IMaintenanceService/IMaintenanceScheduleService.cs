using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService
{
    public interface IMaintenanceScheduleService
    {

        Task<List<Machine>> GetAllMachinesAsymc();

        Task<bool> DeleteMaintenanceScheduleAsync(int scheduleId);
        Task<List<MaintenanceSchedule>> GetAllMaintenanceSchedulesAsync();

        Task CreateMaintenanceSchedule(MaintenanceSchedule maintenanceSchedule);

        Task UpdateMaintenanceScheduleAsync(MaintenanceSchedule maintenanceSchedule);

        Task<List<MaintenanceSchedule>> GetAllWithMachinesAsync();
    }
}
