using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class AutomationService : IAutomationService
    {
        public async Task OpenUrlAsync(string url, CancellationToken ct = default)
        {
            await Task.Yield();
            try
            {
                var uri = new Uri(url);
                if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                    Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch { }
        }

        public async Task OpenFolderAsync(string path, CancellationToken ct = default)
        {
            await Task.Yield();
            try { Process.Start(new ProcessStartInfo("explorer.exe", path) { UseShellExecute = true }); } catch { }
        }

        public async Task FlushDnsAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            try { Process.Start(new ProcessStartInfo("ipconfig", "/flushdns") { CreateNoWindow = true, UseShellExecute = false })?.WaitForExit(5000); } catch { }
        }

        public async Task RestartAsAdminAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            var exe = Environment.ProcessPath;
            if (!exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, Verb = "runas" });
            }
            catch { }
        }

        public async Task OpenPathAsync(string path, CancellationToken ct = default)
        {
            await Task.Yield();
            try
            {
                var expanded = Environment.ExpandEnvironmentVariables(path);
                if (Directory.Exists(expanded)) Process.Start(new ProcessStartInfo("explorer.exe", expanded) { UseShellExecute = true });
                else if (File.Exists(expanded)) Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{expanded}\"") { UseShellExecute = true });
            }
            catch { }
        }
    }
}