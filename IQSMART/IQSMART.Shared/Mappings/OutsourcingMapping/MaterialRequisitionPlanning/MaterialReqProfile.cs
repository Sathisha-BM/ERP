using AutoMapper;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.MaterialRequisitionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.OutsourcingMapping.MaterialRequisitionPlanning
{
    public class MaterialReqProfile : Profile
    {
        public MaterialReqProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<MaterialReq, MaterialReqVM>()
                // Customer
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : string.Empty))

                // Store
                .ForMember(dest => dest.StoreName, opt => opt.MapFrom(src => src.Store != null ? src.Store.StoreName : string.Empty))

                // Sub Items (Child Collection)
                .ForMember(dest => dest.MaterialReqSubVMs, opt => opt.MapFrom(src => src.MaterialReqSubs));

            // ===================== VM -> Entity =====================
            CreateMap<MaterialReqVM, MaterialReq>()
                // Ignore navigation properties (we map only foreign keys)
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.Store, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialReqSubs, opt => opt.Ignore());
        }
    }
}
