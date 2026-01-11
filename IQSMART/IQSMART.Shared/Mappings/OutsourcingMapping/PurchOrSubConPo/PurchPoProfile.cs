using AutoMapper;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Data.OutSourcing.PurchasePo;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchPoVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.OutsourcingMapping.PurchOrSubConPo
{
    public class PurchPoProfile : Profile
    {
        public PurchPoProfile()
        {
            CreateMap<PurchPo, PurchPoVM>()
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : null))
            .ForMember(dest => dest.VendorAddress, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : null))
            .ForMember(dest => dest.VendorPhoneNo, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : null))
            .ForMember(dest => dest.VendorGSTNO, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : null))
            .ForMember(dest => dest.NoOfItems, opt => opt.MapFrom(src => src.PurchPoSubs.Count))
            .ForMember(dest => dest.PurchPoSubVMs, opt => opt.MapFrom(src => src.PurchPoSubs));

            CreateMap<PurchPoSub, PurchPoSubVM>();

            // ---------------------- VM -> Entity ----------------------
            CreateMap<PurchPoVM, PurchPo>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore()) // ignore navigation property
                .ForMember(dest => dest.PurchPoSubs, opt => opt.MapFrom(src => src.PurchPoSubVMs));

            CreateMap<PurchPoSubVM, PurchPoSub>();

            // ---------------------- Clone for revision ----------------------
            CreateMap<PurchPo, PurchPo>()
                .ForMember(dest => dest.PoId, opt => opt.Ignore())        // reset primary key
                .ForMember(dest => dest.PurchPoSubs, opt => opt.MapFrom(src => src.PurchPoSubs));

            CreateMap<PurchPoSub, PurchPoSub>()
                .ForMember(dest => dest.PoSubId, opt => opt.Ignore())
                .ForMember(dest => dest.PoId, opt => opt.Ignore());
        }
    }
}
