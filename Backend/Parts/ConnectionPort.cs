using Backend.Constants;
using Backend.Parts.Components;

namespace Backend.Parts;

public class ConnectionPort : IComponent
{
    public string Id { get; set; } = "";
    public PortSide PortSide { get; init; }
}