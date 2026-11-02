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
    public class ReBaggingMixingFishMealProfile : Profile
    {

        public ReBaggingMixingFishMealProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<ReBaggingMixingFishMeal, ProductionReBaggingLotVM>()
             .ForMember(
                    dest => dest.ProductionReBaggingLotSubVM,
                    opt => opt.MapFrom(src =>
                        src.ReBaggingMixingFishMealSubs));





            // ===================== VM -> Entity =====================
            CreateMap<ProductionReBaggingLotVM, ReBaggingMixingFishMeal>()
                .ForMember(
                    dest => dest.ReBaggingMixingFishMealId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.ReBaggingMixingFishMealSubs,
                    opt => opt.MapFrom(src =>
                        src.ProductionReBaggingLotSubVM));




        }

    }
}
