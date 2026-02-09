using Backend.Parts.Components;

namespace Backend.Parts;

public interface IValve : IComponent
{
    public IEnumerable<Chamber> Chambers { get; init; }

    public Chamber GetActiveChamber();
    
    public void ToggleActiveChamber();
}