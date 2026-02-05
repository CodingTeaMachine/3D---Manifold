namespace Backend.Parts;

public interface IValve
{
    public IEnumerable<Chamber> Chambers { get; init; }

    public Chamber GetActiveChamber();
    
    public void ToggleActiveChamber();
}