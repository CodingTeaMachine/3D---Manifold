using System.Windows.Input;
using Backend.Parts;
using Backend.TowOnTwoPneumaticValve;
using Frontend.ViewModel;

namespace Frontend.ViewModels;

public class TwoOnTwoPneumaticValveViewModel : BaseViewModel
{
    private readonly TwoOnTwoPneumaticValve _valve;
    public TwoOnTwoPneumaticValveViewModel(TwoOnTwoPneumaticValve model)
    {
        _valve = model;
        ChangeValveStateCommand = new RelayCommand(_valve.ToggleActiveChamber);
    }

    public Chamber ActiveChamber
    {
        get => _valve.GetActiveChamber();
        private set => _valve.ToggleActiveChamber();
    }
    
    public ICommand ChangeValveStateCommand { get; }
}