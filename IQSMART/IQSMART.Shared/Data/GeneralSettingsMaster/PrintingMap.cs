using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.GeneralSettingsMaster
{
    public class PrintingMap
    {
        [Key]
        public int Id { get; set; }
        public int SlNo { get; set; }
        public string? TemplateName { get; set; }
        public string? ReportName { get; set; }
        public int? ScreenCode { get; set; }
        public string? ScreenName { get; set; }
        public bool? IsDefault { get; set; } = false;

        [ForeignKey(nameof(ScreenCode))]
        public virtual Screens? screens { get; set; }
    }
}
