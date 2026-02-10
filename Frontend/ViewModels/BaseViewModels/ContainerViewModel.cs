using Backend.Parts.Components;
using Frontend.Calculators;
using Frontend.Renderables;

namespace Frontend.ViewModels.BaseViewModels;

public class ContainerViewModel(IContainer container, double x = 0, double y = 0, int size = 80) : BaseViewModel, IRenderableViewModel, IConnectionViewModel
{
    public string Id { get; } = container.Id;
    public double X { get; init; } = x;
    public double Y { get; init; } = y;
    public int Size { get; init; } = size;
    public IContainer Container { get; private set; } = container;
    
    public List<ConnectionPortRenderable> Ports { get; set; } = [];
    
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
        return Ports.ToList().First(port => port.Model.Id == id);
    }}