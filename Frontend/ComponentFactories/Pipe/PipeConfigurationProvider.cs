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
            new PipeConfiguration
            {
                FromComponentId = "AirInput",
                ToComponentId = "P1",
                FromComponentPortId = SystemInputPortId.Input,
                ToComponentPortId = TwoOnTwoChamberPortId.Air,
            },
            new PipeConfiguration
            {
                FromComponentId = "WaterInput",
                ToComponentId = "P2",
                FromComponentPortId =  SystemInputPortId.Input,
                ToComponentPortId = TwoOnTwoChamberPortId.Air,
            },
            new PipeConfiguration
            {
                FromComponentId = "AlcoholInput",
                ToComponentId = "P3",
                FromComponentPortId =  SystemInputPortId.Input,
                ToComponentPortId = TwoOnTwoChamberPortId.Air,
            },
            
            // Input valves (P1, P2, P3) -> Third reservoir filler (A3)
            new PipeConfiguration
            {
                FromComponentId = "P1",
                ToComponentId = "A3",
                FromComponentPortId = TwoOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            new PipeConfiguration
            {
                FromComponentId = "P2",
                ToComponentId = "A3",
                FromComponentPortId = TwoOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            new PipeConfiguration
            {
                FromComponentId = "P3",
                ToComponentId = "A3",
                FromComponentPortId = TwoOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            // Third reservoir filler (A3) -> Third Reservoir (K2) && Second reservoir filler (A2)
            new PipeConfiguration
            {
                FromComponentId = "A3",
                ToComponentId = "K3",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Fill,
            },
            new PipeConfiguration
            {
                FromComponentId = "A3",
                ToComponentId = "A2",
                FromComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            // Second reservoir filler (A2) -> Second Reservoir (K2) && Fist reservoir filler (A1)
            new PipeConfiguration
            {
                FromComponentId = "A2",
                ToComponentId = "K2",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Fill,
            },
            new PipeConfiguration
            {
                FromComponentId = "A2",
                ToComponentId = "A1",
                FromComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            // First reservoir filler (A1) -> First Reservoir (K1) && Output switcher (W1)
            new PipeConfiguration
            {
                FromComponentId = "A1",
                ToComponentId = "K1",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Fill,
            },
            new PipeConfiguration
            {
                FromComponentId = "A1",
                ToComponentId = "W1",
                FromComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            // Third reservoir drainer (B3)  -> Second reservoir drainer (B2) && Third reservoir (K3)
            new PipeConfiguration
            {
                FromComponentId = "B3",
                ToComponentId = "K3",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Drain,
            },
            new PipeConfiguration
            {
                FromComponentId = "B3",
                ToComponentId = "B2",
                FromComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
            },
            
            // Second reservoir drainer (B2)  -> First reservoir drainer (B1) && Second reservoir (K2)
            new PipeConfiguration
            {
                FromComponentId = "B2",
                ToComponentId = "K2",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Drain,
            },
            new PipeConfiguration
            {
                FromComponentId = "B2",
                ToComponentId = "B1",
                FromComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
            },
            
            // First reservoir drainer (B1) -> Output switcher (W1) && First reservoir (K1)
            new PipeConfiguration
            {
                FromComponentId = "B1",
                ToComponentId = "K1",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = ReservoirPortId.Drain,
            },
            new PipeConfiguration
            {
                FromComponentId = "B1",
                ToComponentId = "W1",
                FromComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
                ToComponentPortId = ThreeOnTwoChamberPortId.ManagedPort,
            },
            
            // Output switcher (W1) -> Outputs (NHW, HW)
            new PipeConfiguration
            {
                FromComponentId = "W1",
                ToComponentId = "NHWOutput",
                FromComponentPortId = ThreeOnTwoChamberPortId.Air,
                ToComponentPortId = SystemOutputPortId.Input,
            },
            new PipeConfiguration
            {
                FromComponentId = "W1",
                ToComponentId = "HWOutput",
                FromComponentPortId = ThreeOnTwoChamberPortId.Exhaust,
                ToComponentPortId = SystemOutputPortId.Input,
            },
        ];
    }
}