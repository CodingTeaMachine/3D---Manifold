using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ComponentRegistry;

public interface IComponentRegistry
{
    void Register(string id, IRenderableViewModel viewModel);
    IRenderableViewModel Get(string id);
    T Get<T>(string id) where T : IRenderableViewModel;
}