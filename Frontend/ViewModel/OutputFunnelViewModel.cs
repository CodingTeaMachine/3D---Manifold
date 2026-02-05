using Backend.StandaloneComponents;

namespace Frontend.ViewModel;

public class OutputFunnelViewModel(OutputFunnel model) : BaseViewModel
{
    private readonly OutputFunnel _valve = model;
}