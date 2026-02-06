using Backend.StandaloneComponents;

namespace Frontend.ViewModels;

public class InputFunnelViewModel(InputFunnel model) : BaseViewModel
{
    private readonly InputFunnel _valve = model;
}