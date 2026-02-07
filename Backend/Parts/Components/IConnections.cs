namespace Backend.Parts.Components;

public interface IConnections
{
    IEnumerable<ConnectionPort> Ports { get; set; }
}