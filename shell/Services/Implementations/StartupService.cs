using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class StartupService : IStartupService
    {
        public async Task<List<StartupItem>> GetStartupItemsAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            var result = new List<StartupItem>();

            var bases = new (RegistryKey hive, string path)[]
            {
                (Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
                (Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"),
                (Registry.CurrentUser, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
            };

            foreach (var (hive, path) in bases)
            {
                ct.ThrowIfCancellationRequested();
                using var key = SafeOpen(hive, path);
                if (key == null) continue;
                foreach (var sub in key.GetSubKeyNames())
                {
                    ct.ThrowIfCancellationRequested();
                    using var sk = SafeOpen(key, sub);
                    if (sk == null) continue;
                    try
                    {
                        var disp = sk.GetValue("DisplayName") as string;
                        if (string.IsNullOrWhiteSpace(disp)) continue;
                        var uninst = sk.GetValue("UninstallString") as string ?? "";
                        result.Add(new StartupItem { name = disp, path = uninst, enabled = true, location = path });
                    }
                    catch { }
                }
            }
            return result.DistinctBy(x => x.name).ToList();
        }

        public async Task ToggleStartupItemAsync(string path, bool enable, CancellationToken ct = default)
        {
            await Task.Yield();
        }

        private RegistryKey? SafeOpen(RegistryKey hive, string path)
        {
            try { return hive.OpenSubKey(path); } catch { return null; }
        }
        private RegistryKey? SafeOpen(RegistryKey baseKey, string subKey)
        {
            try { return baseKey.OpenSubKey(subKey); } catch { return null; }
        }
    }
}