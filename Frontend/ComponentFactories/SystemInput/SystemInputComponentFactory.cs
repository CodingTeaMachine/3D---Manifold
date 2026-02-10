using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemInput;

public class SystemInputComponentFactory : ISystemInputComponentFactory
{
    public SystemInputViewModel Create(SystemInputConfiguration config)
    {
        var systemInput = new Backend.Parts.SystemInput.SystemInput(config.Id, config.ResourceConfiguration);
        return new SystemInputViewModel(systemInput, config.X, config.Y);
    }
}