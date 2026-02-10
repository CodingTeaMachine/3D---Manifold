namespace Backend.Parts.ThreeOnTwoPneumaticValve;

public class ThreeOnTwoPneumaticValve(string id) : Valve(id, false)
{
    public override IEnumerable<Chamber> Chambers { get; init; } =
    [
        new AngledChamber(),
        new StraightChamber()
    ];
}