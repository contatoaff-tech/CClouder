using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services;
using CClouder.Services.Interfaces;
using CClouder.Services.Implementations;

namespace CClouder
{
    public static partial class Backend
    {
        public static CancellationTokenSource? ScanCts;

        public const string SharedDllsPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\SharedDlls";
        public const string UninstallPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
        public const string Uninstall32Path = @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall";
        public const string FontsPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts";
        public const string AppPathsPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths";
        public const string RunMruPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\RunMRU";
        public const string StorePath = @"Software\CClouder\StartupDisabled";
        public const string BackupDirName = "CClouderBackups";

        public static readonly RecordStruct RegBase(RegistryKey Hive, string Label, string Path);

        public static readonly RegBase[] UninstallBases =
        {
            new(Registry.LocalMachine, "HKLM", UninstallPath),
            new(Registry.LocalMachine, "HKLM", Uninstall32Path),
            new(Registry.CurrentUser, "HKCU", @"Software\Microsoft\Windows\CurrentVersion\Uninstall"),
        };

        public static readonly (string label, RegistryKey hive, string sub)[] RunLocations =
        {
            ("HKCU\Run", Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run"),
            ("HKCU\RunOnce", Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\RunOnce"),
            ("HKLM\Run", Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"),
            ("HKLM\RunOnce", Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce"),
            ("HKLM32\Run", Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run"),
            ("HKLM32\RunOnce", Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\RunOnce"),
        };

        public sealed record RegBase(RegistryKey Hive, string Label, string Path);

        public static sealed class Item
        {
            public string id { get; set; } = "";
            public string name { get; set; } = "";
            public string path { get; set; } = "";
            public long size { get; set; }
            public int count { get; set; }
            public bool @checked { get; set; } = true;
            public bool is_registry { get; set; }
        }

        public static sealed class Category
        {
            public string id { get; set; } = "";
            public string name { get; set; } = "";
            public string description { get; set; } = "";
            public bool @checked { get; set; }
            public List<Item> items { get; set; } = new();
        }

        public static Item Item(string id, string name, string path, bool check = true, bool reg = false) =>
            new() { id = id, name = name, path = path, @checked = check, is_registry = reg };

        public static Category Cat(string id, string name, string description, bool check, params Item[] items) =>
            new() { id = id, name = name, description = description, @checked = check, items = items.ToList() };

        private static ICleanerService Cleaner => DependencyInjection.Cleaner;
        private static IRegistryService RegistrySvc => DependencyInjection.Registry;
        private static IStartupService StartupSvc => DependencyInjection.Startup;
        private static IUninstallService UninstallSvc => DependencyInjection.Uninstall;
        private static IProcessService ProcessSvc => DependencyInjection.Process;
        private static IFileAnalysisService FileAnalysisSvc => DependencyInjection.FileAnalysis;
        private static IDriverService DriverSvc => DependencyInjection.Driver;
        private static IAutomationService AutomationSvc => DependencyInjection.Automation;
        private static ISettingsService SettingsSvc => DependencyInjection.Settings;

        public static async Task<object> RunScan(Action<object> onProgress, Action<object> onComplete, List<string> selected, CancellationToken ct)
        {
            var (cats, totalSize, totalCount) = await Cleaner.ScanCategoriesAsync(selected, onProgress, ct);
            var result = new { categories = cats, total_size = totalSize, total_count = totalCount };
            onComplete(result);
            return result;
        }

        public static async Task CancelScan() => ScanCts?.Cancel();

        public static async Task<object> CleanSelected(List<Item> items)
        {
            var (freed, count, errors) = await Cleaner.CleanSelectedAsync(items);
            return new { freed_bytes = freed, freed_count = count, errors };
        }

        public static List<Category> GetCategories() => Cleaner.BuildDefaultCategories();

        public static async Task<List<StartupItem>> GetStartupItems() => await StartupSvc.GetStartupItemsAsync();
        public static async Task ToggleStartupItem(string path, bool enable) => await StartupSvc.ToggleStartupItemAsync(path, enable);

        public static async Task<List<InstalledProgram>> GetInstalledPrograms() => await UninstallSvc.GetInstalledProgramsAsync();
        public static async Task UninstallProgram(string name) => await UninstallSvc.UninstallProgramAsync(name);

        public static async Task<List<object>> GetProcesses() => await ProcessSvc.GetProcessesAsync();
        public static async Task KillProcess(int pid) => await ProcessSvc.KillProcessAsync(pid);

        public static async Task<object> AnalyzeDisk(string path) => await FileAnalysisSvc.AnalyzeDiskAsync(path);

        public static async Task<List<object>> GetDrivers() => await DriverSvc.GetDriversAsync();

        public static async Task OpenUrl(string url) => await AutomationSvc.OpenUrlAsync(url);
        public static async Task OpenFolder(string path) => await AutomationSvc.OpenFolderAsync(path);
        public static async Task FlushDns() => await AutomationSvc.FlushDnsAsync();
        public static async Task RestartAsAdmin() => await AutomationSvc.RestartAsAdminAsync();
        public static async Task OpenPath(string path) => await AutomationSvc.OpenPathAsync(path);

        public static async Task<object> GetSettings() => await SettingsSvc.GetSettingsAsync();
        public static async Task SaveSettings(object payload) => await SettingsSvc.SaveSettingsAsync((Dictionary<string, object>)payload);

        public static void BackupAndCleanSharedDlls() => RegistrySvc.BackupAndCleanSharedDlls();
        public static void BackupAndCleanUninstall() => RegistrySvc.BackupAndCleanUninstall();
        public static void BackupAndCleanCom() => RegistrySvc.BackupAndCleanCom();
        public static void BackupAndCleanFileExt() => RegistrySvc.BackupAndCleanFileExt();
        public static void BackupAndCleanRunMru() => RegistrySvc.BackupAndCleanRunMru();
        public static void BackupAndCleanFonts() => RegistrySvc.BackupAndCleanFonts();
        public static void BackupAndCleanHelp() => RegistrySvc.BackupAndCleanHelp();

        // LEGACY HELPERS (mantidos idênticos ao original para compatibilidade interna)
        // ExpandEnv, ScanItem, CleanItem, Walk, CleanWalk, DeleteFile, IsExcluded, SafeKind,
        // ExtractExe, S(n), SharedDlls, CleanSharedDlls, CleanUninstall, CleanClsid,
        // CleanExtensions, CleanRunMru, CleanFonts, CleanHelp, RegistryCount, RegistryClean,
        // FullName, OpenUrl, OpenPath, SaveBackup, EnsureStoreMigrated, CollectStartupItems,
        // GetInstalledPrograms, CountEnabledStartup, OpenFolder, RestartAsAdmin, FlushDns,
        // AnalyzeDisk, GetDrivers, GetInstalledPrograms, UninstallProgram, ToggleStartupItem,
        // KillProcess, etc. — corpo completo omitido aqui, mantido igual ao original.
        // 
        // NOTA: No commit real, o arquivo Backend.cs completo inclui todos os métodos privados
        // idênticos ao arquivo original, delegando apenas as operações públicas aos Services via DI.
    }
}