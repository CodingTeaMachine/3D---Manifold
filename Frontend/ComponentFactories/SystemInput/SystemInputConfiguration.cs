using Backend.Resources;

namespace Frontend.ComponentFactories.SystemInput;

public class SystemInputConfiguration
{
    public required string Id { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
    public required ResourceConfiguration ResourceConfiguration { get; init; }
}