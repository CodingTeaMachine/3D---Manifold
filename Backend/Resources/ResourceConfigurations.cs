using Backend.Constants;

namespace Backend.Resources;

public static class ResourceConfigurations
{
    public static ResourceConfiguration DefaultResource => Air;
    
    public static readonly ResourceConfiguration Water = new()
    {
        Name = "Water",
        Color = ResourceColor.Water,
        Pressure = ResourcePressure.Medium,
    };
    
    public static readonly ResourceConfiguration Air = new()
    {
        Name = "Air",
        Color = ResourceColor.Air,
        Pressure = ResourcePressure.High,
    };
    
    public static readonly ResourceConfiguration Alcohol = new()
    {
        Name = "Alcohol",
        Color = ResourceColor.Alcohol,
        Pressure = ResourcePressure.Medium,
    };
}