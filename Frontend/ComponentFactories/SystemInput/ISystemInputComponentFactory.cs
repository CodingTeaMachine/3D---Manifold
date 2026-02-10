using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemInput;

public interface ISystemInputComponentFactory
{
    SystemInputViewModel Create(SystemInputConfiguration config);
}