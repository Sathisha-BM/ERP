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
    public class LeaveTypeMapping : Profile
    {
        public LeaveTypeMapping()
        {
            // Entity -> VM
            CreateMap<LeaveType, LeaveTypeVM> ();

            // VM -> Entity
            CreateMap<LeaveTypeVM, LeaveType>();
        }
    }
}
