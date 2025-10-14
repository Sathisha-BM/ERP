using AutoMapper;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchOrSubConEnquiryVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.OutsourcingMapping.PurchOrSubComEnquiryMapping
{
    public class EnquiryPurchaseProfile : Profile
    {
        public EnquiryPurchaseProfile()
        {
            CreateMap<EnquiryPurchase, EnquiryPurchaseVM>()
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : null))
            .ForMember(dest => dest.VendorAddress, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : null))
            .ForMember(dest => dest.VendorPhoneNo, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : null))
            .ForMember(dest => dest.VendorGSTNO, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : null))
            .ForMember(dest => dest.NoOfItems, opt => opt.MapFrom(src => src.EnquiryPurchaseSub.Count))
            .ForMember(dest => dest.EnquiryPurchaseSubVMs, opt => opt.MapFrom(src => src.EnquiryPurchaseSub));

            CreateMap<EnquiryPurchaseSub, EnquiryPurchaseSubVM>();

            // ---------------------- VM -> Entity ----------------------
            CreateMap<EnquiryPurchaseVM, EnquiryPurchase>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore()) // ignore navigation property
                .ForMember(dest => dest.EnquiryPurchaseSub, opt => opt.MapFrom(src => src.EnquiryPurchaseSubVMs));

            CreateMap<EnquiryPurchaseSubVM, EnquiryPurchaseSub>();
        }
    }
}
