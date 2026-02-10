using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ComponentRegistry;

public class ComponentRegistry : IComponentRegistry
{
    private readonly Dictionary<string, IRenderableViewModel> _components = new();
    
    public void Register(string id, IRenderableViewModel viewModel)
    {
        _components.Add(id, viewModel);
    }

    public IRenderableViewModel Get(string id)
    {
        return !_components.TryGetValue(id, out IRenderableViewModel? value) 
            ? throw new KeyNotFoundException($"The requested component {id} was not found.") 
            : value;
    }

    public T Get<T>(string id) where T : IRenderableViewModel
    {
        var component = Get(id);
        
        return component is not T typedComponent 
            ? throw new InvalidCastException($"The requested component is not of type {typeof(T)}") 
            : typedComponent;
    }
}