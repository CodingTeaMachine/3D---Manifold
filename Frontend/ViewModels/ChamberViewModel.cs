using System.Collections.ObjectModel;
using Backend.Parts;
using Backend.Resources;
using Frontend.Calculators;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class ChamberViewModel(Chamber chamber, IEventBus eventBus, double x = 0, double y = 0, int size = 80)
    : BaseViewModel(x, y), IRenderableViewModel
{
    private readonly ChamberRenderable _chamberRenderable = new(chamber, size, x, y);
    

    public string Id => chamber.Id;
    public int Size { get; init; } = size;

    public bool IsActive
    {
        get => field;
        set
        {
            if(field == value) return;
            field = value;
            OnPropertyChanged();
        }
    }
    
    public ObservableCollection<ConnectionPortRenderable> Ports { get; } = [];
    public ObservableCollection<InternalConnectionRenderable> InternalPipeConnections { get; } = [];
    public ObservableCollection<PointRenderable> ClosedPorts { get; } = [];
    
    
    public string Color => ContainedResourceConfiguration.Color;
    private ResourceConfiguration ContainedResourceConfiguration { get; set; } = ResourceConfigurations.DefaultResource;
    private string? PressuredPortId { get; set; } = null;
    

    public bool IsChamberById(string id) => chamber.Id == id;

    public void AddToRender()
    {
        ClearAll();

        var calculatedPorts = CalculatePorts();

        foreach (var port in calculatedPorts)
        {
            port.Model.NotifyParentOnInput = config => SetChamberResource(config, port.Model.Id);
            Ports.Add(port);
        }

        UpdateConnections(calculatedPorts, isInitialRender: true);
    }

    public void UpdatePosition(double newX, double newY)
    {
        if (X == newX && Y == newY)
            return;

        X = newX;
        Y = newY;

        _chamberRenderable.X = X;
        _chamberRenderable.Y = Y;

        UpdateChildLocations();
    }

    public ConnectionPortRenderable? GetPortById(string id)
        => Ports.FirstOrDefault(p => p.Model.Id == id);

    public void CopyPressureValuesFromOtherChamber(ChamberViewModel otherChamber)
    {
        SetChamberResource(otherChamber.ContainedResourceConfiguration, otherChamber.PressuredPortId);
    }

    public void ResetPressureValues()
    {
        SetChamberResource(ResourceConfigurations.DefaultResource, null);
    }

    private void UpdateChildLocations()
    {
        var recalculatedPorts = CalculatePorts();

        UpdateExistingPorts(recalculatedPorts);
        UpdateConnections(recalculatedPorts, isInitialRender: false);
    }

    private ConnectionPortRenderable[] CalculatePorts()
        => new ConnectionPortRenderCalculator<Chamber>(_chamberRenderable)
            .Calculate()
            .ToArray();

    private void UpdateExistingPorts(ConnectionPortRenderable[] recalculated)
    {
        foreach (var updated in recalculated)
        {
            var existing = Ports.FirstOrDefault(p => p.Model.Id == updated.Model.Id);
            existing?.UpdatePosition(updated.X, updated.Y);
        }
    }

    private void UpdateConnections(ConnectionPortRenderable[] ports, bool isInitialRender)
    {
        ClosedPorts.Clear();

        var internalConnections = _chamberRenderable.Model.InternallyConnectedPorts;

        if (internalConnections.Count == 0)
        {
            AddClosedPorts(ports);
            return;
        }

        var calculatedConnections =
            new InternalConnectionRenderCalculator(internalConnections, ports)
                .Calculate()
                .ToArray();

        if (isInitialRender)
        {
            foreach (var connection in calculatedConnections)
                InternalPipeConnections.Add(connection);
        }
        else
        {
            foreach (var updated in calculatedConnections)
            {
                var existing = InternalPipeConnections
                    .FirstOrDefault(c => c.Model.Id == updated.Model.Id);

                existing?.UpdatePosition(updated.X1, updated.Y1, updated.X2, updated.Y2);
            }
        }

        var notConnectedPorts = GetUnconnectedPorts(ports, internalConnections);

        if (notConnectedPorts.Length > 0)
            AddClosedPorts(notConnectedPorts);
    }

    private static ConnectionPortRenderable[] GetUnconnectedPorts(
        ConnectionPortRenderable[] ports,
        Dictionary<ConnectionPort, ConnectionPort> connections)
    {
        return ports
            .Where(p =>
                !connections.ContainsKey(p.Model) &&
                !connections.ContainsValue(p.Model))
            .ToArray();
    }

    private void AddClosedPorts(IEnumerable<ConnectionPortRenderable> ports)
    {
        var closed =
            new NoInternalConnectionRenderCalculator(ports)
                .Calculate();

        foreach (var point in closed)
            ClosedPorts.Add(point);
    }

    private void ClearAll()
    {
        Ports.Clear();
        InternalPipeConnections.Clear();
        ClosedPorts.Clear();
    }

    private void SetChamberResource(ResourceConfiguration resource, string? pressuredPortId)
    {
        ContainedResourceConfiguration = resource;
        OnPropertyChanged(nameof(Color));
        UpdatePressuredPort(pressuredPortId);
    }

    private void UpdatePressuredPort(string? portId)
    {
        PressuredPortId = portId;

        if(portId == null)
            return;
        
        ConnectionPort? pressuredPortConnection = _chamberRenderable.Model.GetConnectedPort(portId);

        if (pressuredPortConnection == null) 
            return;
        
        var pipeEvent = new SendResourceToPipeEvent(pressuredPortConnection, ContainedResourceConfiguration);
        eventBus.Publish(pipeEvent);
    }
}
