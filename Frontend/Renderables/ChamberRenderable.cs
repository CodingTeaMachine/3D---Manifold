using System.ComponentModel;
using System.Runtime.CompilerServices;
using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public class ChamberRenderable(Chamber model, int size, double x, double y) : BaseRenderable(x, y), IRenderableComponent<Chamber>
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public Chamber Model { get; init; } = model;
    public int Size { get; init; } = size;
}