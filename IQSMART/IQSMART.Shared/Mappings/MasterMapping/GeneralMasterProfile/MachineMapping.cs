using AutoMapper;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.GeneralMasterProfile
{
    public class MachineMapping : Profile
    {
        public MachineMapping()
        {
            // Entity -> VM
            CreateMap<Machine, MachineVM>();

            // VM -> Entity
            CreateMap<MachineVM, Machine>();
        }
    }
}
