using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.Mappings.FishMapping
{
    public class RawFishGRNAllocationProfile : Profile
    {
        public RawFishGRNAllocationProfile()
        {
            // ===================== Entity -> VM =====================
            CreateMap<RawFishGRNAllocation, RawFishGRNAllocationVM>()

                .ForMember(dest => dest.SupplierCategory, opt => opt.MapFrom(src => src.Vendorcategory != null ? src.Vendorcategory.VendorCategoryName : string.Empty))

                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : string.Empty))

                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : string.Empty))

                .ForMember(dest => dest.GRNNo, opt => opt.MapFrom(src => src.RawFishGRN != null ? src.RawFishGRN.GRNNo : string.Empty))

               .ForMember(dest => dest.VehicleNo, opt => opt.MapFrom(src => src.RawFishGRN != null ? src.RawFishGRN.VehicleNo : string.Empty))

               .ForMember(dest => dest.RawFishGRNAllocationSubVM, opt => opt.MapFrom(src => src.RawFishGRNAllocationSub));
       


            // ===================== VM -> Entity =====================
            CreateMap<RawFishGRNAllocationVM, RawFishGRNAllocation>()
                .ForMember(
                    dest => dest.Vendor,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.Vendorcategory,
                    opt => opt.Ignore()
                )
                 .ForMember(
                    dest => dest.RawFishGRN,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.RawFishGRNAllocationSub,
                    opt => opt.Ignore()
                );


          
        }

    }
}
