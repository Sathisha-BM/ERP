using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Services.LockingInfo
{
    public class DbContextLock: IDbContextLock, IDisposable
    {
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public Task WaitAsync()
        {
            return _semaphore.WaitAsync();
        }

        public void Release()
        {
            _semaphore.Release();
        }

        public void Dispose()
        {
            _semaphore.Dispose();
        }
    }
}
