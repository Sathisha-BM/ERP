using AutoMapper;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.InventoryMasterProfile
{
    public class TermsAndConditionsMapping : Profile
    {
        public TermsAndConditionsMapping()
        {
            // Entity -> VM
            CreateMap<TermsAndConditions, TermsAndConditionsVM>();

            // VM -> Entity
            CreateMap<TermsAndConditionsVM, TermsAndConditions>();
        }
    }
}
