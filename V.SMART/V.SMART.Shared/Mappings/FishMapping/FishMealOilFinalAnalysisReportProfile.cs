using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.Mappings.FishMapping
{
    public class FishMealOilFinalAnalysisReportProfile : Profile
    {

        public FishMealOilFinalAnalysisReportProfile()
        {
            // Entity -> VM
            CreateMap<FishMealOilFinalAnalysisReport, FishMealOilFinalAnalysisReportVM>();

            // VM -> Entity
            CreateMap<FishMealOilFinalAnalysisReportVM, FishMealOilFinalAnalysisReport>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Condition(src => src.CreatedDate != null))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(_ => DateTime.Now));
        }
    }
}
