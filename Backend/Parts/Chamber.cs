namespace Backend.Parts;

public class Chamber
{
    public IEnumerable<ConnectionPort> Ports { get; set; } = [];
    public Dictionary<ConnectionPort, ConnectionPort> InternallyConnectedPorts { get; set; } = new();
}