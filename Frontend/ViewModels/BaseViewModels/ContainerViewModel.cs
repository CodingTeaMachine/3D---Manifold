using System.Windows.Input;
using Backend.Parts.Components;
using Frontend.Calculators;
using Frontend.Commands;
using Frontend.Renderables;

namespace Frontend.ViewModels.BaseViewModels;

public abstract class ContainerViewModel : BaseViewModel, IRenderableViewModel, IConnectionViewModel
{
    public ContainerViewModel(IContainer container, double x = 0, double y = 0, int size = 80) : base(x, y)
    {
        Id = container.Id;
        Size = size;
        Container = container;

        ContainerClickedCommand = new RelayCommand(OnClick);
    }

    public string Id { get; }
    public int Size { get; init; }
    public IContainer Container { get; private set; }
    public ICommand? ContainerClickedCommand { get; } 
    public abstract void OnClick();
    
    public string Color => Container.ContainedResourceConfiguration.Color;

    public List<ConnectionPortRenderable> Ports { get; set; } = [];
    
    public virtual bool IsActive
    {
        get => false;
        set { }
    }

    public void AddToRender()
    {
        ContainerRenderable<IContainer> chamberRenderable = new(Container, Size, X, Y);

        var ports = new ConnectionPortRenderCalculator<IContainer>(chamberRenderable).Calculate();
        var connectionPortRenderables = ports as ConnectionPortRenderable[] ?? ports.ToArray();
        connectionPortRenderables.ToList().ForEach(Ports.Add);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <exception cref="InvalidOperationException"></exception>
    /// <returns></returns>
    public ConnectionPortRenderable GetPortById(string id)
    {
        return Ports.First(port => port.Model.Id == id);
    }


}