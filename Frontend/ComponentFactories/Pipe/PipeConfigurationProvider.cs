using Backend.Parts.Reservoir;
using Backend.Parts.SystemInput;
using Backend.Parts.SystemOutput;
using Backend.Parts.ThreeOnTwoPneumaticMirroredValve;
using Backend.Parts.TwoOnTwoPneumaticValve;

namespace Frontend.ComponentFactories.Pipe;

public class PipeConfigurationProvider : IPipeConfigurationProvider
{
    public IEnumerable<PipeConfiguration> GetConfigurations()
    {
        return
        [
            // Inputs (AIR, ALCOHOL, WATER) -> Input valves (P1, P2, P3)
            new PipeConfiguration([
                new PortConfiguration("AirInput", SystemInputPortId.Input),
                new PortConfiguration("P1", TwoOnTwoChamberPortId.Air),
            ]),
            new PipeConfiguration([
                new PortConfiguration("WaterInput", SystemInputPortId.Input),
                new PortConfiguration("P2", TwoOnTwoChamberPortId.Air),
            ]),
            new PipeConfiguration([
                new PortConfiguration("AlcoholInput", SystemInputPortId.Input),
                new PortConfiguration("P3", TwoOnTwoChamberPortId.Air),
            ]),

            // Input valves (P1, P2, P3) -> Third reservoir filler (A3)
            new PipeConfiguration([
                new PortConfiguration("P1", TwoOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("A3", ThreeOnTwoChamberPortId.ManagedPort),
            ]),
            new PipeConfiguration([
                new PortConfiguration("P2", TwoOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("A3", ThreeOnTwoChamberPortId.ManagedPort),
            ]),
            new PipeConfiguration([
                new PortConfiguration("P3", TwoOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("A3", ThreeOnTwoChamberPortId.ManagedPort),
            ]),

            // Third reservoir filler (A3) -> Third Reservoir (K3) && Second reservoir filler (A2)
            new PipeConfiguration([
                new PortConfiguration("A3", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K3", ReservoirPortId.Fill),
            ]),
            new PipeConfiguration([
                new PortConfiguration("A3", ThreeOnTwoChamberPortId.Exhaust),
                new PortConfiguration("A2", ThreeOnTwoChamberPortId.ManagedPort),
            ]),

            // Second reservoir filler (A2) -> Second Reservoir (K2) && First reservoir filler (A1)
            new PipeConfiguration([
                new PortConfiguration("A2", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K2", ReservoirPortId.Fill),
            ]),
            new PipeConfiguration([
                new PortConfiguration("A2", ThreeOnTwoChamberPortId.Exhaust),
                new PortConfiguration("A1", ThreeOnTwoChamberPortId.ManagedPort),
            ]),

            // First reservoir filler (A1) -> First Reservoir (K1) && Output switcher (W1)
            new PipeConfiguration([
                new PortConfiguration("A1", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K1", ReservoirPortId.Fill),
            ]),
            new PipeConfiguration([
                new PortConfiguration("A1", ThreeOnTwoChamberPortId.Exhaust),
                new PortConfiguration("W1", ThreeOnTwoChamberPortId.ManagedPort),
            ]),

            // Third reservoir drainer (B3) -> Second reservoir drainer (B2) && Third reservoir (K3)
            new PipeConfiguration([
                new PortConfiguration("B3", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K3", ReservoirPortId.Drain),
            ]),
            new PipeConfiguration([
                new PortConfiguration("B3", ThreeOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("B2", ThreeOnTwoChamberPortId.Exhaust),
            ]),

            // Second reservoir drainer (B2) -> First reservoir drainer (B1) && Second reservoir (K2)
            new PipeConfiguration([
                new PortConfiguration("B2", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K2", ReservoirPortId.Drain),
            ]),
            new PipeConfiguration([
                new PortConfiguration("B2", ThreeOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("B1", ThreeOnTwoChamberPortId.Exhaust),
            ]),

            // First reservoir drainer (B1) -> Output switcher (W1) && First reservoir (K1)
            new PipeConfiguration([
                new PortConfiguration("B1", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("K1", ReservoirPortId.Drain),
            ]),
            new PipeConfiguration([
                new PortConfiguration("B1", ThreeOnTwoChamberPortId.ManagedPort),
                new PortConfiguration("W1", ThreeOnTwoChamberPortId.ManagedPort),
            ]),

            // Output switcher (W1) -> Outputs (NHW, HW)
            new PipeConfiguration([
                new PortConfiguration("W1", ThreeOnTwoChamberPortId.Air),
                new PortConfiguration("NHWOutput", SystemOutputPortId.Input),
            ]),
            new PipeConfiguration([
                new PortConfiguration("W1", ThreeOnTwoChamberPortId.Exhaust),
                new PortConfiguration("HWOutput", SystemOutputPortId.Input),
            ]),
        ];
    }
}