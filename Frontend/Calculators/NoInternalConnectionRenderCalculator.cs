using System.Windows;
using Backend.Constants;
using Frontend.Constants;
using Frontend.Renderables;
using Frontend.ViewModels;

namespace Frontend.Calculators;

public class NoInternalConnectionRenderCalculator(IEnumerable<ConnectionPortRenderable> portsWithoutInternalConnections) : IRenderCalculator<IEnumerable<Point>>
{
    public IEnumerable<Point> Calculate()
    {
        return portsWithoutInternalConnections.Select(Build);
    }

    private static Point Build(ConnectionPortRenderable port)
    {
        double differenceBetweenPortAndSymbolSize =
            (port.Size - ChamberConstants.NoPipeConnectedSymbolSize) / 2f;
        
        return port.Model.PortSide switch
        {
            PortSide.Left => new Point
            {
                X = port.X + port.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort, 
                Y = port.Y + differenceBetweenPortAndSymbolSize
            },
            PortSide.Right => new Point
            {
                X = port.X - port.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize),
                Y = port.Y + differenceBetweenPortAndSymbolSize
            },
            PortSide.Top => new Point
            {
                X = port.X + differenceBetweenPortAndSymbolSize,
                Y = port.Y + port.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort
            },
            PortSide.Bottom => new Point()
            {
                Y = port.Y - port.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize),
                X = port.X + differenceBetweenPortAndSymbolSize,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(port.Model.PortSide), port.Model.PortSide, null)
        };
    }

}