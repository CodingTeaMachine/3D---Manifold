using Backend.Parts;
using Frontend.Models;

namespace Frontend.Renderables;

public class PipeRenderable : IRenderableComponent<Pipe>
{
    public PipeRenderable(Pipe pipe, ConnectionPortRenderable startPoint, ConnectionPortRenderable endPort)
    {
        pipe.SetStartPort(startPoint.Model);
        pipe.SetEndPort(endPort.Model);
        
        Model = pipe;
    }

    public Guid RenderId { get; init; } = Guid.NewGuid();
    public Pipe Model { get; init; }
    
    // Not applicable for pipes
    public int Size { get; init; } = 0;
    public double X { get; set; } = 0f;
    public double Y { get; set; } = 0f;
    
    public void UpdatePosition(double newX, double newY)
    {
        if (X == newX && Y == newY) return;

        X = newX;
        Y = newY;
    }
}