using System.Windows;
using CClouder.Services;

namespace CClouder
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DependencyInjection.Build();
            base.OnStartup(e);
        }
    }
}