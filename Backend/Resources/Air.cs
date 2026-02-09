using Backend.Constants;

namespace Backend.Resources;

public class Air : IResource
{
    public string Name { get; } = nameof(Air);
    public string Color { get; } = ResourceColor.Air;
    public ResourceType Type { get; } =  ResourceType.Gas;
    public ResourcePressure Pressure { get; } =  ResourcePressure.Low;
    public bool IsFluid { get; } = false;
}