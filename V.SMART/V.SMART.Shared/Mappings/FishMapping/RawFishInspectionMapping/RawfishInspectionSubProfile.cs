using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel;

namespace V.SMART.Shared.Mappings.FishMapping.RawFishInspectionMapping
{
    public class RawfishInspectionSubProfile : Profile
    {
        public RawfishInspectionSubProfile() 
        {


            CreateMap<RawFishInspectionSub, RawFishInspectioSubVm>()
                .ForMember(dest => dest.Itemcode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty));



            // ===================== VM -> Entity =====================

            CreateMap<RawFishInspectioSubVm, RawFishInspectionSub>().ForMember(dest => dest.Item, opt => opt.Ignore()).ForMember(dest => dest.RawFishInspection,opt => opt.Ignore());

        }
    }
}
