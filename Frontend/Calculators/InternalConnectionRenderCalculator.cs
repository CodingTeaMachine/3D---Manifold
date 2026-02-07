using System.Windows;
using Backend.Parts;
using Frontend.Renderables;
using Frontend.ViewModels;

namespace Frontend.Calculators;

public class InternalConnectionRenderCalculator(Dictionary<ConnectionPort,ConnectionPort> internallyConnectedPorts, IEnumerable<ConnectionPortRenderable> renderedPorts) : IRenderCalculator<IEnumerable<InternalConnectionRenderable>>
{
    public IEnumerable<InternalConnectionRenderable> Calculate()
    {
        return internallyConnectedPorts.Select(CalculateSingle).ToList();
    }

    private InternalConnectionRenderable CalculateSingle(KeyValuePair<ConnectionPort, ConnectionPort> internalConnection)
    {
        var port1 = renderedPorts.First(port => port.Model.Id == internalConnection.Key.Id);
        var port2 = renderedPorts.First(port => port.Model.Id == internalConnection.Value.Id);

        double port1HalfSize = port1.Size / 2f;
        double port2HalfSize = port2.Size / 2f;
        
        var port1Center = new Point(port1.X + port1HalfSize, port1.Y + port1HalfSize);
        var port2Center = new Point(port2.X + port2HalfSize, port2.Y + port2HalfSize);

        InternalConnection connection = new() {Id = port1.Model.Id + "-"  + port2.Model.Id};
        
        return new InternalConnectionRenderable(connection, port1Center, port2Center);
    }
}