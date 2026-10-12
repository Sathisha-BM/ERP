using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.RiskAnalysisReport;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.RiskAnalysisReportViewModel;

namespace V.SMART.Shared.Mappings.SalesMapping.RiskAnalysisMap
{
    public class RiskAnalysisReportSubMap : Profile
    {
        public RiskAnalysisReportSubMap()
        {
            // Entity -> VM
            CreateMap<RiskAnalysisReportSub, RiskAnalysisReporSubVM>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty))

                .ForMember(dest => dest.PoId, opt => opt.MapFrom(src => src.MfgPoSub != null ? (int?)src.MfgPoSub.PoId : null))
                .ForMember(dest => dest.PoNo, opt => opt.MapFrom(src => src.MfgPoSub != null && src.MfgPoSub.MfgPo != null ? src.MfgPoSub.MfgPo.PONo : string.Empty))
                .ForMember(dest => dest.Suffix, opt => opt.MapFrom(src => src.MfgPoSub != null && src.MfgPoSub.MfgPo != null ? src.MfgPoSub.MfgPo.Suffix : string.Empty))
                .ForMember(dest => dest.PoDate, opt => opt.MapFrom(src => src.MfgPoSub != null && src.MfgPoSub.MfgPo != null ? (DateTime?)src.MfgPoSub.MfgPo.PODate : null));

                //.ForMember(dest => dest.EnquiryId, opt => opt.MapFrom(src => src.EnquirySalesSub != null ? (int?)src.EnquirySalesSub.EnquiryId : null))
                //.ForMember(dest => dest.EnquiryNo, opt => opt.MapFrom(src => src.EnquirySalesSub != null && src.EnquirySalesSub.EnquirySales != null ? src.EnquirySalesSub.EnquirySales.EnquiryNo : string.Empty))
                //.ForMember(dest => dest.Suffix, opt => opt.MapFrom(src => src.EnquirySalesSub != null && src.EnquirySalesSub.EnquirySales != null ? src.EnquirySalesSub.EnquirySales.Suffix : string.Empty))
                //.ForMember(dest => dest.EnquiryDate, opt => opt.MapFrom(src => src.EnquirySalesSub != null && src.EnquirySalesSub.EnquirySales != null ? (DateTime?)src.EnquirySalesSub.EnquirySales.EnquiryDate : null));



            // VM -> Entity
            CreateMap<RiskAnalysisReporSubVM, RiskAnalysisReportSub>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.MfgPoSub, opt => opt.Ignore());

               //.ForMember(dest => dest.EnquirySalesSub, opt => opt.Ignore())
        }
    }
}
