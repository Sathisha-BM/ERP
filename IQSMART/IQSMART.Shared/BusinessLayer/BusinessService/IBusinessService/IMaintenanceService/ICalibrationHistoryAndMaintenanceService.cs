using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Maintenance.CalibrationHistoryAndMaintenance;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService
{
    public interface ICalibrationHistoryAndMaintenanceService
    {

        Task<List<ItemVM>> GetAllActiveInstrumentsAsynv();
        Task<List<CalibrationHistory>> GetAllCalibrationHistories();

        Task<CalibrationHistory> GetCalbrationById(int id);

        Task<InstrumentDetails> GetInstrumentDetailsById(int id);

        Task<List<InstrumentDetails>> FindAllUID(int id);

        Task<bool> IsUniqueIdExists(int ItemId, string uniqueId);

        Task CreateInstrumentDetailsAsync(InstrumentDetails instrumentDetails);

        Task CreateCalibrationAsync(CalibrationHistory calibrationHistory);

        Task UpdateInstrumentDetails(InstrumentDetails instrumentDetails);

        Task<bool> DeleteCalibrationHistory(int id);
    }
}
