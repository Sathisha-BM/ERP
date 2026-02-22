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
    public class GroupingMapping : Profile
    {
        public GroupingMapping()
        {
            // Entity -> VM
            CreateMap<Grouping, GroupingVM>();

            // VM -> Entity
            CreateMap<GroupingVM, Grouping>()
                .ForMember(dest => dest.GroupingSubs, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Condition(src => src.CreatedDate != null))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(_ => DateTime.Now));
        }
    }
}
