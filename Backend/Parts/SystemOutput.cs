using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class SystemOutput : IContainer
{
    public string Id { get; set; }
    public IResource ContainedResource { get; } = new Air();
    public ResourcePressure Pressure { get; } = ResourcePressure.None;
    public IEnumerable<ConnectionPort> Ports { get; set; }
    
    public SystemOutput(string id)
    {
        Id = id;

        ConnectionPort input = new() { Id = "input", PortSide = PortSide.Right };
        Ports = [input];
    }

}