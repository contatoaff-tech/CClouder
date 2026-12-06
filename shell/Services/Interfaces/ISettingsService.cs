using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CClouder.Services.Interfaces
{
    public interface ISettingsService
    {
        Task<Dictionary<string, object>> GetSettingsAsync(CancellationToken ct = default);
        Task SaveSettingsAsync(Dictionary<string, object> settings, CancellationToken ct = default);
    }
}