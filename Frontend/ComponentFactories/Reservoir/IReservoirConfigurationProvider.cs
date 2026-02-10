using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Reservoir;

public interface IReservoirConfigurationProvider
{
    IEnumerable<ReservoirConfiguration> GetConfigurations();
}