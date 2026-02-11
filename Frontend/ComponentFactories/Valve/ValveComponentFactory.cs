using Backend.Parts;
using Frontend.EventBus;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Valve;

public class ValveComponentFactory(IEventBus eventBus) : IValveComponentFactory
{
    public ValveViewModel Create(ValveConfiguration config)
    {
        var valve = (IValve)Activator.CreateInstance(config.ValveType, config.Id);
        
        return new ValveViewModel(valve, eventBus, config.X, config.Y, config.Orientation);
    }
}