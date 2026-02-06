using System.Collections.ObjectModel;
using Backend.StandaloneComponents;
using Backend.ThreeOnTwoPneumaticValve;
using Backend.TowOnTwoPneumaticValve;

namespace Frontend.ViewModels;

public class MainViewModel : BaseViewModel
{
    
    public ObservableCollection<ChamberViewModel> Chambers { get; } = [];
    
    public MainViewModel()
    {
        
        var angledChamber = new AngledChamber();
        var chamber1 = new ChamberViewModel(angledChamber, 100.0, 100.0);
        chamber1.Build();
        Chambers.Add(chamber1);
    }
}