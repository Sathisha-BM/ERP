using AutoMapper;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.GeneralMasterProfile
{
    public class CustomerIndirectMapping : Profile
    {
        public CustomerIndirectMapping()
        {
            // Entity -> VM
            CreateMap<CustomerIndirect, CustomerIndirectVM>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty));

            // VM -> Entity
            CreateMap<CustomerIndirectVM, CustomerIndirect>()
                .ForMember(dest => dest.Customer, opt => opt.Ignore());
        }
    }
}
