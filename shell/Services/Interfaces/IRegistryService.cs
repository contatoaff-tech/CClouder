using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CClouder;

namespace CClouder.Services.Interfaces
{
    public interface IRegistryService
    {
        Task<(ulong size, int count)> ScanRegistryAsync(
            Action<object>? onProgress = null,
            CancellationToken ct = default);

        Task<(ulong freedBytes, int freedCount, List<string> errors)> CleanRegistryAsync(
            List<Item> items,
            CancellationToken ct = default);

        (ulong size, int count) CountRegistryItems();
        (ulong freedBytes, int freedCount) CleanRegistryItems();
        void BackupAndCleanSharedDlls();
        void BackupAndCleanUninstall();
        void BackupAndCleanCom();
        void BackupAndCleanFileExt();
        void BackupAndCleanRunMru();
        void BackupAndCleanFonts();
        void BackupAndCleanHelp();
    }
}