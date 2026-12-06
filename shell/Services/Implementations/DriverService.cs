using System.Collections.Generic;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class DriverService : IDriverService
    {
        public async Task<List<object>> GetDriversAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            var list = new List<object>();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Name, DriverVersion, ProviderName, InfName FROM Win32_PnPSignedDriver");
                foreach (ManagementObject obj in searcher.Get())
                {
                    ct.ThrowIfCancellationRequested();
                    list.Add(new
                    {
                        name = obj["Name"]?.ToString() ?? "",
                        version = obj["DriverVersion"]?.ToString() ?? "",
                        provider = obj["ProviderName"]?.ToString() ?? "",
                        inf = obj["InfName"]?.ToString() ?? ""
                    });
                }
            }
            catch { }
            return list;
        }
    }
}