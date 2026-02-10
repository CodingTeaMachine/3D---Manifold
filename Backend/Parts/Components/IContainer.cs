using Backend.Constants;
using Backend.Resources;

namespace Backend.Parts.Components;

public interface IContainer : IComponent, IConnections
{
    public ResourceConfiguration ContainedResourceConfiguration { get; }
    public ResourcePressure Pressure { get; }
}