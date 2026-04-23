using IQSMART.Shared.Data.OutSourcing.Debit_Note;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Repository.IRepository;

namespace IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IDebitNote_Repository
{
    public interface IDebitNoteRepository: IRepository<DebitNote>
    {
        Task<string> GetLastDebitNoAsync(string suffix);
    }
}
