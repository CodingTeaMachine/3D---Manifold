using Backend.Constants;

namespace Backend.Resources;

public class ResourceConfiguration
{
    public required string Name { get; init;  }
    public required string Color { get; init;  }
    public ResourcePressure Pressure { get; init; }
}