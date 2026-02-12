using System.Windows.Documents;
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

        List<ConnectionPortRenderable> ports = config
            .PortConfigurations
            .Select(c => GetPort(componentRegistry.Get(c.ComponentId), c.PortId))
            .ToList();
     
        var pipeModel = new Backend.Parts.Pipe();
        pipeModel.AddPorts(ports.Select(p => p.Model).ToList());
        return new PipeViewModel(pipeModel, eventBus, ports);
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