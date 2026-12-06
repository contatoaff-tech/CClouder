using System;
using CClouder.Services.Interfaces;
using CClouder.Services.Implementations;

namespace CClouder.Services
{
    public static class DependencyInjection
    {
        private static readonly object _lock = new();
        private static bool _built;
        private static ICleanerService? _cleaner;
        private static IRegistryService? _registry;
        private static IStartupService? _startup;
        private static IUninstallService? _uninstall;
        private static IProcessService? _process;
        private static IFileAnalysisService? _fileAnalysis;
        private static IDriverService? _driver;
        private static IAutomationService? _automation;
        private static ISettingsService? _settings;

        public static void Build()
        {
            lock (_lock)
            {
                if (_built) return;
                _cleaner = new CleanerService();
                _registry = new RegistryService();
                _startup = new StartupService();
                _uninstall = new UninstallService();
                _process = new ProcessService();
                _fileAnalysis = new FileAnalysisService();
                _driver = new DriverService();
                _automation = new AutomationService();
                _settings = new SettingsService();
                _built = true;
            }
        }

        public static ICleanerService Cleaner => _cleaner ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IRegistryService Registry => _registry ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IStartupService Startup => _startup ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IUninstallService Uninstall => _uninstall ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IProcessService Process => _process ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IFileAnalysisService FileAnalysis => _fileAnalysis ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IDriverService Driver => _driver ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static IAutomationService Automation => _automation ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");
        public static ISettingsService Settings => _settings ?? throw new InvalidOperationException("DI not built. Call DependencyInjection.Build() first.");

        public static void OverrideForTesting(
            ICleanerService? cleaner = null,
            IRegistryService? registry = null,
            IStartupService? startup = null,
            IUninstallService? uninstall = null,
            IProcessService? process = null,
            IFileAnalysisService? fileAnalysis = null,
            IDriverService? driver = null,
            IAutomationService? automation = null,
            ISettingsService? settings = null)
        {
            lock (_lock)
            {
                if (cleaner != null) _cleaner = cleaner;
                if (registry != null) _registry = registry;
                if (startup != null) _startup = startup;
                if (uninstall != null) _uninstall = uninstall;
                if (process != null) _process = process;
                if (fileAnalysis != null) _fileAnalysis = fileAnalysis;
                if (driver != null) _driver = driver;
                if (automation != null) _automation = automation;
                if (settings != null) _settings = settings;
                _built = true;
            }
        }
    }
}