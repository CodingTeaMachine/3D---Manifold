using Backend.Parts;
using Backend.Parts.SystemInput;
using Frontend.ViewModels.BaseViewModels;


namespace Frontend.ViewModels;

public class SystemInputViewModel(SystemInput input, double x = 0, double y = 0, int size = 40)
    : ContainerViewModel(input, x, y, size)
{
}