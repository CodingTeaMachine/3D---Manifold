using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class ThreeOnTwoPneumaticValve : Valve
{
    public override IEnumerable<Chamber> Chambers { get; init; } =
    [
        new StraightChamber(),
        new AngledChamber()
    ];
    
}