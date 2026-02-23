using AutoMapper;
using IQSMART.Shared.Data.SalesAndLabour.ContractReview;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.GeneralMasterProfile
{
    public class ContractReviewMasterMapping : Profile
    {
        public ContractReviewMasterMapping()
        {
            // Entity -> VM
            CreateMap<ContractReviewMaster, ContractReviewMasterVM>();

            // VM -> Entity
            CreateMap<ContractReviewMasterVM, ContractReviewMaster>();
        }
    }
}
