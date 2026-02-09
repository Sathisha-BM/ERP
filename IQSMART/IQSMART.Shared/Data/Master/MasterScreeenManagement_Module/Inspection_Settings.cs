using IQSMART.Shared.Data.Inspection.FinalInspection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.MasterScreeenManagement_Module
{
    public class InspectionSettings
    {
            [Key]
            public int id{ get; set; }
            public string? settingname { get; set; }
            public int SamplesPerSheet { get; set; }
    }
}
