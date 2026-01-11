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
           // Single Vendor (Header vendor for Purch/Enquiry)
           .ForMember(dest => dest.VendorName,
               opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : null))
           .ForMember(dest => dest.VendorAddress,
               opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : null))
           .ForMember(dest => dest.VendorPhoneNo,
               opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : null))
           .ForMember(dest => dest.VendorGSTNO,
               opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : null))

           // Child Lists
           .ForMember(dest => dest.EnquiryPurchaseSubVMs,
               opt => opt.MapFrom(src => src.EnquiryPurchaseSub))
           .ForMember(dest => dest.EnquiryVendors,
               opt => opt.MapFrom(src => src.EnquiryPurchaseVendor))
           .ForMember(dest => dest.EnquiryVendorSubs,
               opt => opt.MapFrom(src => src.EnquiryPurchaseVendorSubs));

            CreateMap<EnquiryPurchaseVendor, EnquiryPurchaseVendorVM>()
                .ForMember(dest => dest.VendorName,
                    opt => opt.MapFrom(src => src.Vendor.VendorName))
                .ForMember(dest => dest.VendorCode,
                    opt => opt.MapFrom(src => src.Vendor.VendorCode))
                .ForMember(dest => dest.VendorPhoneNo,
                    opt => opt.MapFrom(src => src.Vendor.ContactNo));

            CreateMap<EnquiryPurchaseSub, EnquiryPurchaseSubVM>();

            CreateMap<EnquiryPurchaseVendorSub, EnquiryPurchaseVendorSubVM>();

            // ------------------------------------------------------------
            // VIEWMODEL → ENTITY
            // ------------------------------------------------------------

            CreateMap<EnquiryPurchaseVM, EnquiryPurchase>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore()) // MUST IGNORE, EF loads vendor by VendorCode
                .ForMember(dest => dest.EnquiryPurchaseSub,
                    opt => opt.MapFrom(src => src.EnquiryPurchaseSubVMs))
                .ForMember(dest => dest.EnquiryPurchaseVendor,
                    opt => opt.MapFrom(src => src.EnquiryVendors))
                .ForMember(dest => dest.EnquiryPurchaseVendorSubs,
                    opt => opt.MapFrom(src => src.EnquiryVendorSubs));

            CreateMap<EnquiryPurchaseVendorVM, EnquiryPurchaseVendor>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore()); // EF attaches Vendor via VendorCode

            CreateMap<EnquiryPurchaseSubVM, EnquiryPurchaseSub>();

            CreateMap<EnquiryPurchaseVendorSubVM, EnquiryPurchaseVendorSub>();
            ////////
            //  CreateMap<EnquiryPurchase, EnquiryPurchaseVM>()
            //// Single-vendor fields
            //.ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : null))
            //.ForMember(dest => dest.VendorAddress, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : null))
            //.ForMember(dest => dest.VendorPhoneNo, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : null))
            //.ForMember(dest => dest.VendorGSTNO, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : null))
            //// Sub-items and vendors
            //.ForMember(dest => dest.EnquiryPurchaseSubVMs, opt => opt.MapFrom(src => src.EnquiryPurchaseSub))
            //.ForMember(dest => dest.EnquiryVendors, opt => opt.MapFrom(src => src.EnquiryPurchaseVendor))
            //.ForMember(dest => dest.EnquiryVendorSubs, opt => opt.MapFrom(src => src.EnquiryPurchaseVendorSubs));

            //  CreateMap<EnquiryPurchaseVendor, EnquiryPurchaseVendorVM>()
            //      .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor.VendorName))
            //      .ForMember(dest => dest.VendorCode, opt => opt.MapFrom(src => src.Vendor.VendorCode))
            //      .ForMember(dest => dest.VendorPhoneNo, opt => opt.MapFrom(src => src.Vendor.ContactNo));

            //  CreateMap<EnquiryPurchaseSub, EnquiryPurchaseSubVM>();

            //  // VM ➜ ENTITY
            //  CreateMap<EnquiryPurchaseVM, EnquiryPurchase>()
            //      .ForMember(dest => dest.Vendor, opt => opt.Ignore())
            //      .ForMember(dest => dest.EnquiryPurchaseSub, opt => opt.MapFrom(src => src.EnquiryPurchaseSubVMs))
            //      .ForMember(dest => dest.EnquiryPurchaseVendor, opt => opt.MapFrom(src => src.EnquiryVendors));

            //  CreateMap<EnquiryPurchaseVendorVM, EnquiryPurchaseVendor>();
            //  CreateMap<EnquiryPurchaseSubVM, EnquiryPurchaseSub>();
            //  CreateMap<EnquiryPurchaseVendorSubVM, EnquiryPurchaseVendorSub>();
            ////
            //CreateMap<EnquiryPurchase, EnquiryPurchaseVM>()
            //.ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : null))
            //.ForMember(dest => dest.VendorAddress, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : null))
            //.ForMember(dest => dest.VendorPhoneNo, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : null))
            //.ForMember(dest => dest.VendorGSTNO, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : null))
            //.ForMember(dest => dest.NoOfItems, opt => opt.MapFrom(src => src.EnquiryPurchaseSub.Count))
            //.ForMember(dest => dest.EnquiryPurchaseSubVMs, opt => opt.MapFrom(src => src.EnquiryPurchaseSub));

            //CreateMap<EnquiryPurchaseSub, EnquiryPurchaseSubVM>();

            //// ---------------------- VM -> Entity ----------------------
            //CreateMap<EnquiryPurchaseVM, EnquiryPurchase>()
            //    .ForMember(dest => dest.Vendor, opt => opt.Ignore()) // ignore navigation property
            //    .ForMember(dest => dest.EnquiryPurchaseSub, opt => opt.MapFrom(src => src.EnquiryPurchaseSubVMs));

            //CreateMap<EnquiryPurchaseSubVM, EnquiryPurchaseSub>();
        }
    }
}
