namespace Backend.Parts;

public abstract class Valve : IValve
{
    public string Id { get; set; }

    public abstract IEnumerable<Chamber> Chambers { get; init; }
    
    private int _activeChamberIdx;

    protected Valve(string id, bool isMirroredLayout)
    {
        Id = id;
        
        if(Chambers == null)
            return;
        
        if (isMirroredLayout)
        {
            _activeChamberIdx = 0;
        }
        else
        {
            _activeChamberIdx = Chambers.Count() - 1;
        }
    }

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