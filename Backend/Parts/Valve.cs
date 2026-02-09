namespace Backend.Parts;

public abstract class Valve(string id) : IValve
{
    public string Id { get; set; } = id;
    
    public abstract IEnumerable<Chamber> Chambers { get; init; }
    
    private int _activeChamberIdx = 0;

    public Chamber GetActiveChamber()
    {
        return Chambers.ElementAt(_activeChamberIdx);
    }

    public void ToggleActiveChamber()
    {
        _activeChamberIdx++;

        if (_activeChamberIdx == Chambers.Count())
        {
            _activeChamberIdx = 0;
        }
    }

}