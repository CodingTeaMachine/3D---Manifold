using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Models;
using Frontend.Renderables;
using Frontend.ViewModels;

namespace Frontend.Calculators;

public class ConnectionPortRenderCalculator<T>(IRenderableComponent<T> parent) : IRenderCalculator<IEnumerable<ConnectionPortRenderable>> where T : IComponent, IConnections
{

    private IEnumerable<IGrouping<PortSide,ConnectionPort>> _portGroupsBySide = [];
    private Dictionary<PortSide, double> _spacingPerSide = [];
    private Dictionary<PortSide, double> _startingPointPerSide = [];
    private const int PortSize = 15;
    private double PortHalfSize => PortSize / 2f;
    
    public IEnumerable<ConnectionPortRenderable> Calculate()
    {
        var connectionPorts = parent.Model.Ports as ConnectionPort[] ?? parent.Model.Ports.ToArray();
        _portGroupsBySide = connectionPorts.ToList().GroupBy(port => port.PortSide);
        _spacingPerSide = GetSpacingPerSide(connectionPorts);
        _startingPointPerSide = GetStartingPointPerSide(connectionPorts);
        

        return connectionPorts.Select(CalculateSingle);
    }
    
    
    private ConnectionPortRenderable CalculateSingle(ConnectionPort connectionPort)
    {
        double x, y;
        
        var portIndex = _portGroupsBySide
            .First(g => g.Key == connectionPort.PortSide)
            .Select((port, index) => new {port, index})
            .First(item => item.port.Id == connectionPort.Id)
            .index;
        
        switch (connectionPort.PortSide)
        {
            case PortSide.Left:
                x = parent.X - PortHalfSize;
                y = parent.Y + _startingPointPerSide[connectionPort.PortSide] + (PortSize + _spacingPerSide[connectionPort.PortSide]) * portIndex;
                break;
            case PortSide.Right:
                x = parent.X + parent.Size - PortHalfSize;
                y = parent.Y + _startingPointPerSide[connectionPort.PortSide] + (PortSize + _spacingPerSide[connectionPort.PortSide]) * portIndex;
                break;
            case PortSide.Top:
                x = parent.X + _startingPointPerSide[connectionPort.PortSide] + (PortSize + _spacingPerSide[connectionPort.PortSide]) * portIndex;
                y = parent.Y - PortHalfSize;
                break;
            case PortSide.Bottom:
                x = parent.X + _startingPointPerSide[connectionPort.PortSide] + (PortSize + _spacingPerSide[connectionPort.PortSide]) * portIndex;
                y = parent.Y + parent.Size - PortHalfSize;
                break;
            default:
                x = 0.0;
                y = 0.0;
                break;
        }
            
        return new ConnectionPortRenderable(connectionPort, x, y, PortSize);
    } 
    
    private Dictionary<PortSide, double> GetStartingPointPerSide(IEnumerable<ConnectionPort> ports)
    {
        Dictionary<PortSide, double> result = [];

        foreach (var portsPerSide in _portGroupsBySide)
        {
            result.Add(portsPerSide.Key, (parent.Size / (portsPerSide.Count() + 1)) - PortSize / 2f);
        }
        
        return result;
    }
    
    private Dictionary<PortSide, double> GetSpacingPerSide(IEnumerable<ConnectionPort> ports)
    {

        Dictionary<PortSide, double> result = [];

        foreach (var portsPerSide in _portGroupsBySide)
        {
            result.Add(portsPerSide.Key, (parent.Size - portsPerSide.Count() * PortSize) / (portsPerSide.Count() + 1));
        }
        
        return result;
    }

}