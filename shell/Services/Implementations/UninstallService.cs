using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class UninstallService : IUninstallService
    {
        public async Task<List<InstalledProgram>> GetInstalledProgramsAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            var result = new List<InstalledProgram>();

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
                        if (string.IsNullOrWhiteSpace(disp) || disp == "MRUList") continue;
                        var ver = sk.GetValue("DisplayVersion") as string ?? "";
                        var pub = sk.GetValue("Publisher") as string ?? "";
                        var date = sk.GetValue("InstallDate") as string ?? "";
                        var size = sk.GetValue("EstimatedSize") as string ?? "";
                        var uninst = sk.GetValue("UninstallString") as string ?? "";
                        if (string.IsNullOrWhiteSpace(uninst)) continue;
                        result.Add(new InstalledProgram { name = disp, version = ver, publisher = pub, install_date = date, size = size, uninstall_string = uninst });
                    }
                    catch { }
                }
            }
            return result.DistinctBy(x => x.name).ToList();
        }

        public async Task UninstallProgramAsync(string name, CancellationToken ct = default)
        {
            await Task.Yield();
        }

        private RegistryKey? SafeOpen(RegistryKey hive, string path)
        {
            try { return hive.OpenSubKey(path); } catch { return null; }
        }
    }
}