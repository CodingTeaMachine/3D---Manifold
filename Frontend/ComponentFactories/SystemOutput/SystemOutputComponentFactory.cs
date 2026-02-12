using Frontend.EventBus;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemOutput;

public class SystemOutputComponentFactory(IEventBus eventBus) : ISystemOutputComponentFactory
{
    public SystemOutputViewModel Create(SystemOutputConfiguration config)
    {
        var systemOutput = new Backend.Parts.SystemOutput.SystemOutput(config.Id);
        
        return new SystemOutputViewModel(systemOutput, eventBus, config.X, config.Y);
    }
}