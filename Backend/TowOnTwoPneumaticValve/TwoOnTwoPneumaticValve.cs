using Backend.Parts;

namespace Backend.TowOnTwoPneumaticValve;

public class TwoOnTwoPneumaticValve : Valve
{
    public override IEnumerable<Chamber> Chambers { get; init; } = 
    [
        new LockedChamber(),
        new OpenedChamber()
    ];
}