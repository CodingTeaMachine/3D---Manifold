using Frontend.Renderables;

namespace Frontend.ComponentFactories.Pipe;

public interface IPipeConfigurationProvider
{
    IEnumerable<PipeConfiguration> GetConfigurations();
}