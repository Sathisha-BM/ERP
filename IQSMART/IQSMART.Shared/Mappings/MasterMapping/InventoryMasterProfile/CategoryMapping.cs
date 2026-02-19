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
    internal class CategoryMapping: Profile
    {
        public CategoryMapping()
        {
            // Entity -> VM
            CreateMap<Category, CategoryVM>();

            // VM -> Entity
            CreateMap<CategoryVM, Category>()
                .ForMember(dest => dest.Items, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Condition(src => src.CreatedDate != null))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(_ => DateTime.Now));
        }
    }
}
