using AutoMapper;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.ProductionMappingProfile.ProductionIssueAssyMap
{
    public class ProductionIssueAssyTrackMapping : Profile
    {
        public ProductionIssueAssyTrackMapping()
        {
            // VM → Entity
            CreateMap<ProductionIssueAssyTrackVM, ProductionIssueAssyTrack>()
                .ForMember(dest => dest.ProductionIssueAssy, opt => opt.Ignore())
                .ForMember(dest => dest.ProductionIssueAssySub, opt => opt.Ignore())
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.JobOrder, opt => opt.Ignore());

            // Entity → VM
            CreateMap<ProductionIssueAssyTrack, ProductionIssueAssyTrackVM>()
                .ForMember(dest => dest.RefJobNo, opt => opt.MapFrom(src => src.JobOrder != null ? src.JobOrder.JobNo : null));
        }
    }
}
