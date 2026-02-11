namespace Backend.Events;

public record ToggleChamberEvent
{
    public int PreviousChamberIdx;
    public int ActiveChamberIdx;
}