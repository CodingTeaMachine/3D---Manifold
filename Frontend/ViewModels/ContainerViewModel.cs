using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Calculators;
using Frontend.Renderables;

namespace Frontend.ViewModels;

public class ContainerViewModel(IContainer container, double x = 0, double y = 0, int size = 80) : BaseViewModel, IRenderableViewModel
{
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
    
}