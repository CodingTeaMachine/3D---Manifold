using Backend.Parts;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Valve;

public class ValveComponentFactory : IValveComponentFactory
{
    public ValveViewModel Create(ValveConfiguration config)
    {
        var valve = (IValve)Activator.CreateInstance(config.ValveType, config.Id);
        
        return new ValveViewModel(valve, config.X, config.Y, config.Orientation);
    }
}