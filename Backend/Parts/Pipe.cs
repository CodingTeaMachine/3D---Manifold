using System.Drawing;
using Backend.Constants;
using Backend.Parts.Components;
using Backend.Resources;

namespace Backend.Parts;

public class Pipe(string id) : IContainer, IRefillable
{
    public string Id { get; set; } = id;
    public IEnumerable<ConnectionPort> Ports { get; set; } = [null, null];
    public ResourceConfiguration ContainedResourceConfiguration { get; private set; } = ResourceConfigurations.Air;
    public ResourcePressure Pressure  => ContainedResourceConfiguration.Pressure;
    
    public ConnectionPort StartPort => Ports.ToList()[0];
    public ConnectionPort EndPort => Ports.ToList()[1];
    
    public void SetResource(ResourceConfiguration resourceConfiguration)
    {
        ContainedResourceConfiguration = resourceConfiguration;
    }

    public void SetStartPort(ConnectionPort startPort)
    {
        Ports.ToList()[0] = startPort;
    }
    
    public void SetEndPort(ConnectionPort endPort)
    {
        Ports.ToList()[1] = endPort;
    }
}