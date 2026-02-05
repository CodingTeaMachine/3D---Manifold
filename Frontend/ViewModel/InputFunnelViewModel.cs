using Backend.StandaloneComponents;

namespace Frontend.ViewModel;

public class InputFunnelViewModel(InputFunnel model) : BaseViewModel
{
    private readonly InputFunnel _valve = model;
}