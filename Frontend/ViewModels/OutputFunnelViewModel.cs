using Backend.StandaloneComponents;

namespace Frontend.ViewModels;

public class OutputFunnelViewModel(OutputFunnel model) : BaseViewModel
{
    private readonly OutputFunnel _valve = model;
}