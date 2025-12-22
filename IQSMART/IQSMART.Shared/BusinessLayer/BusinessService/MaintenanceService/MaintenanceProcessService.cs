using DocumentFormat.OpenXml.Spreadsheet;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService;
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Pages.Master_Module_pages.Machine_Pages;
using IQSMART.Shared.Repository;
using IQSMART.Shared.Repository.IRepository;
using MudBlazor.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MaintenanceService
{
    public class MaintenanceProcessService : IMaintenanceProcessService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;


        public MaintenanceProcessService(IUnitOfWork unitOfWork, ICommonService commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
        }


        public MaintenanceSchedule TempMaintenanceSchedule { get; set; }
        public DateTime TempSelectedDate { get; set; }= DateTime.Now;
        public DateTime Tempfromdate { get; set; } = DateTime.Now;
        public DateTime Temptodate { get; set; } = DateTime.Now;

        private List<MaintenanceSchedule> MaintenanceProcessList = new();
        public bool IsReport { get; set; }

        public bool IsRepeating{get;set; }
        public bool IsReturnfromPage { get; set; }
        public bool IsReturningFromSubPage { get; set; }




        public List<SelectedListItemTemp> MaintenancetypeList = new()
        {
            new SelectedListItemTemp { Id = 1, Name = "Daily" },
            new SelectedListItemTemp { Id = 2, Name = "Weekly" },
            new SelectedListItemTemp { Id = 3, Name = "Fortnightly" },
            new SelectedListItemTemp { Id = 4, Name = "Monthly" },
            new SelectedListItemTemp { Id = 5, Name = "Quarterly" },
            new SelectedListItemTemp { Id = 6, Name = "Bi-Annual" },
            new SelectedListItemTemp { Id = 7, Name = "Annual" }
        };

        public async Task<(bool CanSave, String Message)> IsValid(List<MaintenanceProcess> list)
        {

            return await Task.FromResult((true, "Validation successful"));
        }
        public async Task<List<MaintenanceSchedule>> ShowMaintenanceProcessList(DateTime SelectedDate)
        {

            String ScheduleDay;

            List<Data.Master.Inventory.Machine> MachineList = new();


            MachineList = await _commonService.GetAllMachineAsync();

            List<MaintenanceSchedule> ScheduleList = new();

            if(!IsReport)
            {
                MaintenanceProcessList=new List<MaintenanceSchedule>();
            }
            if(IsRepeating)
            {
                MaintenanceProcessList = new List<MaintenanceSchedule>();
                IsRepeating = false;
            }   
            foreach (var Machine in MachineList)
            {
                ScheduleList = await _unitOfWork.MaintenanceSchedules.FindMachineIdById(Machine.MachineId);
                foreach (var Schedule in ScheduleList)
                {
                    ScheduleDay = Schedule.ScheduleDay.ToString();
                    switch (Schedule.MaintenanceId)
                    {
                        //Daily
                        case 1:
                            // MaintenanceProcessList.Add(Schedule);
                            MaintenanceProcessList.Add(new MaintenanceSchedule
                            {
                                ScheduleId = Schedule.ScheduleId,
                                MachineId = Schedule.MachineId,
                                Machine=Schedule.Machine,
                                MaintenanceId = Schedule.MaintenanceId,
                                Description = Schedule.Description,
                                ScheduleDay = Schedule.ScheduleDay,
                                DocNo = Schedule.DocNo,
                                RevisionNo = Schedule.RevisionNo,
                                RevisionDate = Schedule.RevisionDate,
                                CreatedDate = Schedule.CreatedDate,
                                CreatedBy = Schedule.CreatedBy,
                                ModifiedBy = Schedule.ModifiedBy,
                                ModifiedDate=SelectedDate,
                                // not mapped UI only fields
                                MaintenanceName = Schedule.MaintenanceName,
                                ScheduleDate= SelectedDate
                                // 💥 only UI-date changes

                            });

                            break;
                        //Weekly
                        case 2:
                            if (ScheduleDay == SelectedDate.DayOfWeek.ToString())
                            {
                                Schedule.ScheduleDate= SelectedDate.Date;
                                MaintenanceProcessList.Add(Schedule);
                            }
                            break;

                        //fortnightly
                        case 3:
                            var numeric = new string(ScheduleDay.Where(char.IsDigit).ToArray());

                            if (int.TryParse(numeric, out int scheduleDay))
                            {
                                if (scheduleDay == SelectedDate.Day || scheduleDay+15 == SelectedDate.Day)
                                {
                                    Schedule.ScheduleDate = SelectedDate.Date;
                                    MaintenanceProcessList.Add(Schedule);
                                }
                            }
                            break;

                        //Monthly
                        case 4:
                            var numeric1 = new string(ScheduleDay.Where(char.IsDigit).ToArray());
                            if(int.TryParse(numeric1, out int scheduleDay1))
                            {
                                if (scheduleDay1 == SelectedDate.Day)
                                {
                                    Schedule.ScheduleDate = SelectedDate.Date;
                                    MaintenanceProcessList.Add(Schedule);
                                }
                            }
                            break;

                        //Quarterly
                        case 5:
                            if (DateTime.TryParseExact(ScheduleDay, "MMMM",
                                System.Globalization.CultureInfo.InvariantCulture,
                                System.Globalization.DateTimeStyles.None,
                                out DateTime date))
                            {
                                int ScheduleMonth = date.Month;
                                int monthNumber = Convert.ToInt32(SelectedDate.Month);
                                if (((ScheduleMonth == monthNumber) || (ScheduleMonth + 3 == monthNumber) || (ScheduleMonth + 6 == monthNumber) || (ScheduleMonth + 9 == monthNumber)) && (SelectedDate.Day == 1))
                                {Schedule.ScheduleDate = SelectedDate.Date;
                                    MaintenanceProcessList.Add(Schedule);
                                }
                            }

                            break;
                        case 6:
                            // Bi-Annual
                            if (DateTime.TryParseExact(ScheduleDay, "MMMM",
                                   System.Globalization.CultureInfo.InvariantCulture,
                                   System.Globalization.DateTimeStyles.None,
                                   out DateTime datetemp))
                              
                            {
                                int ScheduleMonth = datetemp.Month;
                                int monthNumber = SelectedDate.Month;
                                if (((ScheduleMonth == monthNumber) || (ScheduleMonth + 6 == monthNumber)) && (SelectedDate.Day == 1))
                                {
                                    Schedule.ScheduleDate = SelectedDate.Date;
                                    MaintenanceProcessList.Add(Schedule);
                                }
                            }
                            break;


                        case 7:
                            //Annual
                            if ((ScheduleDay == SelectedDate.ToString("MMMM")) && (SelectedDate.Day == 1))
                            {
                                Schedule.ScheduleDate = SelectedDate.Date;
                                MaintenanceProcessList.Add(Schedule);
                            }

                            break;
                        default:

                            break;
                    }
                }

            }
            foreach (var item in MaintenanceProcessList)
            {
                var maintenanceName = MaintenancetypeList.FirstOrDefault(m => m.Id == item.MaintenanceId);
                if (maintenanceName != null)
                {
                    item.MaintenanceName = maintenanceName.Name;
                }
            }
            return MaintenanceProcessList;
        }
        public async Task<String> GetLatestMaintenanceDate(int MachId)
        {
            return await _unitOfWork.MaintenanceProcesses.LatestMaintenanceDate(MachId);
        }
        public async Task<DateTime> GetNextDueDate(int MainId)
        {
            DateTime NextDueDate = TempSelectedDate;
            switch (MainId)
            {
                case 1:
                    //Daily
                    NextDueDate = DateTime.Now.AddDays(1);
                    break;
                case 2:
                    //Weekly
                    NextDueDate = DateTime.Now.AddDays(7);
                    break;
                case 3:
                    //Fortnightly
                    NextDueDate = DateTime.Now.AddDays(15);
                    break;
                case 4:
                    //Monthly
                    NextDueDate = DateTime.Now.AddMonths(1);
                    break;
                case 5:
                    //Quarterly
                    NextDueDate = DateTime.Now.AddMonths(3);
                    break;
                case 6:
                    //Bi-Annual
                    NextDueDate = DateTime.Now.AddMonths(6);
                    break;
                case 7:
                    //Annual
                    NextDueDate = DateTime.Now.AddYears(1);
                    break;
                default:
                    break;
            }
            return await Task.FromResult(NextDueDate);
        }
        public async Task<String> GetMaintenanceNameById(int MainId)
        {
            var item = MaintenancetypeList.FirstOrDefault(m => m.Id == MainId);
            return await Task.FromResult(item != null ? item.Name : String.Empty);
        }
        public async Task<List<MaintenanceProcess>> GetAllHistory(int MachId)
        {
            return await _unitOfWork.MaintenanceProcesses.GetAllHistory(MachId);
        }
        public async Task<List<MaintenanceProcess>> GetMaintenanceProcessesById(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {
            return await _unitOfWork.MaintenanceProcesses.GetMaintenanceProcessesById(machId,mainId,ScheduleId,selecteddate);
        } 

        public async Task<bool> FindStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {
            return await _unitOfWork.MaintenanceProcesses.FindStatus(machId, mainId, ScheduleId, selecteddate);
        }

        public async Task UpdateStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {
            await _unitOfWork.MaintenanceProcesses.UpdateStatus(machId,mainId, ScheduleId, selecteddate);
        }
    }    
}

