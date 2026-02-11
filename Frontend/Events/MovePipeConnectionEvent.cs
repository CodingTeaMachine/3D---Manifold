using Backend.Parts;

namespace Frontend.Events;

public record MovePipeConnectionEvent
{
    public required ConnectionPort OldPort { get; init; }
    public required ConnectionPort NewPort { get; init; }
}