using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.ICalibrationHistoryAndMaintenance
{
    public interface IInstrumentDetailsRepository : IRepository<InstrumentDetails>
    {
        Task<List<InstrumentDetails>> FindAllUID(int ItemId);

        Task<bool> ExistsByUniqueIdAsync(int ItemId, string uniqueId);
    }

}
