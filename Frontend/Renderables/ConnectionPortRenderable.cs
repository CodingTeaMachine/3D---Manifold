
using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public sealed class ConnectionPortRenderable(ConnectionPort model, double x, double y, int size) : BaseRenderable(x, y), IRenderableComponent<ConnectionPort>
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public ConnectionPort Model { get; init; } = model;
    public int Size { get; init; } = size;
}