using Backend.Resources;

namespace Frontend.ComponentFactories.SystemInput;

public class SystemInputConfigurationProvider : ISystemInputConfigurationProvider
{
    public IEnumerable<SystemInputConfiguration> GetConfigurations()
    {
        return
        [
            new SystemInputConfiguration
            {
                Id = "AirInput",
                X = 300,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Air
            },
            
            new SystemInputConfiguration
            {
                Id = "WaterInput",
                X = 600,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Water
            },
            
            new SystemInputConfiguration
            {
                Id = "AlcoholInput",
                X = 900,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Alcohol
            },
        ];
    }
}