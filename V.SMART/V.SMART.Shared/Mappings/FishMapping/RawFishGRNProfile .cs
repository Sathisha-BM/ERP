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
    public class RawFishGRNProfile : Profile
    {
        public RawFishGRNProfile()
        {
            CreateMap<RawFishGRN, RawFishGRNVM>()
            .ForMember(
                    dest => dest.VendorCategoryCode,
                    opt => opt.MapFrom(src => src.VendorCategoryCode)
                
                    )
                .ForMember(
                    dest => dest.SupplierCategory,
                    opt => opt.MapFrom(src =>
                        src.Vendorcategory != null
                            ? src.Vendorcategory.VendorCategoryName
                            : string.Empty)
                )
                .ForMember(
                    dest => dest.SupplierName,
                    opt => opt.MapFrom(src =>
                        src.Vendor != null
                            ? src.Vendor.VendorName
                            : string.Empty)
                )
                .ForMember(
                    dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        src.Vendor != null
                            ? src.Vendor.VendorAddress
                            : string.Empty)
                );



            CreateMap<RawFishGRNVM, RawFishGRN>()
             .ForMember(
                    dest => dest.Vendor,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.Vendorcategory,
                    opt => opt.Ignore()
                );
               
        }
    }
}
