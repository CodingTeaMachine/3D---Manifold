using Backend.Constants;

namespace Backend.Resources;

public class Water : IResource
{
    public string Name { get; } = nameof(Water);
    public string Color { get; } = ResourceColor.Water;
    public ResourceType Type { get; } = ResourceType.Fluid;
    public ResourcePressure Pressure { get; } = ResourcePressure.High;
}