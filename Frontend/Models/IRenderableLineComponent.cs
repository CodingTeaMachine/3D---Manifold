using Backend.Parts.Components;

namespace Frontend.Models;

public interface IRenderableLineComponent<T> where T : IComponent
{
    public Guid RenderId { get; init; }
    public T Model { get;  init; }
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }
}