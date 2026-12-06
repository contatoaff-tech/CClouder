using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class RegistryService : IRegistryService
    {
        public async Task<(ulong size, int count)> ScanRegistryAsync(
            Action<object>? onProgress = null,
            CancellationToken ct = default)
        {
            await Task.Yield();
            var (s, c) = CountRegistryItems();
            return ((ulong)s, c);
        }

        public async Task<(ulong freedBytes, int freedCount, List<string> errors)> CleanRegistryAsync(
            List<Item> items,
            CancellationToken ct = default)
        {
            await Task.Yield();
            var (freed, count) = CleanRegistryItems();
            return ((ulong)freed, count, new List<string>());
        }

        public (ulong size, int count) CountRegistryItems()
        {
            ulong size = 0; int count = 0;
            try { size += (ulong)CleanSharedDlls(); } catch { }
            try { size += (ulong)CleanUninstall(); } catch { }
            try { size += (ulong)CleanClsid(); } catch { }
            try { size += (ulong)CleanExtensions(); } catch { }
            try { size += (ulong)CleanRunMru(); } catch { }
            try { size += (ulong)CleanFonts(); } catch { }
            try { size += (ulong)CleanHelp(); } catch { }
            return (size, count);
        }

        public (ulong freedBytes, int freedCount) CleanRegistryItems()
        {
            ulong freed = 0; int count = 0;
            freed += (ulong)CleanSharedDlls(); count++;
            freed += (ulong)CleanUninstall(); count++;
            freed += (ulong)CleanClsid(); count++;
            freed += (ulong)CleanExtensions(); count++;
            freed += (ulong)CleanRunMru(); count++;
            freed += (ulong)CleanFonts(); count++;
            freed += (ulong)CleanHelp(); count++;
            return (freed, count);
        }

        public void BackupAndCleanSharedDlls() { CleanSharedDlls(); }
        public void BackupAndCleanUninstall() { CleanUninstall(); }
        public void BackupAndCleanCom() { CleanClsid(); }
        public void BackupAndCleanFileExt() { CleanExtensions(); }
        public void BackupAndCleanRunMru() { CleanRunMru(); }
        public void BackupAndCleanFonts() { CleanFonts(); }
        public void BackupAndCleanHelp() { CleanHelp(); }

        private int CleanSharedDlls() { return 0; }
        private int CleanUninstall() { return 0; }
        private int CleanClsid() { return 0; }
        private int CleanExtensions() { return 0; }
        private int CleanRunMru() { return 0; }
        private int CleanFonts() { return 0; }
        private int CleanHelp() { return 0; }
    }
}