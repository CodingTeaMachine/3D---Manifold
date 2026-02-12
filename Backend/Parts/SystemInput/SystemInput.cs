using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts.SystemInput;

public class SystemInput : IContainer
{
    public string Id { get; set; }
    public ResourceConfiguration ContainedResourceConfiguration { get; }
    public ResourcePressure Pressure { get; } = ResourcePressure.High;


    public List<ConnectionPort> Ports { get; set; }
    
    public SystemInput(string id, ResourceConfiguration resourceConfiguration)
    {
        Id = id;
        ContainedResourceConfiguration = resourceConfiguration;

        ConnectionPort output = new() { Id = SystemInputPortId.Input, PortSide = PortSide.Top};
        Ports = [output];
    }

    public ConnectionPort GetInput() => Ports[0];
}