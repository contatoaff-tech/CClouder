using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CClouder;

namespace CClouder.Services.Interfaces
{
    public interface IUninstallService
    {
        Task<List<InstalledProgram>> GetInstalledProgramsAsync(CancellationToken ct = default);
        Task UninstallProgramAsync(string name, CancellationToken ct = default);
    }
}