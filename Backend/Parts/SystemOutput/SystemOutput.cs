using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts.SystemOutput;

public class SystemOutput : IContainer
{
    public string Id { get; set; }
    public ResourceConfiguration ContainedResourceConfiguration { get; } = ResourceConfigurations.DefaultResource;
    public ResourcePressure Pressure { get; } = ResourcePressure.None;
    public List<ConnectionPort> Ports { get; set; }
    
    public SystemOutput(string id)
    {
        Id = id;

        ConnectionPort input = new() { Id = SystemOutputPortId.Input, PortSide = PortSide.Right };
        Ports = [input];
    }

}