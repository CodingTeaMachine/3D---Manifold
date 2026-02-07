using System.Collections.ObjectModel;
using Frontend.Constants;

namespace Frontend.ViewModels;

public interface IValveViewModel
{
    public ObservableCollection<ChamberViewModel> Chambers { get; }
    public ValveOrientation Orientation { get; init; }
}