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
    public class RiskAnalysisReportMap : Profile
    {
        public RiskAnalysisReportMap()
        {
            // Entity -> VM
            CreateMap<RiskAnalysisReport, RiskAnalysisReporVM>()
                .ForMember(dest => dest.CustName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty))
                
                .ForMember(dest => dest.RiskAnalysisReporSubVM, opt => opt.MapFrom(src => src.RiskAnalysisReportSub));

            // VM -> Entity
            CreateMap<RiskAnalysisReporVM, RiskAnalysisReport>()
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.RiskAnalysisReportSub, opt => opt.Ignore()); // handled manually
        }
    }
}
