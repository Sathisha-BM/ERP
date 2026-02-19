using AutoMapper;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels.MasterViewModel.InventoryViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.InventoryMasterProfile
{
    internal class StoreMapping : Profile
    {
        public StoreMapping()
        {
            // Entity -> VM
            CreateMap<Store, StoreVM>();

            // VM -> Entity
            CreateMap<StoreVM, Store>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Condition(src => src.CreatedDate != null))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(_ => DateTime.Now));
        }
    }
}
