using Frontend.ComponentFactories.SystemOutput;
using Frontend.ViewModels;

namespace Frontend.ComponentFactories.Pipe;

public interface IPipeComponentFactory
{
    PipeViewModel Create(PipeConfiguration config);
}