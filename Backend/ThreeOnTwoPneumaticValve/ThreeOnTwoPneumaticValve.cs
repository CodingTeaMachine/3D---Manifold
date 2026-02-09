using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class ThreeOnTwoPneumaticValve(string id) : Valve(id)
{
    public override IEnumerable<Chamber> Chambers { get; init; } =
    [
        new StraightChamber(),
        new AngledChamber()
    ];
    
}