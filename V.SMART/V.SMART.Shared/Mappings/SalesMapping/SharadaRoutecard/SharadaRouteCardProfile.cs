using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.SharadaRouteCard;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.SharadaRouteCardVM;

namespace V.SMART.Shared.Mappings.SalesMapping.SharadaRoutecard
{
    public class SharadaRouteCardProfile : Profile
    {

        public SharadaRouteCardProfile()
        {
            // ============== Entity → ViewModel Mapping ==============
            CreateMap<SharadaRouteCard, SharadaRouteCardVM>()
                // Vendor Details
                .ForMember(dest => dest.CustName,opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty))
        
                // Child Collection
                .ForMember(dest => dest.SharadaRouteCardSubs, opt => opt.MapFrom(src => src.SharadaRouteCardSubs));

            // ============== ViewModel → Entity Mapping ==============
            CreateMap<SharadaRouteCardVM, SharadaRouteCard>()
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.SharadaRouteCardSubs, opt => opt.Ignore());
        }
    }
}
