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
                Id = "Air Input",
                X = 300,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Air
            },
            
            new SystemInputConfiguration
            {
                Id = "Alcohol Input",
                X = 600,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Alcohol
            },
            
            new SystemInputConfiguration
            {
                Id = "Water Input",
                X = 900,
                Y = 900,
                ResourceConfiguration =  ResourceConfigurations.Water
            },
        ];
    }
}