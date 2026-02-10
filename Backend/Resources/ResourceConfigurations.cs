using Backend.Constants;

namespace Backend.Resources;

public static class ResourceConfigurations
{
    public static ResourceConfiguration Water = new()
    {
        Name = "Water",
        Color = ResourceColor.Water,
        Pressure = ResourcePressure.High,
        Type = ResourceType.Fluid,
    };
    
    public static ResourceConfiguration Air = new()
    {
        Name = "Air",
        Color = ResourceColor.Air,
        Pressure = ResourcePressure.Low,
        Type = ResourceType.Gas,
    };
    
    public static ResourceConfiguration Alcohol = new()
    {
        Name = "Alcohol",
        Color = ResourceColor.Alcohol,
        Pressure = ResourcePressure.High,
        Type = ResourceType.Fluid,
    };
}