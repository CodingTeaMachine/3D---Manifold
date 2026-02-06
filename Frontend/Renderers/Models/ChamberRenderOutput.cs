using System.Windows;
using Frontend.ViewModels;

namespace Frontend.Renderers.Models;

public class ChamberRenderOutput
{
    public ICollection<ConnectionPortViewModel> Ports { get; } = [];
    public ICollection<PipeViewModel> InternalPipeConnections { get;  } = [];
    public ICollection<Point> ClosedPorts { get; } = [];
}