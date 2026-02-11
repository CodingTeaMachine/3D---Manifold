using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class ConnectionPort : IComponent
{
    public string Id { get; set; } = "";
    public PortSide PortSide { get; init; }
    
    public Func<ConnectionPort?> GetInternallyConnectedPort { get; set; } = () => null;
}