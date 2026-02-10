using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemOutput;

public class SystemOutputComponentFactory : ISystemOutputComponentFactory
{
    public SystemOutputViewModel Create(SystemOutputConfiguration config)
    {
        var systemOutput = new Backend.Parts.SystemOutput.SystemOutput(config.Id);
        
        return new SystemOutputViewModel(systemOutput, config.X, config.Y);
    }
}