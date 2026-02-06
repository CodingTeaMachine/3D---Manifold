using System.Windows.Input;
using Backend.Parts;
using Backend.ThreeOnTwoPneumaticValve;
using Frontend.ViewModel;

namespace Frontend.ViewModels;

public class ThreeOnTwoPneumaticValveViewModel : BaseViewModel
{
    private readonly ThreeOnTwoPneumaticValve _valve;
    
    public ThreeOnTwoPneumaticValveViewModel(ThreeOnTwoPneumaticValve model)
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