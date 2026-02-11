using Backend.Parts.Components;

namespace Backend.Parts;

public class Chamber(string id) : IComponent, IConnections, IInternalConnections
{
    public string Id { get; set; } = id;
    public List<ConnectionPort> Ports { get; set; } = [];
    public Dictionary<ConnectionPort, ConnectionPort> InternallyConnectedPorts { get; set; } = new();
}