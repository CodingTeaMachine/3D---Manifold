using System.Collections.ObjectModel;
using Backend.Parts;
using Frontend.Constants;
namespace Frontend.ViewModels;

public class ValveViewModel : BaseViewModel , IRenderableViewModel, IValveViewModel
{
    public double X { get; init; }
    public double Y { get; init; }
    public int Size { get; init; } = 80;

    public ObservableCollection<ChamberViewModel> Chambers { get; } = [];
    public ValveOrientation Orientation { get; init; }

    private readonly Valve _valve;
    
    public ValveViewModel(Valve model, double x, double y, ValveOrientation orientation =  ValveOrientation.Vertical)
    {
        X = x;
        Y = y;
        Orientation = orientation;
        
        _valve = model;

        var chamberList = model.Chambers.ToList();
        for (int i = 0; i < chamberList.Count; i++)
        {
            var chamberX = Orientation == ValveOrientation.Horizontal 
                ? X + Size * i
                : X + 0;
            
            var chamberY = Orientation == ValveOrientation.Horizontal 
                ? Y + 0
                : Y + Size * i;
            
            var newChamberViewModel = new ChamberViewModel(chamberList[i], chamberX, chamberY, Size);
            Chambers.Add(newChamberViewModel);
        }
    }

    public void AddToRender()
    {
        foreach (var chamberViewModel in Chambers)
        {
            chamberViewModel.AddToRender();
        }
    }
    
}