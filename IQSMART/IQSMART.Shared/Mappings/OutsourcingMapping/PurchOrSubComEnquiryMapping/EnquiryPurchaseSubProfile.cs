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
    public class EnquiryPurchaseSubProfile : Profile
    {
        public EnquiryPurchaseSubProfile()
        {
            // ---------------------- Entity -> VM ----------------------
            CreateMap<EnquiryPurchaseSub, EnquiryPurchaseSubVM>()
                .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.ItemId))
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : null))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : null))
                .ForMember(dest => dest.HsnCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.HSNCode : null))
                .ForMember(dest => dest.UOM, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : null))
                .ForMember(dest => dest.SelectedItem, opt => opt.Ignore()) // optional, set via UI if needed
                .ForMember(dest => dest.ProjectNo, opt => opt.MapFrom(src => src.CostCenter != null ? src.CostCenter.CostCenterName : null))
                .ForMember(dest => dest.IsEditable, opt => opt.Ignore());   // UI flag

            // ---------------------- VM -> Entity ----------------------
            CreateMap<EnquiryPurchaseSubVM, EnquiryPurchaseSub>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())         // navigation property, avoid EF insert
                .ForMember(dest => dest.EnquiryPurchase, opt => opt.Ignore()) // navigation property
                .ForMember(dest => dest.CostCenter, opt => opt.Ignore());  // navigation property
        }
    }
}
