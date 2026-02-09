using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;
using IContainer = Backend.Parts.Components.IContainer;

namespace Backend.Parts;

public class Reservoir : IContainer, IRefillable
{
    public string Id { get; set; }
    public IResource ContainedResource { get; private set; } = new Air();
    public ResourcePressure Pressure => ContainedResource.Pressure;

    public IEnumerable<ConnectionPort> Ports { get; set; }

    public Reservoir(string id)
    {
        Id = id;

        ConnectionPort fill = new() {Id = "fill", PortSide = PortSide.Bottom};
        ConnectionPort drain = new() {Id = "drain", PortSide = PortSide.Bottom};

        Ports = [fill, drain];
    }
    
    public void SetResource(IResource resource)
    {
        ContainedResource = resource;
    }
}