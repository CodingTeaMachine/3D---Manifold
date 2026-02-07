using Backend.Parts.Components;

namespace Frontend.Models;

public interface IRenderableLineComponent<T> where T : IComponent
{
    public Guid RenderId { get; init; }
    public T Model { get;  init; }
    public double X1 { get; init; }
    public double Y1 { get; init; }
    public double X2 { get; init; }
    public double Y2 { get; init; }
}