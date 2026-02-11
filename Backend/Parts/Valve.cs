using Backend.Events;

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

    /// <summary>
    /// Updates the current 
    /// </summary>
    /// <returns></returns>
    public ToggleChamberEvent ToggleActiveChamber()
    {
        var previousActiveChamberIdx = _activeChamberIdx;
        _activeChamberIdx++;

        if (_activeChamberIdx == Chambers.Count())
        {
            _activeChamberIdx = 0;
        }

        return new ToggleChamberEvent()
        {
            PreviousChamberIdx = previousActiveChamberIdx,
            ActiveChamberIdx = _activeChamberIdx,
        };
    }

}