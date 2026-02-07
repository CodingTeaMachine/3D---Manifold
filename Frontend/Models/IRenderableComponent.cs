using Backend.Parts.Components;

namespace Frontend.Models;

public interface IRenderableComponent<T> where T : IComponent
{
    public Guid RenderId { get; init; }
    public T Model { get;  init; }
    public int Size { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
}