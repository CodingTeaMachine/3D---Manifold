namespace Backend.Parts.Components;

public interface IInternalConnections
{
    Dictionary<ConnectionPort, ConnectionPort> InternallyConnectedPorts { get; set; }
}