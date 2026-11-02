using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishInspectionViewModel;

namespace V.SMART.Shared.Mappings.FishMapping.RawFishInspectionMapping
{
    public class RawfishInspectionProfile : Profile
    {
        public RawfishInspectionProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<RawFishInspection, RawFishInspectioVm>()

                .ForMember(dest => dest.VendorCategoryCode, opt => opt.MapFrom(src => src.Vendor != null ? (src.Vendor.Category != null ? src.Vendor.Category.VendorCategoryCode : 0) : 0))

                .ForMember(dest => dest.Vendorname, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : string.Empty))

                .ForMember(dest => dest.VendorAddress, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : string.Empty))

                .ForMember(dest => dest.GRNNo, opt => opt.MapFrom(src => src.RefRawFishGRN != null ? (src.RefRawFishGRN.RawFishGRN != null ? src.RefRawFishGRN.RawFishGRN.GRNNo : string.Empty) : string.Empty))

                .ForMember(dest => dest.VehicleNo, opt => opt.MapFrom(src => src.RefRawFishGRN != null ? (src.RefRawFishGRN.RawFishGRN != null ? src.RefRawFishGRN.RawFishGRN.VehicleNo : string.Empty) : string.Empty))

                .ForMember(dest => dest.LotNo, opt => opt.MapFrom(src => src.RefRawFishGRN != null ?  src.RefRawFishGRN.LotNo : string.Empty))

                .ForMember(dest => dest.LotDate,opt => opt.MapFrom(src => src.RefRawFishGRN != null ? src.RefRawFishGRN.LotDate : DateTime.MinValue))

                .ForMember(dest => dest.RawInspectionsubs, opt => opt.MapFrom(src => src.RawInspectionsubs));

            // ===================== VM -> Entity =====================
            CreateMap<RawFishInspectioVm, RawFishInspection>().ForMember(dest => dest.Vendor,opt => opt.Ignore()).ForMember( dest => dest.RefRawFishGRN,opt => opt.Ignore());
        }
    }
}
