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
                X = 345,
                Y = 10
            },
            new ReservoirConfiguration
            {
                Id = "K2",
                X = 645,
                Y = 10
            },
            new ReservoirConfiguration
            {
                Id = "K3",
                X = 945,
                Y = 10
            }
        ];
    }
}