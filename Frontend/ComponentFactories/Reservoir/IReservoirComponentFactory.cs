using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Reservoir;

public interface IReservoirComponentFactory
{
    ReservoirViewModel Create(ReservoirConfiguration config);
}