using Backend.Parts;

namespace Frontend.ComponentFactories.Valve;

public interface IValveConfigurationProvider
{
    IEnumerable<ValveConfiguration> GetConfigurations();
}