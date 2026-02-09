using Backend.Constants;

namespace Backend.Resources;

public class Alcohol : IResource
{
    public string Name { get; } = nameof(Alcohol);
    public string Color { get; } = ResourceColor.Alcohol;
    public ResourceType Type { get; } = ResourceType.Fluid;
    public ResourcePressure Pressure { get; } = ResourcePressure.High;
}