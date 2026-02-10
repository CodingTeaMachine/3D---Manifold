using Frontend.ViewModels;

namespace Frontend.ComponentFactories.SystemInput;

public interface ISystemInputConfigurationProvider
{
    IEnumerable<SystemInputConfiguration> GetConfigurations();
}