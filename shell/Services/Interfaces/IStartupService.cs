using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CClouder;

namespace CClouder.Services.Interfaces
{
    public interface IStartupService
    {
        Task<List<StartupItem>> GetStartupItemsAsync(CancellationToken ct = default);
        Task ToggleStartupItemAsync(string path, bool enable, CancellationToken ct = default);
    }
}