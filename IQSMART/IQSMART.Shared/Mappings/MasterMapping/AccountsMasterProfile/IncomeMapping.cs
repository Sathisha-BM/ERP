using AutoMapper;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Mappings.MasterMapping.AccountsMasterProfile
{
    public class IncomeMapping : Profile
    {
        public IncomeMapping()
        {
            // Entity -> VM
            CreateMap<Income, IncomeVM>();

            // VM -> Entity
            CreateMap<IncomeVM, Income>();
        }
    }
}
