namespace Backend.Parts.TwoOnTwoPneumaticValve;

public class TwoOnTwoPneumaticValve(string id) : Valve(id, false)
{
    public override IEnumerable<Chamber> Chambers { get; init; } = 
    [
        new OpenedChamber(),
        new LockedChamber()
    ];
}