using Frontend.ComponentRegistry;
using Frontend.EventBus;
using Frontend.Renderables;
using Frontend.ViewModels;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ComponentFactories.Pipe;

public class PipeComponentFactory(IComponentRegistry componentRegistry, IEventBus eventBus) : IPipeComponentFactory
{
    
    public PipeViewModel Create(PipeConfiguration config)
    {
        var fromComponent = componentRegistry.Get(config.FromComponentId);
        var toComponent = componentRegistry.Get(config.ToComponentId);

        var fromPort = GetPort(fromComponent, config.FromComponentPortId);
        var toPort =  GetPort(toComponent, config.ToComponentPortId);
        
        var pipeModel = new Backend.Parts.Pipe(GetPipeId(config));
        return new PipeViewModel(pipeModel, eventBus,  fromPort, toPort);
    }

    private static string GetPipeId(PipeConfiguration config)
    {
        return  $"{config.FromComponentId}_{config.FromComponentPortId}-{config.ToComponentId}_{config.ToComponentPortId}";
    }

    private static ConnectionPortRenderable GetPort(IRenderableViewModel component, string portId)
    {
        if (component is not IConnectionViewModel typedComponent)
            throw new InvalidCastException($"The from component {portId} doesn't support connections!");
        
        try
        {
            return typedComponent.GetPortById(portId);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"Failed to get to port: {component.Id} -> {portId}");
            throw;
        }
    }
}