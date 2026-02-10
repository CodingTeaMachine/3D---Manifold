using Frontend.Renderables;

namespace Frontend.ViewModels.BaseViewModels;

public interface IConnectionViewModel
{
    public ConnectionPortRenderable GetPortById(string id);
}