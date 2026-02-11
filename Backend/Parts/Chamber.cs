using Backend.Parts.Components;

namespace Backend.Parts;

public class Chamber(string id) : IComponent, IConnections, IInternalConnections
{
    public string Id { get; set; } = id;
    public List<ConnectionPort> Ports { get; set; } = [];
    public Dictionary<ConnectionPort, ConnectionPort> InternallyConnectedPorts { get; set; } = new();

    protected void AddInternallyConnectedPorts(List<KeyValuePair<ConnectionPort, ConnectionPort>> ports)
    {
        foreach (var connectedPorts in ports)
        {
            InternallyConnectedPorts.Add(connectedPorts.Key, connectedPorts.Value);
            
            connectedPorts.Key.GetInternallyConnectedPort = () => GetConnectedPort(connectedPorts.Key);
            connectedPorts.Value.GetInternallyConnectedPort = () => GetConnectedPort(connectedPorts.Value);
        }
    }
    
    private ConnectionPort? GetConnectedPort(ConnectionPort port)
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
}