using AutoMapper;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.AdminViewmodel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.AdminProfile
{
    public class UserAuthorityMapping : Profile
    {
        public UserAuthorityMapping()
        {
            // Entity -> VM
            CreateMap<UserAuthority, UserAuthorityVM>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty));


            // VM -> Entity
            CreateMap<UserAuthorityVM, UserAuthority>()
                .ForMember(dest => dest.User, opt => opt.Ignore());
        }
    }
}
