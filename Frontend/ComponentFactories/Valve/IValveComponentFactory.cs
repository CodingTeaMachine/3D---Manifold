using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Valve;

public interface IValveComponentFactory
{
    ValveViewModel Create(ValveConfiguration config);
}