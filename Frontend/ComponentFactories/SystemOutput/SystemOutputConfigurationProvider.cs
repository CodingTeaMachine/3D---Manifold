namespace Frontend.ComponentFactories.SystemOutput;

public class SystemOutputConfigurationProvider : ISystemOutputConfigurationProvider
{
    public IEnumerable<SystemOutputConfiguration> GetConfigurations()
    {
        return
        [
            new SystemOutputConfiguration
            {
                Id = "NHWOutput",
                X = 10,
                Y = 480
            },
            
            new SystemOutputConfiguration
            {
                Id = "HWOutput",
                X = 10,
                Y = 540
            },

        ];
    }
}