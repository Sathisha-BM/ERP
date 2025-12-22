using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService;
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MaintenanceService
{
    public class BreakdownMaintenanceService: IBreakdownMaintenanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;


        public BreakdownMaintenanceService(IUnitOfWork unitOfWork, ICommonService commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;

        }


        public async Task<List<Machine>> GetAllActiveMachinesAsync()
           => await _commonService.GetAllMachineAsync();

        public async Task<List<BreakdownMaintenance>> GetAllBreakdownMaintenances()
        {
            var list = await _unitOfWork.BreakdownMaintenances.GetAllBreakdownMaintenance();

            // Put a breakpoint here
            return list;
        } 

        public async Task<BreakdownMaintenance> GetBreakdownMaintenanceById(int id)
        {
            return await _unitOfWork.BreakdownMaintenances.GetAsync(id);
        }
        public async Task<bool> FindDuplicateMaintenanceRecords(int machineId, DateTime breakdownDate, int? excludeId = null)
        {
            return await _unitOfWork.BreakdownMaintenances.ExistsByMachineAndDateAsync(machineId, breakdownDate, excludeId);
        }
        public async Task CreateBreakdownMaintenance(BreakdownMaintenance breakdownMaintenance)
        {
             await _unitOfWork.BreakdownMaintenances.CreateAsync(breakdownMaintenance);
            await _unitOfWork.SaveAsync();  
        }
        public async Task<BreakdownMaintenance> UpdateBreakdownMaintenance(BreakdownMaintenance breakdownMaintenance)
        {
            var updatedEntity = await _unitOfWork.BreakdownMaintenances.UpdateAsync(breakdownMaintenance);
            await _unitOfWork.SaveAsync();
            return updatedEntity;
        }
        public async Task<bool> DeleteBreakdownMaintenance(int id)
        {
            var result = await _unitOfWork.BreakdownMaintenances.DeleteAsync(id);
            if (result)
            {
                await _unitOfWork.SaveAsync();
            }
            return result;
        }
    }
}
