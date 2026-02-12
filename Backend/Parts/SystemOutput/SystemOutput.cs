using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts.SystemOutput;

public class SystemOutput : IContainer
{
    public string Id { get; set; }
    public ResourceConfiguration ContainedResourceConfiguration { get; private set; } = ResourceConfigurations.DefaultResource;
    public ResourcePressure Pressure { get; } = ResourcePressure.None;
    public List<ConnectionPort> Ports { get; set; }
    
    public ConnectionPort Input => Ports.First(p => p.Id == SystemOutputPortId.Input);
    
    public SystemOutput(string id)
    {
        Id = id;

        ConnectionPort input = new() { Id = SystemOutputPortId.Input, PortSide = PortSide.Right };
        Ports = [input];
    }

    public void SetResource(ResourceConfiguration resource)
    {
        ContainedResourceConfiguration = resource;
    }

}