using System.Collections.ObjectModel;
using Backend.Parts;
using Backend.Resources;
using Backend.ThreeOnTwoPneumaticValve;
using Backend.TwoOnTwoPneumaticValve;
using Frontend.Constants;
using Frontend.Renderables;

namespace Frontend.ViewModels;

public class MainViewModel : BaseViewModel
{
    public List<IRenderableViewModel> Components { get; } = [];
    
    public MainViewModel()
    {
        // Reservoir fillers
        var a1ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("a1"), 450, 450, ValveOrientation.Vertical);
        Components.Add(a1ViewModel);
        
        var a2ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("a2"), 750, 450, ValveOrientation.Vertical);
        Components.Add(a2ViewModel);
        
        var a3ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("a3"), 1050, 450, ValveOrientation.Vertical);
        Components.Add(a3ViewModel);
        
        // Reservoir drainers
        
        var b1ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("b1"), 300, 250, ValveOrientation.Vertical);
        Components.Add(b1ViewModel);
        
        var b2ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("b2"), 600, 250, ValveOrientation.Vertical);
        Components.Add(b2ViewModel);
        
        var b3ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("b3"), 900, 250, ValveOrientation.Vertical);
        Components.Add(b3ViewModel);
        
        // Manifold output switcher
        
        var w1ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve("w1"), 100, 400, ValveOrientation.Vertical);
        Components.Add(w1ViewModel);

        // Input switchers

        var p1ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve("p1"), 300, 750, ValveOrientation.Horizontal);
        Components.Add(p1ViewModel);
        
        var p2ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve("p2"), 600, 750, ValveOrientation.Horizontal);
        Components.Add(p2ViewModel);
        
        var p3ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve("p3"), 900, 750, ValveOrientation.Horizontal);
        Components.Add(p3ViewModel);
        
        // Reservoirs

        var k1ViewModel = new ReservoirViewModel(new Reservoir("k1"), 400, 10);
        Components.Add(k1ViewModel);
        
        var k2ViewModel = new ReservoirViewModel(new Reservoir("k2"), 700, 10);
        Components.Add(k2ViewModel);

        var k3ViewModel = new ReservoirViewModel(new Reservoir("k3"), 1000, 10);
        Components.Add(k3ViewModel);
        
        // Inputs
        var airInputViewModel = new SystemInputViewModel(new SystemInput("air", new Air()), 400, 900);
        Components.Add(airInputViewModel);
        
        var alcoholInputViewModel = new SystemInputViewModel(new SystemInput("alcohol", new Alcohol()), 700, 900);
        Components.Add(alcoholInputViewModel);
        
        var waterInputViewModel = new SystemInputViewModel(new SystemInput("water", new Water()), 1000, 900);
        Components.Add(waterInputViewModel);
        
        // Outputs
        var nhwOutputViewModel = new SystemOutputViewModel(new SystemOutput("nhw"), 10, 480);
        Components.Add(nhwOutputViewModel);
        
        var hwOutputViewModel = new SystemOutputViewModel(new SystemOutput("hw"), 10, 540);
        Components.Add(hwOutputViewModel);
        
        
        foreach (var v in Components)
        {
            v.AddToRender();
        }
    }
}