using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.SalesAndLabour.Fesibility;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel;

namespace V.SMART.Shared.Mappings.SalesMapping.EnquiryFeasibilityMap
{
    public class FeasibilitystadyMasterMapping: Profile
    {
        public FeasibilitystadyMasterMapping()
        {
            // Entity -> VM
            CreateMap<FeasibilityStudyMaster, FeasibilityStadyMasterVM>();

            // VM -> Entity
            CreateMap<FeasibilityStadyMasterVM, FeasibilityStudyMaster>();
        }
    }
}
