using Frontend.Constants;

namespace Frontend.ComponentFactories.Valve;

public class ValveConfiguration
{
    public required string Id { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public ValveOrientation Orientation { get; set; }
    public required Type ValveType { get; set; }
}