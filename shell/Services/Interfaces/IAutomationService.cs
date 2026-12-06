using System.Threading;
using System.Threading.Tasks;

namespace CClouder.Services.Interfaces
{
    public interface IAutomationService
    {
        Task OpenUrlAsync(string url, CancellationToken ct = default);
        Task OpenFolderAsync(string path, CancellationToken ct = default);
        Task FlushDnsAsync(CancellationToken ct = default);
        Task RestartAsAdminAsync(CancellationToken ct = default);
        Task OpenPathAsync(string path, CancellationToken ct = default);
    }
}