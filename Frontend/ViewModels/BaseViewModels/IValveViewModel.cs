using System.Collections.ObjectModel;
using Frontend.Constants;

namespace Frontend.ViewModels.BaseViewModels;

public interface IValveViewModel
{
    public ChamberViewModel ActiveChamber { get; }
    public ObservableCollection<ChamberViewModel> Chambers { get; }
    public ValveOrientation Orientation { get; init; }
}