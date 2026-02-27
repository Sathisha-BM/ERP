using AutoMapper;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.HumanResourceViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.HumanResourceMasterProfile
{
    public class ShiftAllocationMapping : Profile
    {

        public ShiftAllocationMapping()
        {
            // ===============================
            // Entity -> ViewModel
            // ===============================
            CreateMap<ShiftAllocation, ShiftAllocationVM>();

            // ===============================
            // ViewModel -> Entity
            // ===============================
            CreateMap<ShiftAllocationVM, ShiftAllocation>();
                   
        }
        

    }
}
