using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Backend.Constants;
using Backend.Events;
using Backend.Parts;
using Backend.Parts.Components;
using Backend.Resources;
using Frontend.Commands;
using Frontend.Constants;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class ValveViewModel : BaseViewModel , IRenderableViewModel, IValveViewModel, IConnectionViewModel
{
    public ChamberViewModel? ActiveChamber
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            OnPropertyChanged(nameof(ActiveChamber));
            OnPropertyChanged(nameof(OrderedChambers));
        }
    }

    public ICommand ToggleChamberCommand { get; }

    public string Id { get; }
    public int Size { get; init; } = 80;
    private bool IsMirroredValve { get; init; }
    
    public ObservableCollection<ChamberViewModel> Chambers { get; set; } = [];
    
    public IEnumerable<ChamberViewModel> OrderedChambers
    {
        get
        {
            if (ActiveChamber == null)
                return Chambers;

            return IsMirroredValve 
                ? Chambers.OrderByDescending(c => c == ActiveChamber)  
                : Chambers.OrderBy(c => c == ActiveChamber);
        }
    }
    public ValveOrientation Orientation { get; init; }

    private IEventBus EventBus { get; init; }
    
    private readonly IValve _valve;
    
    public ValveViewModel(IValve model, IEventBus eventBus, double x, double y, ValveOrientation orientation = ValveOrientation.Vertical) : base(x, y)
    {
        X = x;
        Y = y;
        Id = model.Id;
        Orientation = orientation;
        IsMirroredValve = model.IsMirroredValve;
        EventBus = eventBus;
        
        _valve = model;
        
        ToggleChamberCommand = new RelayCommand(ToggleChamber);
        
        var chamberList = _valve.Chambers.ToList();
        var activeId = _valve.GetActiveChamber().Id;
        
        for (int i = 0; i < chamberList.Count; i++)
        {
            var chamber = chamberList[i];
            var chamberPosition = GetChamberPosition(i);
            
            var newChamberViewModel = new ChamberViewModel(chamber, eventBus, chamberPosition.X, chamberPosition.Y, Size);
            newChamberViewModel.IsActive = newChamberViewModel.IsChamberById(activeId);
            Chambers.Add(newChamberViewModel);

            if (newChamberViewModel.IsActive)
            {
                ActiveChamber = newChamberViewModel;
            }
        }
        
    }

    private void ToggleChamber()
    {
        ToggleChamberEvent toggleChamberEvent = _valve.ToggleActiveChamber();

        CopyOldChamberStateToNewActiveChamber(toggleChamberEvent);
        
        SyncActiveChamber();
    }
    
    private void SyncActiveChamber()
    {
        var activeId = _valve.GetActiveChamber().Id;
        
        ActiveChamber = Chambers.First(c => c.IsChamberById(activeId));
        UpdateChamberPositions();
    }

    public void AddToRender()
    {
        foreach (var chamberViewModel in Chambers)
        {
            chamberViewModel.AddToRender();
        }
    }

    private void UpdateChamberPositions()
    {
        var chamberList = OrderedChambers.ToList();
        
        for (int i = 0; i < chamberList.Count; i++)
        {
            var chamber = chamberList[i];
            var chamberPosition = GetChamberPosition(i);
            
            chamber.UpdatePosition(chamberPosition.X, chamberPosition.Y);
            chamber.IsActive = chamber == ActiveChamber;
        }
    }

    public ConnectionPortRenderable GetPortById(string id)
    {
        return ActiveChamber!.GetPortById(id);
    }

    private Point GetChamberPosition(int chamberIdx)
    {
        var chamberX = Orientation == ValveOrientation.Horizontal 
            ? X + Size * chamberIdx
            : X + 0;
            
        var chamberY = Orientation == ValveOrientation.Horizontal 
            ? Y + 0
            : Y + Size * chamberIdx;
        
        return new  Point(chamberX, chamberY);
    }

    private void CopyOldChamberStateToNewActiveChamber(ToggleChamberEvent toggleChamberEvent)
    {
        var oldChamber = _valve.Chambers.ToList()[toggleChamberEvent.PreviousChamberIdx];
        var newChamber = _valve.Chambers.ToList()[toggleChamberEvent.ActiveChamberIdx];
        
        oldChamber.Ports.ForEach(p =>
        {
            var movePipeEvent = new MovePipeConnectionEvent(p, newChamber.Ports.First(np => np.Id == p.Id));
            
            EventBus.Publish(movePipeEvent);
        });

        var oldChamberViewModel = Chambers.First(c => c.Id == oldChamber.Id);
        var newChamberViewModel = Chambers.First(c => c.Id == newChamber.Id);

        newChamberViewModel.CopyPressureValuesFromOtherChamber(oldChamberViewModel);
        oldChamberViewModel.ResetPressureValues();
    }
}