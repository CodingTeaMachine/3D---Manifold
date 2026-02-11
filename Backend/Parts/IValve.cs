using Backend.Events;
using Backend.Parts.Components;

namespace Backend.Parts;

public interface IValve : IComponent
{
    public bool IsMirroredValve { get; init; }
    
    public IEnumerable<Chamber> Chambers { get; init; }

    public Chamber GetActiveChamber();
    
    public ToggleChamberEvent ToggleActiveChamber();
}