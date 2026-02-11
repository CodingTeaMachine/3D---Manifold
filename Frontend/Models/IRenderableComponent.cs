using Backend.Parts.Components;

namespace Frontend.Models;

public interface IRenderableComponent<T> where T : IComponent
{
    public Guid RenderId { get; init; }
    public T Model { get;  init; }
    public int Size { get; init; }
    public double X { get; set; }
    public double Y { get; set; }

    public void UpdatePosition(double newX, double newY);
}