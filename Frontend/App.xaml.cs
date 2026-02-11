using System.Windows;
using Frontend.ComponentFactories.Pipe;
using Frontend.ComponentFactories.Reservoir;
using Frontend.ComponentFactories.SystemInput;
using Frontend.ComponentFactories.SystemOutput;
using Frontend.ComponentFactories.Valve;
using Frontend.ComponentRegistry;
using Frontend.EventBus;
using Frontend.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Frontend;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static IServiceProvider Services { get; set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        Services = services.BuildServiceProvider();

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<MainViewModel>();
        services.AddSingleton<MainWindow>();

        services.AddSingleton<IComponentRegistry, ComponentRegistry.ComponentRegistry>();
        services.AddSingleton<IEventBus, EventBus.EventBus>();
        
        services.AddSingleton<IValveComponentFactory, ValveComponentFactory>();
        services.AddSingleton<IValveConfigurationProvider, ValveConfigurationProvider>();

        services.AddSingleton<IReservoirComponentFactory,  ReservoirComponentFactory>();
        services.AddSingleton<IReservoirConfigurationProvider, ReservoirConfigurationProvider>();

        services.AddSingleton<ISystemInputComponentFactory, SystemInputComponentFactory>();
        services.AddSingleton<ISystemInputConfigurationProvider, SystemInputConfigurationProvider>();

        services.AddSingleton<ISystemOutputComponentFactory, SystemOutputComponentFactory>();
        services.AddSingleton<ISystemOutputConfigurationProvider, SystemOutputConfigurationProvider>();
        
        services.AddSingleton<IPipeComponentFactory, PipeComponentFactory>();
        services.AddSingleton<IPipeConfigurationProvider, PipeConfigurationProvider>();
    
    }
}