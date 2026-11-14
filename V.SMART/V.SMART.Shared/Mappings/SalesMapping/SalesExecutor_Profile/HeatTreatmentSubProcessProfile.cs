using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.Sales_Executor;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.Sales_ExecutorVM;

namespace V.SMART.Shared.Mappings.SalesMapping.SalesExecutor_Profile
{
	public class HeatTreatmentSubProcessProfile : Profile
	{
		public HeatTreatmentSubProcessProfile()
		{
			// Entity → ViewModel
			CreateMap<HeatTreatmentSubProcess, HeatTreatmentSubProcessVM>();

			// ViewModel → Entity
			CreateMap<HeatTreatmentSubProcessVM, HeatTreatmentSubProcess>();
			  
		}

	}
}
