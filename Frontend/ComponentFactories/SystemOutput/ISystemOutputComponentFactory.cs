using Frontend.ComponentFactories.SystemInput;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemOutput;

public interface ISystemOutputComponentFactory
{
    SystemOutputViewModel Create(SystemOutputConfiguration config);
}