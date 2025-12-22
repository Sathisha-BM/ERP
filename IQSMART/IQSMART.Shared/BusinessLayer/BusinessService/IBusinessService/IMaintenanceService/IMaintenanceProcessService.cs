using IQSMART.Shared.Data.Maintanence;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService
{
    public interface IMaintenanceProcessService
    {
        Task<(bool CanSave, String Message)> IsValid(List<MaintenanceProcess> list);
        Task<List<MaintenanceSchedule>> ShowMaintenanceProcessList(DateTime SelectedDate);
        Task<String> GetLatestMaintenanceDate(int MachId);
        Task<DateTime> GetNextDueDate(int MainId);
        Task<String> GetMaintenanceNameById(int MainId);
        Task<List<MaintenanceProcess>> GetAllHistory(int MachId);
        Task<List<MaintenanceProcess>> GetMaintenanceProcessesById(int machId, int mainId, int ScheduleId, DateTime selecteddate);
        Task<bool> FindStatus(int machId, int mainId,int ScheduleId, DateTime selecteddate);
        Task UpdateStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate);
    }
}
