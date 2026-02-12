using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class Pipe : IContainer, IRefillable
{
    public string Id { get; set; } = "";
    public List<ConnectionPort> Ports { get; set; } = [];
    public ResourceConfiguration ContainedResourceConfiguration { get; private set; } = ResourceConfigurations.DefaultResource;
    public ResourcePressure Pressure  => ContainedResourceConfiguration.Pressure;
    
    public void SetResource(ResourceConfiguration resourceConfiguration)
    {
        ContainedResourceConfiguration = resourceConfiguration;
    }

    public void AddPort(ConnectionPort port)
    {
        Ports.Add(port);
    }

    public void AddPorts(List<ConnectionPort> ports)
    {
        Ports.AddRange(ports);
    }

    public bool HasPort(ConnectionPort port)
    {
        return Ports.Contains(port);
    }

    public List<ConnectionPort> GetOtherPorts(ConnectionPort port)
    {
        return Ports.Where(p => p != port).ToList();
    }
    
    public void UpdatePort(ConnectionPort oldPort, ConnectionPort newPort)
    {
        var oldPortIdx = Ports.FindIndex(x => x == oldPort);

        if (oldPortIdx == -1)
            return;
        
        Ports[oldPortIdx] = newPort;
    }
}