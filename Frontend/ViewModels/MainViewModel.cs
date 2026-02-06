using System.Collections.ObjectModel;
using Backend.StandaloneComponents;
using Backend.ThreeOnTwoPneumaticValve;
using Backend.TowOnTwoPneumaticValve;

namespace Frontend.ViewModels;

public class MainViewModel : BaseViewModel
{

    // public List<ThreeOnTwoPneumaticValveViewModel> ThreeOnTwoPneumaticValves { get; } = [];
    // public List<TwoOnTwoPneumaticValveViewModel> TwoOnTwoPneumaticValves { get; } = [];
    //
    // public List<InputFunnelViewModel> InputFunnels { get; } = [];
    // public List<OutputFunnelViewModel> OutputFunnels { get; } = [];
    // public List<ReservoirViewModel> Reservoirs { get; } = [];

    public ObservableCollection<ChamberViewModel> Chambers { get; } = [];
    
    public MainViewModel()
    {

        // for (int i = 0; i < 7; i++)
        // {
        //     var newVal = new ThreeOnTwoPneumaticValve();
        //     
        //     ThreeOnTwoPneumaticValves.Add(new ThreeOnTwoPneumaticValveViewModel(newVal));
        // }
        //
        // for (int i = 0; i < 3; i++)
        // {
        //     var newVal = new TwoOnTwoPneumaticValve();
        //     TwoOnTwoPneumaticValves.Add(new TwoOnTwoPneumaticValveViewModel(newVal));
        // }
        //
        // for (int i = 0; i < 3; i++)
        // {
        //     var newVal = new InputFunnel();
        //     InputFunnels.Add(new InputFunnelViewModel(newVal));
        // }
        //
        // for (int i = 0; i < 2; i++)
        // {
        //     var newVal = new OutputFunnel();
        //     OutputFunnels.Add(new OutputFunnelViewModel(newVal));
        // }
        //
        // for (int i = 0; i < 3; i++)
        // {
        //     var newVal = new Reservoir();
        //     Reservoirs.Add(new ReservoirViewModel(newVal));
        // }
        
        var angledChamber = new AngledChamber();
        var chamber1 = new ChamberViewModel(angledChamber, 100.0, 100.0);
        chamber1.Build();
        Chambers.Add(chamber1);
    }
}