using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Reservoir;

public class ReservoirComponentFactory : IReservoirComponentFactory
{
    public ReservoirViewModel Create(ReservoirConfiguration config)
    {
        var reservoir = new Backend.Parts.Reservoir.Reservoir(config.Id);
        
        return new ReservoirViewModel(reservoir, config.X, config.Y);
    }
}