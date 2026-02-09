using Backend.Parts;

namespace Backend.TwoOnTwoPneumaticValve;

public class TwoOnTwoPneumaticValve(string id) : Valve(id)
{
    public override IEnumerable<Chamber> Chambers { get; init; } = 
    [
        new LockedChamber(),
        new OpenedChamber()
    ];
}