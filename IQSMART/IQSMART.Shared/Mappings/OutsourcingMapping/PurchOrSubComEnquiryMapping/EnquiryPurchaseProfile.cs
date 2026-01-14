using AutoMapper;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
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
               // Child Lists
               .ForMember(dest => dest.EnquiryPurchaseSubVMs,
                   opt => opt.MapFrom(src => src.EnquiryPurchaseSub))
               .ForMember(dest => dest.EnquiryPurchaseVendorAssignVMs,
                   opt => opt.MapFrom(src => src.EnquiryPurchaseVendorAssigns));

            // ------------------------------------------------------------
            // VIEWMODEL → ENTITY
            // ------------------------------------------------------------
            CreateMap<EnquiryPurchaseVM, EnquiryPurchase>()
                .ForMember(dest => dest.EnquiryPurchaseSub, opt => opt.Ignore())
                .ForMember(dest => dest.EnquiryPurchaseVendorAssigns, opt => opt.Ignore());
        }
    }
}
