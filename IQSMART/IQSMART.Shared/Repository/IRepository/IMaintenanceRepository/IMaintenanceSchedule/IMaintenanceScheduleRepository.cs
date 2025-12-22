using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IMaintenanceSchedule
{
    public interface IMaintenanceScheduleRepository : IRepository<MaintenanceSchedule>
    {
        Task<List<MaintenanceSchedule>> GetAllWithMachinesAsync();
        Task<List<MaintenanceSchedule>> FindMachineIdById(int MachId);
    }

}
