using IQSMART.Shared.Data.Maintanence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.ICalibrationHistoryAndMaintenance
{
    public interface ICalibrationHistoryRepository : IRepository<CalibrationHistory>
    {
        Task<List<CalibrationHistory>> GetAllCalibrationHistories();
    }

}
