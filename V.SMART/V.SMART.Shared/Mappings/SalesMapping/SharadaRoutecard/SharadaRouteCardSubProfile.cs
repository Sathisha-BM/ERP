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
    public class SharadaRouteCardSubProfile : Profile
    {
        public SharadaRouteCardSubProfile()
        {
            // ============== Entity → ViewModel Mapping ==============
            CreateMap<SharadaRouteCardSub, SharadaRouteCardSubVM>()

                .ForMember(dest => dest.RefLabScnNo, opt => opt.MapFrom(src => src.LabourSCNSub.LabourSCN != null ? src.LabourSCNSub.LabourSCN.SCNNo : string.Empty))

                .ForMember(dest => dest.RefLabScnDate, opt => opt.MapFrom(src => src.LabourSCNSub.LabourSCN != null ? (DateTime?)src.LabourSCNSub.LabourSCN.SCNDate : null))

              .ForMember(dest => dest.RefGRNo,
                    opt => opt.MapFrom(src =>
                        src.LabourSCNSub != null &&
                        src.LabourSCNSub.LabourGRNSub != null &&
                        src.LabourSCNSub.LabourGRNSub.LabourGRN != null
                            ? src.LabourSCNSub.LabourGRNSub.LabourGRN.GRNNo
                              + src.LabourSCNSub.LabourGRNSub.LabourGRN.Suffix
                            : string.Empty))


              .ForMember(dest => dest.RefDcNo,opt => opt.MapFrom(src =>
                        src.LabourSCNSub != null && 
                        src.LabourSCNSub.LabourGRNSub != null && src.LabourSCNSub.LabourGRNSub.LabourGRN != null ? src.LabourSCNSub.LabourGRNSub.LabourGRN.RefDcNo : string.Empty))




                // Vendor Details
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : string.Empty))
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.Specification, opt => opt.MapFrom(src => src.Item != null ? src.Item.Specification : string.Empty))
                .ForMember(dest => dest.MeasureUnit, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : string.Empty))
                .ForMember(dest => dest.HSNCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.HSNCode : string.Empty));


            // ============== ViewModel → Entity Mapping ==============
            CreateMap<SharadaRouteCardSubVM, SharadaRouteCardSub>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.LabourSCNSub, opt => opt.Ignore());
        }
    }
}
