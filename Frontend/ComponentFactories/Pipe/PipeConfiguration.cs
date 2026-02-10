namespace Frontend.ComponentFactories.Pipe;

public class PipeConfiguration
{
    public required string FromComponentId { get; set; }
    public required string FromComponentPortId { get; set; }
    public required string ToComponentId { get; set; }
    public required string ToComponentPortId { get; set; }
}