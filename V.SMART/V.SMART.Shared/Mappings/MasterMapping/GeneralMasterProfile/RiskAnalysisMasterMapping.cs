using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General_Module;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.Mappings.MasterMapping.GeneralMasterProfile
{
    public class RiskAnalysisMasterMapping : Profile
    {
        public RiskAnalysisMasterMapping()
        {
            // Entity -> VM
            CreateMap<RiskAnalysisMaster, RiskAnalysisMasterVM>();

            // VM -> Entity
            CreateMap<RiskAnalysisMasterVM, RiskAnalysisMaster>();
        }
    }
}
