using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Data.SalesAndLabour.Sales_Executor
{
    public class HeatTreatmentSubProcess
    {
        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public int POId { get; set; }
        public string MaterialGrade { get; set; } = "";
        public string WONO { get; set; } = "";

        public string Condition { get; set; } = "";
        public string Temperature { get; set; } = "";
        public string SoakTime { get; set; } = "";
        public string CoolingMedium { get; set; } = "";
        public string RequiredHardness { get; set; } = "";


        public string? specialRequirment { get; set; } = "";
        public string? ChemicalTest { get; set; } = "";
        public string? MechanicalTest { get; set; } = "";
        public string? UtTest { get; set; } = "";

        public string? StabdardRef { get; set; } = "";

        public int HeatId { get; set; }

    }
}
