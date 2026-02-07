using Backend.Parts;

namespace Backend.TwoOnTwoPneumaticValve;

public class TwoOnTwoPneumaticValve : Valve
{
    public override IEnumerable<Chamber> Chambers { get; init; } = 
    [
        new LockedChamber(),
        new OpenedChamber()
    ];
}