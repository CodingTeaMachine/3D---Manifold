namespace Backend.Parts;

public abstract class Valve : IValve
{
    public string Id { get; set; }
    public bool IsMirroredValve { get; init; }
    public abstract IEnumerable<Chamber> Chambers { get; init; }
    
    private int _activeChamberIdx = 0;

    protected Valve(string id, bool isMirroredLayout)
    {
        Id = id;
        IsMirroredValve = isMirroredLayout;
        
        if(Chambers == null)
            return;
        
            _activeChamberIdx = 0;
        if (IsMirroredValve)
        {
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