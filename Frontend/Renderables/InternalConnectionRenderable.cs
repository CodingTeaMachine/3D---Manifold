using System.Windows;
using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public class InternalConnectionRenderable(InternalConnection model, Point point1, Point point2) : IRenderableLineComponent<InternalConnection>
{
    public Guid RenderId { get; init; } = Guid.NewGuid();
    public InternalConnection Model { get; init; } = model;
    public double X1 { get; init; } = point1.X;
    public double Y1 { get; init; } = point1.Y;
    public double X2 { get; init; } = point2.X;
    public double Y2 { get; init; } = point2.Y;
}