using Backend.Parts.Components;

namespace Backend.Parts;

public class Chamber(string id) : IComponent, IConnections, IInternalConnections
{
    public string Id { get; set; } = id;
    public List<ConnectionPort> Ports { get; set; } = [];
    public Dictionary<ConnectionPort, ConnectionPort> InternallyConnectedPorts { get; set; } = new();
    
    public ConnectionPort? GetConnectedPort(ConnectionPort port)
    {
        if (InternallyConnectedPorts.TryGetValue(port, out var value))
            return value;

        // If it's a value
        foreach (var kvp in InternallyConnectedPorts)
        {
            if (EqualityComparer<ConnectionPort>.Default.Equals(kvp.Value, port))
                return kvp.Key;
        }

        return null;
    }

    public ConnectionPort? GetConnectedPort(string portId)
    {
        ConnectionPort? port = Ports.FirstOrDefault(p => p.Id == portId);
        
        return port == null ?
            null : 
            GetConnectedPort(port);
    }

    
}