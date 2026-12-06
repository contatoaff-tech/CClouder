using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CClouder.Services.Interfaces
{
    public interface IProcessService
    {
        Task<List<object>> GetProcessesAsync(CancellationToken ct = default);
        Task KillProcessAsync(int pid, CancellationToken ct = default);
    }
}