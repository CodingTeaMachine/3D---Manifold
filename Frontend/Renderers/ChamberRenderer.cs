using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Frontend.Constants;
using Frontend.Renderers.Models;
using Frontend.ViewModels;

namespace Frontend.Renderers;

public class ChamberRenderer(double chamberX, double chamberY, double chamberSize)
{
    
    
    
    public ChamberRenderOutput Render(Chamber chamber)
    {
        var leftIndex = 0;
        var rightIndex = 0;
        var topIndex = 0;
        var bottomIndex = 0;
        
        var output = new ChamberRenderOutput();
        
        var portCenterLookup = new Dictionary<string, Point>();

        Dictionary<PortSide, double> spacingPerSide = GetSpacingPerSide(chamber.Ports);
        Dictionary<PortSide, double> startingPointPerSide = GetStartingPointPerSide(chamber.Ports);
        
        foreach (var connectionPort in chamber.Ports)
        {
            double x, y;
            var portOffset = ConnectionPortViewModel.Size / 2f;
            switch (connectionPort.PortSide)
            {
                case PortSide.Left:
                    x = chamberX - portOffset;
                    y = chamberY + startingPointPerSide[connectionPort.PortSide] + (ConnectionPortViewModel.Size + spacingPerSide[connectionPort.PortSide]) * leftIndex++;
                    break;
                case PortSide.Right:
                    x = chamberX + chamberSize - portOffset;
                    y = chamberY + startingPointPerSide[connectionPort.PortSide] + (ConnectionPortViewModel.Size + spacingPerSide[connectionPort.PortSide]) * rightIndex++;
                    break;
                case PortSide.Top:
                    x = chamberX + startingPointPerSide[connectionPort.PortSide] + (ConnectionPortViewModel.Size + spacingPerSide[connectionPort.PortSide]) * topIndex++;
                    y = chamberY - portOffset;
                    break;
                case PortSide.Bottom:
                    x = chamberX + startingPointPerSide[connectionPort.PortSide] + (ConnectionPortViewModel.Size + spacingPerSide[connectionPort.PortSide]) * bottomIndex++;
                    y = chamberY + chamberSize - portOffset;
                    break;
                default:
                   x = 0.0;
                   y = 0.0;
                   break;
            }
            
            var portCenter = new Point(x + portOffset, y + portOffset);
            output.Ports.Add(new ConnectionPortViewModel(connectionPort.Id, x, y));
            portCenterLookup.Add(connectionPort.Id, portCenter);
        }

        var connected = new HashSet<string>();
        
        foreach (var internalConnection in chamber.InternallyConnectedPorts)
        {
            var a = portCenterLookup[internalConnection.Key.Id];
            var b = portCenterLookup[internalConnection.Value.Id];
            
            output.InternalPipeConnections.Add(new PipeViewModel(a, b));
            connected.Add(internalConnection.Key.Id);
            connected.Add(internalConnection.Value.Id);
        }

        foreach (var port in portCenterLookup.Where(port => !connected.Contains(port.Key)))
        {
            var connectionPort = chamber.Ports.First(p => p.Id == port.Key);
            var portLocation = output.Ports.First(p => p.Id == port.Key);
            var closedPortIconLocation = GetClosedConnectionPortPosition(connectionPort.PortSide, new Point(portLocation.X, portLocation.Y));
            output.ClosedPorts.Add(closedPortIconLocation);
        }

        return output;
    }
    
    private Dictionary<PortSide, double> GetSpacingPerSide(IEnumerable<ConnectionPort> ports)
    {
        var portGroupsBySide = ports.ToList().GroupBy(port => port.PortSide);

        Dictionary<PortSide, double> result = [];

        foreach (var portsPerSide in portGroupsBySide)
        {
            result.Add(portsPerSide.Key, (chamberSize - portsPerSide.Count() * ConnectionPortViewModel.Size) / (portsPerSide.Count() + 1));
        }
        
        return result;
    }
    
    private Dictionary<PortSide, double> GetStartingPointPerSide(IEnumerable<ConnectionPort> ports)
    {
        var portGroupsBySide = ports.ToList().GroupBy(port => port.PortSide);

        Dictionary<PortSide, double> result = [];

        foreach (var portsPerSide in portGroupsBySide)
        {
            result.Add(portsPerSide.Key, (chamberSize / (portsPerSide.Count() + 1)) - ConnectionPortViewModel.Size / 2f);
        }
        
        return result;
    }

    private Point GetClosedConnectionPortPosition(PortSide portSide, Point portLocation)
    {
        double differenceBetweenPortAndSymbolSize =
            (ConnectionPortViewModel.Size - ChamberConstants.NoPipeConnectedSymbolSize) / 2f;
        
        return portSide switch
        {
            PortSide.Left => new Point
            {
                X = portLocation.X + ConnectionPortViewModel.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort, 
                Y = portLocation.Y + differenceBetweenPortAndSymbolSize
            },
            PortSide.Right => new Point
            {
                X = portLocation.X - ConnectionPortViewModel.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize),
                Y = portLocation.Y + differenceBetweenPortAndSymbolSize
            },
            PortSide.Top => new Point
            {
                X = portLocation.X + differenceBetweenPortAndSymbolSize,
                Y = portLocation.Y + ConnectionPortViewModel.Size + ChamberConstants.NoPipeConnectedSymbolDistanceFromPort
            },
            PortSide.Bottom => new Point()
            {
                Y = portLocation.Y - ConnectionPortViewModel.Size / 2f - (ChamberConstants.NoPipeConnectedSymbolDistanceFromPort + differenceBetweenPortAndSymbolSize),
                X = portLocation.X + differenceBetweenPortAndSymbolSize,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(portSide), portSide, null)
        };
    }
}