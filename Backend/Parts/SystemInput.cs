using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class SystemInput : IContainer
{
 

    public string Id { get; set; }
    public IResource ContainedResource { get; }
    public ResourcePressure Pressure { get; } = ResourcePressure.High;
    public IEnumerable<ConnectionPort> Ports { get; set; }
    
    public SystemInput(string id, IResource resource)
    {
        Id = id;
        ContainedResource = resource;

        ConnectionPort output = new() { Id = "output", PortSide = PortSide.Top};
        Ports = [output];
    }
}