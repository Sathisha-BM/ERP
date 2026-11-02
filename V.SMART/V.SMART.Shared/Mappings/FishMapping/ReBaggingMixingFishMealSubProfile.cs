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
    public class ReBaggingMixingFishMealSubProfile : Profile
    {
        public ReBaggingMixingFishMealSubProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<ReBaggingMixingFishMealSub, ProductionReBaggingLotSubVM>();






            // ===================== VM -> Entity =====================
            CreateMap<ProductionReBaggingLotSubVM, ReBaggingMixingFishMealSub>()
             .ForMember(
                    dest => dest.ReBaggingMixingFishMealSubId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.ReBaggingMixingFishMeal,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.RawFishGRNAllocationSub,
                    opt => opt.Ignore());




        }
    }
}
