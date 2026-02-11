using Backend.Parts;
using Backend.Parts.Reservoir;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class ReservoirViewModel(Reservoir reservoir, double x = 0, double y = 0, int size = 180) : ContainerViewModel(reservoir, x, y, size)
{
    public override void OnClick()
    {
        throw new NotImplementedException();
    }
}