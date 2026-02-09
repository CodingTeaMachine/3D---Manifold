using System.Collections.ObjectModel;
using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Calculators;
using Frontend.Constants;
using Frontend.Models;
using Frontend.Renderables;

namespace Frontend.ViewModels;

public class ChamberViewModel(Chamber chamber, double x = 0, double y = 0, int size = 80) : BaseViewModel, IRenderableViewModel
{
    public double X { get; init; } = x;
    public double Y { get; init; } = y;
    public int Size { get; init; } = size;

    public ObservableCollection<ConnectionPortRenderable> Ports { get; set; } = [];
    public ObservableCollection<InternalConnectionRenderable> InternalPipeConnections { get; } = [];
    public ObservableCollection<Point> ClosedPorts { get; } = [];

    public void AddToRender()
    {
        ChamberRenderable chamberRenderable = new(chamber, Size, X, Y);

        var ports = new ConnectionPortRenderCalculator<Chamber>(chamberRenderable).Calculate();
        var connectionPortRenderables = ports as ConnectionPortRenderable[] ?? ports.ToArray();
        connectionPortRenderables.ToList().ForEach(Ports.Add);

        if (chamberRenderable.Model.InternallyConnectedPorts.Count == 0)
        {
            new NoInternalConnectionRenderCalculator(connectionPortRenderables).Calculate().ToList().ForEach(ClosedPorts.Add);
            return;
        }
           
        
        var connections = new InternalConnectionRenderCalculator(chamberRenderable.Model.InternallyConnectedPorts, connectionPortRenderables).Calculate();
        connections.ToList().ForEach(InternalPipeConnections.Add);

        var notConnectedPorts = connectionPortRenderables
            .Where(p => 
                !chamberRenderable.Model.InternallyConnectedPorts.ContainsKey(p.Model) &&
                !chamberRenderable.Model.InternallyConnectedPorts.ContainsValue(p.Model)
            )
            .ToList();

        if (notConnectedPorts.Count == 0) 
            return;
        
        new NoInternalConnectionRenderCalculator(notConnectedPorts).Calculate().ToList().ForEach(ClosedPorts.Add);
    }


}