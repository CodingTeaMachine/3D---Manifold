using System.Collections.ObjectModel;
using Backend.Parts;
using Frontend.Constants;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class ValveViewModel : BaseViewModel , IRenderableViewModel, IValveViewModel, IConnectionViewModel
{
    public ChamberViewModel ActiveChamber => Chambers.First(c => c.IsChamberByName(_valve.GetActiveChamber().Id));

    public string Id { get; }
    public double X { get; init; }
    public double Y { get; init; }
    public int Size { get; init; } = 80;

    public ObservableCollection<ChamberViewModel> Chambers { get; } = [];
    public ValveOrientation Orientation { get; init; }

    private readonly IValve _valve;
    
    public ValveViewModel(IValve model, double x, double y, ValveOrientation orientation = ValveOrientation.Vertical)
    {
        X = x;
        Y = y;
        Id = model.Id;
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

    public ConnectionPortRenderable GetPortById(string id)
    {
        return ActiveChamber.GetPortById(id);
    }
}