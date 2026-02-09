using Backend.Constants;
using Backend.Resources;

namespace Backend.Parts.Components;

public interface IContainer : IComponent, IConnections
{
    public IResource ContainedResource { get; }
    public ResourcePressure Pressure { get; }
}