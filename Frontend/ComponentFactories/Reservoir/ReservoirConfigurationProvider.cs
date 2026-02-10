using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Reservoir;

public class ReservoirConfigurationProvider : IReservoirConfigurationProvider
{
    public IEnumerable<ReservoirConfiguration> GetConfigurations()
    {
        return
        [
            new ReservoirConfiguration
            {
                Id = "K1",
                X = 400,
                Y = 10
            },
            new ReservoirConfiguration
            {
                Id = "K2",
                X = 700,
                Y = 10
            },
            new ReservoirConfiguration
            {
                Id = "K3",
                X = 1000,
                Y = 10
            }
        ];
    }
}