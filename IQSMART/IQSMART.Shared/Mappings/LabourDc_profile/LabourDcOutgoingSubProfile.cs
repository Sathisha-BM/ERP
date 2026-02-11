using AutoMapper;
using IQSMART.Shared.Data.SalesAndLabour.LabourDC;
using IQSMART.Shared.Data.SalesAndLabour.LabourGRN;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.LabourDc_VM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.LabourGRN_VM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.LabourDc_profile
{
    public class LabourDcOutgoingSubProfile:Profile
    {
        public LabourDcOutgoingSubProfile()
        {

            // ===================== Entity -> VM =====================

            CreateMap<LabourDcOutgoingSub, LabourDcOutgoingSubVM>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty))
                .ForMember(dest => dest.HSNCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.HSNCode : string.Empty))
                .ForMember(dest => dest.MeasureUnit, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : string.Empty))
                .ForMember(dest => dest.Specification, opt => opt.MapFrom(src => src.Item != null ? src.Item.Specification : string.Empty))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Item != null ? src.Item.Category.CategoryName : string.Empty))
                .ForMember(dest => dest.CategoryCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.Category.CategoryCode : 0))


            // PO
            .ForMember(d => d.PoId, o => o.MapFrom(s => s.MfgPoSub!.MfgPo!.PoId))
            .ForMember(d => d.RefPoSubId, o => o.MapFrom(s => s.MfgPoSub!.PoSubId))
            .ForMember(d => d.RefPoNo, o => o.MapFrom(s => s.MfgPoSub!.MfgPo!.PONo ?? string.Empty))
            .ForMember(d => d.RefPoDate, o => o.MapFrom(s => s.MfgPoSub!.MfgPo!.PODate))
            .ForMember(d => d.PoBalQty, o => o.MapFrom(s => s.MfgPoSub!.BalQty))

            // SCN
            .ForMember(d => d.RefSCNNo, o => o.MapFrom(s => s.LabourSCNSub!.LabourSCN!.SCNNo))
            .ForMember(d => d.RefSCNDate, o => o.MapFrom(s => s.LabourSCNSub!.LabourSCN!.SCNDate))

            // GRN (DIRECT – correct)
            .ForMember(d => d.RefGRNNo,
                o => o.MapFrom(s => s.LabourGRNSub!.LabourGRN!.GRNNo + s.LabourGRNSub!.LabourGRN!.Suffix))
            .ForMember(d => d.RefGRNDate, o => o.MapFrom(s => s.LabourGRNSub!.LabourGRN!.GRNDate))
            .ForMember(d => d.RefDcNo, o => o.MapFrom(s => s.LabourGRNSub!.LabourGRN!.RefDcNo))
            .ForMember(d => d.RefDcDate, o => o.MapFrom(s => s.LabourGRNSub!.LabourGRN!.RefDcDate))

            // Cost Center
            .ForMember(d => d.ProjectNo, o => o.MapFrom(s => s.CostCenter!.ProjectNo))



                .ForMember(dest => dest.ProjectNo, opt => opt.MapFrom(src => src.CostCenter != null ? src.CostCenter.ProjectNo : string.Empty));


            // ===================== VM -> Entity =====================

            //CreateMap<LabourDcOutgoingSubVM, LabourDcOutgoingSub>()
            //                .ForMember(dest => dest.Item, opt => opt.Ignore())
            //                .ForMember(dest => dest.CostCenter, opt => opt.Ignore())
            //                .ForMember(dest => dest.MfgPoSub, opt => opt.Ignore())
            //                .ForMember(dest => dest.LabourGRNSub, opt => opt.Ignore())
            //                .ForMember(dest => dest.LabourSCNSub, opt => opt.Ignore())
            //                .ForMember(dest => dest.LabourDcOutgoing, opt => opt.Ignore());
            CreateMap<LabourDcOutgoingSubVM, LabourDcOutgoingSub>()
                        .ForMember(d => d.Item, o => o.Ignore())
                        .ForMember(d => d.CostCenter, o => o.Ignore())
                        .ForMember(d => d.MfgPoSub, o => o.Ignore())
                        .ForMember(d => d.LabourGRNSub, o => o.Ignore())
                        .ForMember(d => d.LabourSCNSub, o => o.Ignore())
                        .ForMember(d => d.LabourDcOutgoing, o => o.Ignore());


        }
    }
}
