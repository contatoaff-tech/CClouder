using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class ProcessService : IProcessService
    {
        public async Task<List<object>> GetProcessesAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            return Process.GetProcesses()
                .Select(p => new { name = p.ProcessName, id = p.Id, memory = p.WorkingSet64 })
                .Cast<object>()
                .ToList();
        }

        public async Task KillProcessAsync(int pid, CancellationToken ct = default)
        {
            await Task.Yield();
            try { Process.GetProcessById(pid).Kill(); } catch { }
        }
    }
}