using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MaintenanceViewModel.MaintenanceScheduleVM
{
    public class MaintenanceScheduleVM
    {
        public int ScheduleId { get; set; }
        public int MachineId { get; set; }
      
        public int MainId { get; set; }

        public String Description { get; set; }

        public string DayMonthYear { get; set; }

        public string DocNo { get; set; }

        public int RevisionNo { get; set; }

        public DateTime RevDate { get; set; }

        public DateTime CreatedDate { get; set; } 
        public DateTime ModifiedDate { get; set; } 
        public string CreatedBy { get; set; } 
        public string ModifiedBy { get; set; } 
    }
}
