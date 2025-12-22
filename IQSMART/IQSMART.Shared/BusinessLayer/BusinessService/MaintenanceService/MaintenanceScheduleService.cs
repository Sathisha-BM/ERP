using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService;
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MaintenanceService
{
    public class MaintenanceScheduleService : IMaintenanceScheduleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;



        public MaintenanceScheduleService(IUnitOfWork unitOfWork, ICommonService commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
        }

        public async Task<List<Machine>> GetAllMachinesAsymc()
            => await _commonService.GetAllMachineAsync();



        public async Task<bool> DeleteMaintenanceScheduleAsync(int scheduleId)
        {
            var result = await _unitOfWork.MaintenanceSchedules.DeleteAsync(scheduleId);
            await _unitOfWork.MaintenanceProcesses.DeleteByScheduleId(scheduleId);
            if (result)
            {
                await _unitOfWork.SaveAsync();
            }
            return result;
        }

        public async Task<List<MaintenanceSchedule>> GetAllMaintenanceSchedulesAsync()
        {
            var list = await _unitOfWork.MaintenanceSchedules.GetAllAsync();
            return list.ToList();
        }

        public async Task CreateMaintenanceSchedule(MaintenanceSchedule maintenanceSchedule)
        {
            await _unitOfWork.MaintenanceSchedules.CreateAsync(maintenanceSchedule);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateMaintenanceScheduleAsync(MaintenanceSchedule maintenanceSchedule)
        {
            await _unitOfWork.MaintenanceSchedules.UpdateAsync(maintenanceSchedule);
            await _unitOfWork.SaveAsync();
        }
        public async Task<List<MaintenanceSchedule>> GetAllWithMachinesAsync()
        {
           return await _unitOfWork.MaintenanceSchedules.GetAllWithMachinesAsync();
        }
    }
}
