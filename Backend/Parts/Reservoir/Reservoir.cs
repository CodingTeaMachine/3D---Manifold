using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;
using IContainer = Backend.Parts.Components.IContainer;

namespace Backend.Parts.Reservoir;

public class Reservoir : IContainer, IRefillable
{
    public string Id { get; set; }
    public ResourceConfiguration ContainedResourceConfiguration { get; private set; } = ResourceConfigurations.Air;
    public ResourcePressure Pressure => ContainedResourceConfiguration.Pressure;

    public IEnumerable<ConnectionPort> Ports { get; set; }

    public Reservoir(string id)
    {
        Id = id;

        ConnectionPort drain = new() {Id = ReservoirPortId.Drain, PortSide = PortSide.Bottom};
        ConnectionPort fill = new() {Id = ReservoirPortId.Fill, PortSide = PortSide.Bottom};

        Ports = [drain, fill];
    }
    
    public void SetResource(ResourceConfiguration resourceConfiguration)
    {
        ContainedResourceConfiguration = resourceConfiguration;
    }
}