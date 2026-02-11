using System.Windows;
using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public class InternalConnectionRenderable(InternalConnection model, Point point1, Point point2) : BaseRenderableLine(point1.X, point1.Y, point2.X, point2.Y), IRenderableLineComponent<InternalConnection>
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public InternalConnection Model { get; init; } = model;
}