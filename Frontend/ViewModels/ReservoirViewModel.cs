using Backend.StandaloneComponents;

namespace Frontend.ViewModels;

public class ReservoirViewModel(Reservoir model) : BaseViewModel
{
    private readonly Reservoir _value = model;
}