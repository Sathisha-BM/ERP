using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Inventory_module;
using V.SMART.Shared.ViewModels.MasterViewModel.InventoryViewModel;

namespace V.SMART.Shared.Mappings.MasterMapping.InventoryMasterProfile
{
    public class ProcessFlowMultiMachineProfile : Profile
    {
        public ProcessFlowMultiMachineProfile()
        {
            // =====================================================
            // Entity -> VM
            // =====================================================

            CreateMap<ProcessFlowMultiMachine, ProcessFlowMultiMachineVM>()

                // Comp
                .ForMember(dest => dest.CompId,
                    opt => opt.MapFrom(src => src.CompId))

                // Process Flow Chart
                .ForMember(dest => dest.ProcessFlowChartSubId,
                    opt => opt.MapFrom(src => src.ProcessFlowChartSubId))

                // Process ID
                .ForMember(dest => dest.ProcId,
                    opt => opt.MapFrom(src => src.ProcId))

                // Process Name
                .ForMember(dest => dest.ProcessName,
                    opt => opt.MapFrom(src =>
                        src.Process != null
                            ? src.Process.ProcessName
                            : string.Empty))

                // IMPORTANT:
                // Entity MachineId -> VM MachId
                .ForMember(dest => dest.MachId,
                    opt => opt.MapFrom(src => src.MachineId))

                // Machine Name
                .ForMember(dest => dest.MachineName,
                    opt => opt.MapFrom(src =>
                        src.Machine != null
                            ? src.Machine.MachineName
                            : string.Empty))

                // Other fields
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Id))


                .ForMember(dest => dest.Program,
                    opt => opt.MapFrom(src => src.Program))

                .ForMember(dest => dest.CycleTime,
                    opt => opt.MapFrom(src => src.CycleTime))

                .ForMember(dest => dest.SettingTime,
                    opt => opt.MapFrom(src => src.SettingTime))

                .ForMember(dest => dest.UnitPrice,
                    opt => opt.MapFrom(src => src.UnitPrice))

                .ForMember(dest => dest.Remarks,
                    opt => opt.MapFrom(src => src.Remarks))

                .ForMember(dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.IsActive));


            // =====================================================
            // VM -> Entity
            // =====================================================

            CreateMap<ProcessFlowMultiMachineVM, ProcessFlowMultiMachine>()

                // IMPORTANT:
                // VM MachId -> Entity MachineId
                .ForMember(dest => dest.MachineId,
                    opt => opt.MapFrom(src => src.MachId))

                // Process
                .ForMember(dest => dest.Process,
                    opt => opt.Ignore())

                // Machine
                .ForMember(dest => dest.Machine,
                    opt => opt.Ignore());
        }

    }
}
