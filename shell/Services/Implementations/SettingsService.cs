using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class SettingsService : ISettingsService
    {
        private readonly string _settingsPath;

        public SettingsService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "CClouder");
            Directory.CreateDirectory(dir);
            _settingsPath = Path.Combine(dir, "settings.json");
        }

        public async Task<Dictionary<string, object>> GetSettingsAsync(CancellationToken ct = default)
        {
            await Task.Yield();
            if (!File.Exists(_settingsPath)) return new();
            try
            {
                var json = await File.ReadAllTextAsync(_settingsPath, ct);
                return JsonSerializer.Deserialize<Dictionary<string, object>>(json) ?? new();
            }
            catch { return new(); }
        }

        public async Task SaveSettingsAsync(Dictionary<string, object> settings, CancellationToken ct = default)
        {
            await Task.Yield();
            try
            {
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_settingsPath, json, ct);
            }
            catch { }
        }
    }
}