using AutoMapper;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.HumanResourceViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping
{
    public class StaffChildMapping : Profile
    {
        public StaffChildMapping()
        {
            // Education
            CreateMap<StaffEducation, StaffEducationVM>().ReverseMap();

            // Emergency
            CreateMap<StaffEmergency, StaffEmergencyVM>().ReverseMap();

            CreateMap<StaffFamilyDetails, StaffFamilyVM>().ReverseMap();
        }
    }
}
