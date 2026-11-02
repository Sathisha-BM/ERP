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
    public class PurchaseRawFishInvoiceProfile : Profile
    {
        public PurchaseRawFishInvoiceProfile()
        {
            CreateMap<PurchaseRowFishInvoice, PurchaseRowFishInvoiceVM>()


               .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorName : string.Empty))

               .ForMember(dest => dest.VendorAddress,opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.VendorAddress : string.Empty))

               .ForMember(dest => dest.SupplierCategory, opt => opt.MapFrom(src => src.Vendor != null ?( src.Vendor.Category!=null ? src.Vendor.Category.VendorCategoryName:string.Empty) : string.Empty))

               .ForMember(dest => dest.VendorGstNo,
                   opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.GSTNo : string.Empty))
               .ForMember(dest => dest.VendorContactNo,
                   opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.ContactNo : string.Empty))

                //.ForMember(dest => dest.VehicleNo, opt => opt.MapFrom(src => src.PurchaseRowFishInvoice.row != null ? src..VehicleNo : string.Empty))


               // Consignee / Shipping
               .ForMember(dest => dest.ShippingName, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.AltVendorName : string.Empty))
               .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src => src.Consinee != null ?
                   string.Join(" ", new[] { src.Consinee.AltVendorAddr1, src.Consinee.AltVendorAddr2 }.Where(a => !string.IsNullOrEmpty(a)))
                   : string.Empty))
               .ForMember(dest => dest.ShippingGstin, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.GSTNo : string.Empty))
               .ForMember(dest => dest.ShippingContactNo, opt => opt.MapFrom(src => src.Consinee != null ? src.Consinee.ContactNo : string.Empty))

                .ForMember(dest => dest.CurrName,
                   opt => opt.MapFrom(src => src.Currency != null ? src.Currency.CurrName : string.Empty))

                .ForMember(dest => dest.Symbol,
                   opt => opt.MapFrom(src => src.Currency != null ? src.Currency.Symbol : string.Empty))

               .ForMember(dest => dest.PurchaseRowFishInvoiceSubVMS, opt => opt.MapFrom(src => src.PurchaseRowFishInvoiceSubs));


            // ============== ViewModel → Entity Mapping ==============
            CreateMap<PurchaseRowFishInvoiceVM, PurchaseRowFishInvoice>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore())
                .ForMember(d => d.InvId, o => o.Ignore())
                .ForMember(dest => dest.PurchaseRowFishInvoiceSubs, opt => opt.Ignore());
        }
    }
}
