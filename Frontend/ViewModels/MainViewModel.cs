using System.Collections.ObjectModel;
using Backend.StandaloneComponents;
using Backend.ThreeOnTwoPneumaticValve;
using Backend.TwoOnTwoPneumaticValve;
using Frontend.Constants;

namespace Frontend.ViewModels;

public class MainViewModel : BaseViewModel
{
    
    public ObservableCollection<ValveViewModel> Valves { get; } = [];
    
    public MainViewModel()
    {
        var a1ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 450, 450, ValveOrientation.Vertical);
        Valves.Add(a1ViewModel);
        
        var a2ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 750, 450, ValveOrientation.Vertical);
        Valves.Add(a2ViewModel);
        
        var a3ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 1050, 450, ValveOrientation.Vertical);
        Valves.Add(a3ViewModel);
        
        var b1ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 300, 250, ValveOrientation.Vertical);
        Valves.Add(b1ViewModel);
        
        var b2ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 600, 250, ValveOrientation.Vertical);
        Valves.Add(b2ViewModel);
        
        var b3ViewModel = new ValveViewModel(new ThreeOnTwoPneumaticValve(), 900, 250, ValveOrientation.Vertical);
        Valves.Add(b3ViewModel);

        var p1ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve(), 480, 820, ValveOrientation.Horizontal);
        Valves.Add(p1ViewModel);
        
        var p2ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve(), 780, 820, ValveOrientation.Horizontal);
        Valves.Add(p2ViewModel);
        
        var p3ViewModel = new ValveViewModel(new TwoOnTwoPneumaticValve(), 1080, 820, ValveOrientation.Horizontal);
        Valves.Add(p3ViewModel);

        
        foreach (var v in Valves)
        {
            v.AddRender();
        }
        
        // <Rectangle x:Name="ReservoirPlaceholder1" Canvas.Left="450" Canvas.Top="20" Width="80" Height="160" Fill="White" Stroke="Black" StrokeThickness="2"/>
        // <Rectangle x:Name="ReservoirPlaceholder2" Canvas.Left="750" Canvas.Top="20" Width="80" Height="160" Fill="White" Stroke="Black" StrokeThickness="2"/>
        // <Rectangle x:Name="ReservoirPlaceholder3" Canvas.Left="1050" Canvas.Top="20" Width="80" Height="160" Fill="White" Stroke="Black" StrokeThickness="2"/>
        //
        // <valves:TwoOnTwoPneumaticValveUC x:Name="InputValve1" Canvas.Left="370" Canvas.Top="700" DataContext="{Binding TwoOnTwoPneumaticValves[0]}"/>
        // <valves:TwoOnTwoPneumaticValveUC x:Name="InputValve2" Canvas.Left="670" Canvas.Top="700" DataContext="{Binding TwoOnTwoPneumaticValves[1]}"/>
        // <valves:TwoOnTwoPneumaticValveUC x:Name="InputValve3" Canvas.Left="970" Canvas.Top="700" DataContext="{Binding TwoOnTwoPneumaticValves[2]}"/>

    }
}