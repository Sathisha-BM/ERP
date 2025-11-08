using AutoMapper;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Pages.ProductionModule_pages;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.ProductionViewModel.ProductionIssueWOAssyVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.ProductionMappingProfile.ProductionIssueAssyMap
{
    public class ProductionIssAssyTrackMapping : Profile
    {
        public ProductionIssAssyTrackMapping()
        {
            // ===================== Entity -> VM =====================
            CreateMap<ProductionIssueAssy, ProductionIssueAssyVM>()
                .ForMember(dest => dest.StoreIssName, opt => opt.MapFrom(src => src.StoreIssue != null ? src.StoreIssue.StoreName : string.Empty))
             
                // Child Collection
                .ForMember(dest => dest.ProductionIssueAssySubVMs, opt => opt.MapFrom(src => src.ProductionIssueAssySubs))
                .ForMember(dest => dest.ProductionIssueAssyTrackVMs, opt => opt.MapFrom(src => src.ProductionIssueAssyTracks));

            // ===================== VM -> Entity =====================
            CreateMap<ProductionIssueAssyVM, ProductionIssueAssy>()
                .ForMember(dest => dest.StoreIssue, opt => opt.Ignore())

                .ForMember(dest => dest.ProductionIssueAssySubs, opt => opt.Ignore())
                .ForMember(dest => dest.ProductionIssueAssyTracks, opt => opt.Ignore());
                

        }
    }
}
