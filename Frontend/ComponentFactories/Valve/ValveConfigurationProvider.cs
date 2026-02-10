using Backend.Parts.ThreeOnTwoPneumaticMirroredValve;
using Backend.Parts.ThreeOnTwoPneumaticValve;
using Backend.Parts.TwoOnTwoPneumaticValve;
using Frontend.Constants;

namespace Frontend.ComponentFactories.Valve;

public class ValveConfigurationProvider : IValveConfigurationProvider
{
    public IEnumerable<ValveConfiguration> GetConfigurations()
    {
        return
        [
            // Reservoir fillers
            new ValveConfiguration
            {
                Id = "A1",
                X = 450,
                Y = 450,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticValve)
            },
            new ValveConfiguration
            {
                Id = "A2",
                X = 750,
                Y = 450,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticValve)
            },
            new ValveConfiguration
            {
                Id = "A3",
                X = 1050,
                Y = 450,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticValve)
            },
            
            // Reservoir drainers
            
            new ValveConfiguration
            {
                Id = "B1",
                X = 300,
                Y = 250,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticMirroredValve)
            },
            new ValveConfiguration
            {
                Id = "B2",
                X = 600,
                Y = 250,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticMirroredValve)
            },
            new ValveConfiguration
            {
                Id = "B3",
                X = 900,
                Y = 250,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticMirroredValve)
            },
            
            // Output switcher
            new ValveConfiguration
            {
                Id = "W1",
                X = 100,
                Y = 400,
                Orientation = ValveOrientation.Vertical,
                ValveType = typeof(ThreeOnTwoPneumaticValve)
            },
            
            // Input switchers
            
            new ValveConfiguration
            {
                Id = "P1",
                X = 200,
                Y = 750,
                Orientation = ValveOrientation.Horizontal,
                ValveType = typeof(TwoOnTwoPneumaticValve)
            },
            
            new ValveConfiguration
            {
                Id = "P2",
                X = 500,
                Y = 750,
                Orientation = ValveOrientation.Horizontal,
                ValveType = typeof(TwoOnTwoPneumaticValve)
            },
            
            new ValveConfiguration
            {
                Id = "P3",
                X = 800,
                Y = 750,
                Orientation = ValveOrientation.Horizontal,
                ValveType = typeof(TwoOnTwoPneumaticValve)
            },
        ];
    }
}