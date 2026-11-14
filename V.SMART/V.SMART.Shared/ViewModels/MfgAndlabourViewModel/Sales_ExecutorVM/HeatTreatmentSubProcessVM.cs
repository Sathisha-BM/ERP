using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.MfgAndlabourViewModel.Sales_ExecutorVM
{
	public class HeatTreatmentSubProcessVM
	{
		public int Id { get; set; }

		// Main Route Card Details
		public int CustomerId { get; set; } 
		public int POId { get; set; } 
		public string MaterialGrade { get; set; } = "";
		public string WONO { get; set; } = "";

		// Sub Process Details
		public string Condition { get; set; } = "";
		public string Temperature { get; set; } = "";
		public string SoakTime { get; set; } = "";
		public string CoolingMedium { get; set; } = "";
		public string RequiredHardness { get; set; } = "";
		public string specialRequirment { get; set; } = "";

		public string? ChemicalTest { get; set; } = "";
		public string? MechanicalTest { get; set; } = "";
		public string? UtTest { get; set; } = "";

	}
}
