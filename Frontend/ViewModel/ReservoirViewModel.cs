using Backend.StandaloneComponents;

namespace Frontend.ViewModel;

public class ReservoirViewModel(Reservoir model) : BaseViewModel
{
    private readonly Reservoir _value = model;
}