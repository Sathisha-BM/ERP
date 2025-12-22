using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IMaintenanceProcess
{
    public interface IMaintenanceProcessRepository : IRepository<MaintenanceProcess>
    {
        Task<String> LatestMaintenanceDate(int MachId);

        Task<List<MaintenanceProcess>> GetAllHistory(int machId);

        Task<List<MaintenanceProcess>> GetMaintenanceProcessesById(int machId, int mainId, int ScheduleId, DateTime selecteddate);

        Task<bool> FindStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate);

        Task UpdateStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate);

        Task DeleteByScheduleId(int ScheduleId);
    }
}
