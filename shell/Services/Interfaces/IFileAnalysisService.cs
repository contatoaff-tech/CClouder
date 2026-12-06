using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CClouder.Services.Interfaces
{
    public interface IFileAnalysisService
    {
        Task<(string path, ulong totalSize, List<(string name, string path, ulong size, int fileCount)> folders)> AnalyzeDiskAsync(
            string path,
            CancellationToken ct = default);
    }
}