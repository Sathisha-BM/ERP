using AutoMapper;
using V.SMART.Shared.Data.Inspection.FinalInspection;
using V.SMART.Shared.Data.Inspection.IncomingInspection;
using V.SMART.Shared.ViewModels.InspectionViewModel.IncomingInspectionVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Mappings.InspectionMap.IncomingInspetionMap
{
    public class IncomingInspectionMap:Profile
    {
        public IncomingInspectionMap()
        {
            //====================== Entity->VM =====================
            CreateMap<IncomingInspection, IncomingInspectionVM>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : String.Empty))
                .ForMember(dest => dest.ItemUOM, opt => opt.MapFrom(src => src.Item != null ? src.Item.MeasureUnit : String.Empty))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemName : String.Empty))
                .ForMember(dest => dest.processName, opt => opt.MapFrom(src => src.process != null ? src.process.ProcessName : String.Empty))

            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src =>
                        src.DcType != null &&
                        src.DcType.Equals("Labour", StringComparison.OrdinalIgnoreCase)
                            ? (src.LabourGRNSub != null &&
                               src.LabourGRNSub.LabourGRN != null &&
                               src.LabourGRNSub.LabourGRN.Customer != null
                                    ? src.LabourGRNSub.LabourGRN.Customer.CustName
                                    : string.Empty)

                        : src.DcType != null &&
                          src.DcType.Equals("SubContract", StringComparison.OrdinalIgnoreCase)
                            ? (src.SubConGRNSub != null &&
                               src.SubConGRNSub.SubConGRNs != null &&
                               src.SubConGRNSub.SubConGRNs.vendor != null
                                    ? src.SubConGRNSub.SubConGRNs.vendor.VendorName
                                    : string.Empty)

                        : src.DcType != null &&
                          src.DcType.Equals("Purchase", StringComparison.OrdinalIgnoreCase)
                            ? (src.PurchaseGRNSub != null &&
                               src.PurchaseGRNSub.PurchaseGRN != null &&
                               src.PurchaseGRNSub.PurchaseGRN.Vendor != null
                                    ? src.PurchaseGRNSub.PurchaseGRN.Vendor.VendorName
                                    : string.Empty)

                        : src.DcType != null &&
                          src.DcType.Equals("Production_Assy", StringComparison.OrdinalIgnoreCase)
                            ? (src.ProductionReturnSub != null &&
                               src.ProductionReturnSub.ProductionReturnAssy != null
                                    ? src.ProductionReturnSub.ProductionReturnAssy.ReturnBy
                                    : string.Empty)

                        : src.DcType != null &&
                          src.DcType.Equals("Production_Comp", StringComparison.OrdinalIgnoreCase)
                            ? (src.ProductionReturnCompSub != null &&
                               src.ProductionReturnCompSub.ProductionReturnComp != null &&
                               src.ProductionReturnCompSub.ProductionReturnComp.Customer != null
                                    ? src.ProductionReturnCompSub.ProductionReturnComp.Customer.CustName
                                    : string.Empty)

                       : src.DcType != null &&
                              src.DcType.Equals("Production_Log", StringComparison.OrdinalIgnoreCase)
                                ? (src.ProductionLog != null &&
                                   src.ProductionLog.Customer != null
                                        ? src.ProductionLog.Customer.CustName
                                        : string.Empty)

                        : string.Empty));

            //====================== VM -> Entity =====================
            CreateMap<IncomingInspectionVM, IncomingInspection>()
                .ForMember(dest => dest.Item, opt => opt.Ignore())
                .ForMember(dest => dest.process, opt => opt.Ignore());

        }
    }
}
