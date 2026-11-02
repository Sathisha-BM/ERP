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
    public class UnitTankMappingProfile : Profile
    {
        public UnitTankMappingProfile()
        {
            // Entity -> VM
            CreateMap<UnitAndTankLink, UnitAndTankLinkVM>();

            // VM -> Entity
            CreateMap<UnitAndTankLinkVM, UnitAndTankLink>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Condition(src => src.CreatedDate != null))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(_ => DateTime.Now));
        }
    }
}
