namespace Backend.Parts.ThreeOnTwoPneumaticMirroredValve;

public class ThreeOnTwoPneumaticMirroredValve(string id) : Valve(id, true)
{
    public override IEnumerable<Chamber> Chambers { get; init; } =
    [
        new AngledChamber(),
        new StraightChamber(),
    ];

}