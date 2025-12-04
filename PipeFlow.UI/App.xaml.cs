using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using BasicPipeFlowApp;
using BasicPipeFlowApp.Services;
using BasicPipeFlowApp.Services.Strategies;

namespace PipeFlow.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IHost Host { get; } = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder().ConfigureServices(services =>
        {
            services.AddSingleton<IGeometryService, GeometryService>();
            services.AddSingleton<IMeshService, MeshService>();
            services.AddSingleton<IFluidPropertyService, FluidPropertyService>();
            services.AddSingleton<IExportService, ExportService>();

            services.AddSingleton<IFlowCalculatorStrategy, PipeFlowStrategy>();
            services.AddSingleton<IFlowCalculatorStrategy, ChannelFlowStrategy>();
            services.AddSingleton<IFlowCalculatorFactory, FlowCalculatorFactory>();

            services.AddTransient<IFlowRunService, FlowRunService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>(sp => new MainWindow { DataContext = sp.GetRequiredService<MainViewModel>() });
        }).Build();

        protected override async void OnStartup(StartupEventArgs e)
        {
            await Host.StartAsync();
            Host.Services.GetRequiredService<MainWindow>().Show();
            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await Host.StopAsync();
            Host.Dispose();
            base.OnExit(e);
        }
    }

}
