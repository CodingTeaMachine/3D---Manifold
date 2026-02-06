using System.Collections.ObjectModel;
using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Frontend.Constants;
using Frontend.Renderers;

namespace Frontend.ViewModels;

public class ChamberViewModel : BaseViewModel
{
    private double _x;
    private double _y;
    private readonly Chamber _chamber;
    
    public double X
    {
        get => _x;
        set
        {
            if (_x == value) return;
            
            _x = value;
            Build();
            OnPropertyChanged();
        }
    }

    public double Y
    {
        get => _y;
        set
        {
            if (_y == value) return;
            
            _y = value;
            Build();
            OnPropertyChanged();
        }
    }
    
    public double Size { get; } = 80;

    public ObservableCollection<ConnectionPortViewModel> Ports { get; set; } = [];
    public ObservableCollection<PipeViewModel> InternalPipeConnections { get; } = [];
    public ObservableCollection<Point> ClosedPorts { get; } = [];

    public ChamberViewModel(Chamber chamber, double x, double y)
    {
        _x = x;
        _y = y;
        _chamber = chamber;
    }
    
    public ChamberViewModel(Chamber chamber)
    {
        _chamber = chamber;
    }

    public void Build()
    {
        var result = new ChamberRenderer(_x, _y, Size).Render(_chamber);
        result.Ports.ToList().ForEach(Ports.Add);
        result.InternalPipeConnections.ToList().ForEach(InternalPipeConnections.Add);
        result.ClosedPorts.ToList().ForEach(ClosedPorts.Add);

    }
    
}