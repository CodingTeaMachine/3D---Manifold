using Backend.Constants;
using Frontend.Constants;
using Frontend.Renderables;

namespace Frontend.Calculators;

public class NoInternalConnectionRenderCalculator(IEnumerable<ConnectionPortRenderable> portsWithoutInternalConnections) : IRenderCalculator<IEnumerable<PointRenderable>>
{
    public IEnumerable<PointRenderable> Calculate()
    {
        return portsWithoutInternalConnections.Select(Build);
    }

    private static PointRenderable Build(ConnectionPortRenderable port)
    {
        double differenceBetweenPortAndSymbolSize =
            (port.Size - ChamberConstants.NoPipeConnectedSymbolSize) / 2f;
        
        return port.Model.PortSide switch
        {
            PortSide.Left => new PointRenderable(
                x: port.X + port.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort,
                y : port.Y + differenceBetweenPortAndSymbolSize
            ),
            
            PortSide.Right => new PointRenderable
            (
                x: port.X - port.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize),
                y: port.Y + differenceBetweenPortAndSymbolSize
            ),
            PortSide.Top => new PointRenderable
            (
                x: port.X + differenceBetweenPortAndSymbolSize,
                y: port.Y + port.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort
            ),
            PortSide.Bottom => new PointRenderable
            (
                x: port.X + differenceBetweenPortAndSymbolSize,
                y: port.Y - port.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize)
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(port.Model.PortSide), port.Model.PortSide, null)
        };
    }

}