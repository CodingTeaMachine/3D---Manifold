namespace Frontend.ComponentFactories.SystemOutput;

public class SystemOutputConfigurationProvider : ISystemOutputConfigurationProvider
{
    public IEnumerable<SystemOutputConfiguration> GetConfigurations()
    {
        return
        [
            new SystemOutputConfiguration
            {
                Id = "NHW Output",
                X = 10,
                Y = 480
            },
            
            new SystemOutputConfiguration
            {
                Id = "HW Output",
                X = 10,
                Y = 540
            },

        ];
    }
}