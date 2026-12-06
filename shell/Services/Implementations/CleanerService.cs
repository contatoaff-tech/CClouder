using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class CleanerService : ICleanerService
    {
        private readonly List<Category> _categories;

        public CleanerService()
        {
            _categories = BuildDefaultCategories();
        }

        public async Task<(List<Category> categories, ulong totalSize, int totalCount)> ScanCategoriesAsync(
            List<string> selectedCategoryIds,
            Action<object>? onProgress = null,
            CancellationToken ct = default)
        {
            var cats = _categories.Where(c => selectedCategoryIds.Contains(c.id)).ToList();
            int total = Math.Max(cats.Count, 1);
            ulong totalSize = 0;
            int totalCount = 0;
            var scanned = new List<Category>();

            for (int i = 0; i < cats.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var cat = cats[i];
                onProgress?.Invoke(new { current_category = cat.name, progress = (double)i / total, found_size = totalSize, found_count = totalCount });

                foreach (var item in cat.items)
                {
                    ct.ThrowIfCancellationRequested();
                    var (size, count) = await ScanItem(item, ct);
                    item.size = size;
                    item.count = count;
                    totalSize += (ulong)size;
                    totalCount += count;
                }
                scanned.Add(cat);
            }

            onProgress?.Invoke(new { current_category = "", progress = 1.0, found_size = totalSize, found_count = totalCount });
            return (scanned, totalSize, totalCount);
        }

        public async Task<(ulong freedBytes, int freedCount, List<string> errors)> CleanSelectedAsync(
            List<Item> items,
            DateTime? cutoff = null,
            CancellationToken ct = default)
        {
            ulong freed = 0;
            int count = 0;
            var errors = new List<string>();

            foreach (var item in items)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var (f, c) = await CleanItem(item, cutoff, ct);
                    freed += (ulong)f;
                    count += c;
                }
                catch (Exception ex)
                {
                    errors.Add($"{item.name}: {ex.Message}");
                }
            }
            return (freed, count, errors);
        }

        public List<Category> BuildDefaultCategories()
        {
            return new List<Category>
            {
                new Category("system", "Sistema", "Arquivos temporários, logs, relatórios de erro", true,
                    new List<Item>
                    {
                        Item("temp", "Arquivos Temporários", "%TEMP%", true),
                        Item("tmp", "Pasta TMP", "%TMP%", true),
                        Item("prefetch", "Prefetch", "%WINDIR%\\Prefetch"),
                        Item("recent", "Documentos Recentes", "%APPDATA%\\Microsoft\\Windows\\Recent"),
                        Item("memory_dumps", "Memory Dumps", "%WINDIR%\\Minidump", false),
                        Item("chkdsk", "Fragmentos Chkdsk", "%WINDIR%\\*.chk", false),
                        Item("windows_logs", "Logs do Windows", "%WINDIR%\\Logs"),
                        Item("error_reports", "Relatórios de Erro", "%LOCALAPPDATA%\\Microsoft\\Windows\\WER")
                    }),
                new Category("browser", "Navegadores", "Cache, cookies, histórico, sessões", true,
                    new List<Item>
                    {
                        Item("edge_cache", "Edge Cache", "%LOCALAPPDATA%\\Microsoft\\Edge\\User Data\\Default\\Cache"),
                        Item("edge_cookies", "Edge Cookies", "%LOCALAPPDATA%\\Microsoft\\Edge\\User Data\\Default\\Network", false),
                        Item("chrome_cache", "Chrome Cache", "%LOCALAPPDATA%\\Google\\Chrome\\User Data\\Default\\Cache"),
                        Item("chrome_cookies", "Chrome Cookies", "%LOCALAPPDATA%\\Google\\Chrome\\User Data\\Default\\Network", false),
                        Item("firefox_cache", "Firefox Cache (algum cache)", "%APPDATA%\\Mozilla\\Firefox\\Profiles"),
                        Item("brave_cache", "Brave Cache", "%LOCALAPPDATA%\\BraveSoftware\\Brave-Browser\\User Data\\Default\\Cache"),
                        Item("opera_cache", "Opera Cache", "%APPDATA%\\Opera Software\\Opera Stable\\Cache"),
                        Item("spotify_cache", "Spotify Cache", "%APPDATA%\\Spotify\\Storage"),
                        Item("discord_cache", "Discord Cache", "%APPDATA%\\discord\\Cache"),
                        Item("vs_code_cache", "VS Code Cache", "%APPDATA%\\Code\\Cache"),
                        Item("teams_cache", "Teams Cache", "%APPDATA%\\Microsoft\\Teams\\Cache"),
                        Item("adobe_cache", "Adobe Cache", "%APPDATA%\\Adobe\\Common\\Media Cache"),
                        Item("nvidia_cache", "NVIDIA Cache", "%TEMP%\\NVIDIA")
                    }),
                new Category("apps", "Aplicativos", "Caches de apps comuns", true,
                    new List<Item>
                    {
                        Item("spotify_cache", "Spotify Cache", "%APPDATA%\\Spotify\\Storage"),
                        Item("discord_cache", "Discord Cache", "%APPDATA%\\discord\\Cache"),
                        Item("vs_code_cache", "VS Code Cache", "%APPDATA%\\Code\\Cache"),
                        Item("steam_cache", "Steam Cache", "%PROGRAMFILES(X86)%\\Steam\\appcache"),
                        Item("teams_cache", "Teams Cache", "%APPDATA%\\Microsoft\\Teams\\Cache"),
                        Item("adobe_cache", "Adobe Cache", "%APPDATA%\\Adobe\\Common\\Media Cache"),
                        Item("nvidia_cache", "NVIDIA Cache", "%TEMP%\\NVIDIA")
                    }),
                new Category("advanced", "Avançado", "Itens que exigem cuidado", false,
                    new List<Item>
                    {
                        Item("old_prefetch", "Prefetch Antigo (>30 dias)", "%WINDIR%\\Prefetch", false),
                        Item("windows_update", "Windows Update Cleanup", "%WINDIR%\\SoftwareDistribution\\Download", false),
                        Item("thumbnails", "Thumbnails", "%LOCALAPPDATA%\\Microsoft\\Windows\\Explorer", false),
                        Item("icon_cache", "Icon Cache", "%LOCALAPPDATA%\\Microsoft\\Windows\\Explorer\\iconcache.db", false),
                        Item("dns_cache", "DNS Cache (flushdns)", "flushdns", false),
                    }),
                new Category("registry", "Registro", "Chaves órfãs, extensões de arquivo, MRUs, DLLs compartilhadas, etc.", false,
                    new List<Item>
                    {
                        Item("reg_uninstall", "Desinstaladores Órfãos", "HKLM Uninstall", true, true),
                        Item("reg_shared", "DLLs Compartilhadas", "HKLM SharedDLLs", true, true),
                        Item("reg_com", "COM/ActiveX", "HKCR CLSID", true, true),
                        Item("reg_file_ext", "Extensões de Arquivo", "HKCR Extensions", true, true),
                        Item("reg_mru", "Listas MRU", "HKCU RunMRU", false, true),
                        Item("reg_fonts", "Fontes", "HKLM Fonts", true, true),
                        Item("reg_help", "App Paths", "HKLM App Paths", true, true),
                    })
            };
        }

        public Item? ResolveCleanItem(string id)
        { return _categories.SelectMany(c => c.items).FirstOrDefault(i => i.id.Equals(id, StringComparison.OrdinalIgnoreCase)); }

        private async Task<(long size, int count)> ScanItem(Item item, CancellationToken ct)
        {
            if (item.id == "firefox_cache") return await ScanFirefoxCache(ct);
            if (item.id == "dns_cache") return (0, 0);

            var path = ExpandEnv(item.path);
            if (path.Contains("*")) return await ScanPattern(path, ct);

            if (File.Exists(path)) { var fi = new FileInfo(path); return (fi.Length, 1); }
            if (Directory.Exists(path)) return await ScanDirectory(path, ct);
            return (0, 0);
        }

        private async Task<(long freed, int count)> CleanItem(Item item, DateTime? cutoff, CancellationToken ct)
        {
            if (item.id == "firefox_cache") return await CleanFirefoxCache(cutoff, ct);
            if (item.id == "dns_cache") { FlushDns(); return (0, 1); }

            var path = ExpandEnv(item.path);
            if (path.Contains("*")) return await CleanPattern(path, cutoff, ct);

            if (File.Exists(path)) { var len = new FileInfo(path).Length; File.Delete(path); return (len, 1); }
            if (Directory.Exists(path)) return await CleanDirectory(path, cutoff, ct);
            return (0, 0);
        }

        private string ExpandEnv(string p)
        {
            var win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            var pairs = new (string k, string v)[]
            {
                ("%TEMP%", Environment.GetEnvironmentVariable("TEMP") ?? ""),
                ("%TMP%", Environment.GetEnvironmentVariable("TMP") ?? ""),
                ("%LOCALAPPDATA%", Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)),
                ("%APPDATA%", Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)),
                ("%WINDIR%", win),
                ("%PROGRAMFILES(X86)%", Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)),
                ("%SYSTEMROOT%", win),
                ("%USERPROFILE%", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)),
            };
            foreach (var (k, v) in pairs) if (!string.IsNullOrEmpty(v)) p = p.Replace(k, v);
            return p;
        }

        private Task<(long, int)> ScanFirefoxCache(CancellationToken ct) => Task.FromResult((0L, 0));
        private Task<(long, int)> CleanFirefoxCache(DateTime? cutoff, CancellationToken ct) => Task.FromResult((0L, 0));
        private Task<(long, int)> ScanPattern(string path, CancellationToken ct) => Task.FromResult((0L, 0));
        private Task<(long, int)> CleanPattern(string path, DateTime? cutoff, CancellationToken ct) => Task.FromResult((0L, 0));
        private Task<(long, int)> ScanDirectory(string path, CancellationToken ct) => Task.FromResult((0L, 0));
        private Task<(long, int)> CleanDirectory(string path, DateTime? cutoff, CancellationToken ct) => Task.FromResult((0L, 0));
        private void CleanWalk(string dir, DateTime? cutoff, ref long freed, ref int count) { }
        private void FlushDns() { }
    }
}