using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService;
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Maintenance.CalibrationHistoryAndMaintenance;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MaintenanceService
{
    public class CalibrationHistoryAndMaintenanceService : ICalibrationHistoryAndMaintenanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;



        public CalibrationHistoryAndMaintenanceService(IUnitOfWork unitOfWork,ICommonService commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
        }



        public async Task<List<ItemVM>> GetAllActiveInstrumentsAsynv()
            => await _commonService.GetAllActiveItemsByCategooryAsync("GAUGES & INSTRUMENTS");


        public async Task<List<CalibrationHistory>> GetAllCalibrationHistories()
        {
            var list = await _unitOfWork.CalibrationHistories.GetAllCalibrationHistories();
            return list.ToList();
        }

        public async Task<CalibrationHistory> GetCalbrationById(int id)
        {
            return await _unitOfWork.CalibrationHistories.GetAsync(id);
        }

        public async Task<List<InstrumentDetails>> FindAllUID(int id)
        {
            return await _unitOfWork.AllInstrumentDetails.FindAllUID(id);
        }

        public async Task<bool> IsUniqueIdExists(int ItemId, string uniqueId)
        {
            return await _unitOfWork.AllInstrumentDetails.ExistsByUniqueIdAsync(ItemId, uniqueId);
        }

        public async Task CreateInstrumentDetailsAsync(InstrumentDetails instrumentDetails)
        {
            await _unitOfWork.AllInstrumentDetails.CreateAsync(instrumentDetails);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateInstrumentDetails(InstrumentDetails instrumentDetails)
        {
            await _unitOfWork.AllInstrumentDetails.UpdateAsync(instrumentDetails);
            await _unitOfWork.SaveAsync();
        }

        public async Task CreateCalibrationAsync(CalibrationHistory calibrationHistory)
        {
            await _unitOfWork.CalibrationHistories.CreateAsync(calibrationHistory);
            await _unitOfWork.SaveAsync();
        }

        public async Task<bool> DeleteCalibrationHistory(int id)
        {
            var result = await _unitOfWork.CalibrationHistories.DeleteAsync(id);
            if (result)
            {
                await _unitOfWork.SaveAsync();
            }
            return result;
        }

        public async Task<InstrumentDetails> GetInstrumentDetailsById(int id)
        {
            var list = await _unitOfWork.AllInstrumentDetails.GetAsync(id);
            return list;
        }
    }
}
