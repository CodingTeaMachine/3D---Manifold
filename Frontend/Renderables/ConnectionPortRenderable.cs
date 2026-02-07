using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public class ConnectionPortRenderable(ConnectionPort model, double x, double y, int size) : IRenderableComponent<ConnectionPort>
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public ConnectionPort Model { get; init; } = model;
    public int Size { get; init; } = size;
    public double X { get; init; } = x;
    public double Y { get; init; } = y;
}