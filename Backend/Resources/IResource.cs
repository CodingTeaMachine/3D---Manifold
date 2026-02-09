using Backend.Constants;

namespace Backend.Resources;

public interface IResource
{
    public string Name { get; }
    public string Color { get; }
    public ResourceType Type { get; }
    public ResourcePressure Pressure { get; }
}