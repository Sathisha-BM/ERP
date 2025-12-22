using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IBreakdownMaintenance
{
    public interface IBreakdownMaintenanceRepository : IRepository<BreakdownMaintenance>
    {
        Task<List<BreakdownMaintenance>> GetAllBreakdownMaintenance();
        Task<bool> ExistsByMachineAndDateAsync(int machineId, DateTime breakdownDate, int? excludeId = null);



    }
}
