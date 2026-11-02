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
    public class RawFishGRNAllocationSubProfile : Profile
    {
        public RawFishGRNAllocationSubProfile()
        {



            CreateMap<RawFishGRNAllocationSub, RawFishGRNAllocationSubVM>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty));




            // ===================== VM -> Entity =====================

            CreateMap<RawFishGRNAllocationSubVM, RawFishGRNAllocationSub>()
                            .ForMember(dest => dest.Item, opt => opt.Ignore())
                             .ForMember(dest => dest.RawFishGRNAllocation,
                                        opt => opt.Ignore());


        }
}
}
