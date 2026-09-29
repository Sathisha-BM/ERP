using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.ViewModels.ProductionViewModel.ProductionLogViewModel
{
	public  class MachineStatusVM
	{
		public string MachineName { get; set; } = "";

		public string FromHrs { get; set; } = "";

		public string ToHrs { get; set; } = "";

		public string RouteCardNo { get; set; } = "";
		public string Suffix { get; set; } = "";

		public string Operator { get; set; } = "";

		//pooja
		public bool IsStarted { get; set; }

        //Shankar
        public string LogNo { get; set; } = "";
        public DateTime LogDate { get; set; }

    }
}
