using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Models;

namespace Frontend.Renderables;

public class ContainerRenderable<T>(T model, int size, double x, double y) : IRenderableComponent<T> where T : IContainer
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public T Model { get; init; } = model;
    public int Size { get; init; } = size;
    public double X { get; init; } = x;
    public double Y { get; init; } = y;
}