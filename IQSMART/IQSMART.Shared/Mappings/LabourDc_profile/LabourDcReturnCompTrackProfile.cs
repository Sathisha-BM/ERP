using AutoMapper;
using IQSMART.Shared.Data.SalesAndLabour.LabourDC;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.LabourDc_VM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.LabourDc_profile
{
    public class LabourDcReturnCompTrackProfile:Profile
    {
        public LabourDcReturnCompTrackProfile()
        {
            // VM → Entity
            CreateMap<LabourDcReturnCompTrackVM, LabourDcReturnCompTrack>()
                .ForMember(dest => dest.LabourDcOutgoingSub, opt => opt.Ignore())
                .ForMember(dest => dest.LabourSCNSub, opt => opt.Ignore())
                .ForMember(dest => dest.LabourGRNSub, opt => opt.Ignore())
                .ForMember(dest => dest.MfgPoSub, opt => opt.Ignore())
                .ForMember(dest => dest.InComingItem, opt => opt.Ignore())
                .ForMember(dest => dest.OutgoingItem, opt => opt.Ignore());
                

            // Entity → VM
            CreateMap<LabourDcReturnCompTrack, LabourDcReturnCompTrackVM>()
                .ForMember(dest => dest.SCNNo, opt => opt.MapFrom(src => src.LabourSCNSub != null ? src.LabourSCNSub.LabourSCN.SCNNo : null))
                .ForMember(dest => dest.GRNNo, opt => opt.MapFrom(src => src.LabourGRNSub != null ? src.LabourGRNSub.LabourGRN.GRNNo : null))
                .ForMember(dest => dest.PoNo, opt => opt.MapFrom(src => src.MfgPoSub != null ? src.MfgPoSub.MfgPo.PONo : null));
        }
    }
}
