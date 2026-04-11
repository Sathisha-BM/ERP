using AutoMapper;
using IQSMART.Shared.Data.Inventory_Stock_.InterStoreTransfer;
using IQSMART.Shared.Data.Inventory_Stock_.MaterialIssueNote;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.ViewModels.InventoryViewModel.MaterialIssueNoteVM;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using IQSMART.Shared.ViewModels.InventoryViewModel.StoreInterTransferViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.Inventory_Stock.StoreInterTransProfile
{
    public class StoreInterTransferSubProfile : Profile
    {
        public StoreInterTransferSubProfile()
        {
            // ===================== Entity → ViewModel =====================
            CreateMap<StoreInterTransSub, StoreInterTransSubVM>()
            .ForMember(dest => dest.SelectedItemVMs, opt => opt.Ignore())
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : ""))
            .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : ""))
            .ForMember(dest => dest.UOM, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : ""));

            CreateMap<StoreInterTransSubVM, StoreInterTransSub>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.StoreInterTrans, opt => opt.Ignore());
        }
    }
}
