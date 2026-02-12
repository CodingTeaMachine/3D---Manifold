using Frontend.EventBus;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Reservoir;

public class ReservoirComponentFactory(IEventBus eventBus) : IReservoirComponentFactory
{
    public ReservoirViewModel Create(ReservoirConfiguration config)
    {
        var reservoir = new Backend.Parts.Reservoir.Reservoir(config.Id);
        
        return new ReservoirViewModel(reservoir, eventBus, config.X, config.Y);
    }
}