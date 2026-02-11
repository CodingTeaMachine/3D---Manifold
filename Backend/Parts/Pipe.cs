using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class Pipe(string id) : IContainer, IRefillable
{
    public string Id { get; set; } = id;
    public List<ConnectionPort> Ports { get; set; } = [null, null];
    public ResourceConfiguration ContainedResourceConfiguration { get; private set; } = ResourceConfigurations.Air;
    public ResourcePressure Pressure  => ContainedResourceConfiguration.Pressure;
    
    public ConnectionPort StartPort => Ports[0];
    public ConnectionPort EndPort => Ports[1];
    
    public void SetResource(ResourceConfiguration resourceConfiguration)
    {
        ContainedResourceConfiguration = resourceConfiguration;
    }

    public void SetStartPort(ConnectionPort startPort)
    {
        Ports[0] = startPort;
    }
    
    public void SetEndPort(ConnectionPort endPort)
    {
        Ports[1] = endPort;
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
        Console.WriteLine("Updated port! " + Id);
    }
}