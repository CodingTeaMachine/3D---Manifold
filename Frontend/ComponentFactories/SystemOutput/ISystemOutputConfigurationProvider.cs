namespace Frontend.ComponentFactories.SystemOutput;

public interface ISystemOutputConfigurationProvider
{
    IEnumerable<SystemOutputConfiguration> GetConfigurations();
}