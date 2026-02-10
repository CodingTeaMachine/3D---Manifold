using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class PipeViewModel : BaseViewModel, IRenderableViewModel
{
    public ConnectionPortRenderable StartPort { get; init; }
    public ConnectionPortRenderable EndPort { get; init; }
    public string Color => _pipe.ContainedResourceConfiguration.Color;
    private readonly Pipe _pipe;
    
    public Point StartPoint { get; init; }
    public Point EndPoint { get; init; }

    public PortSide StartPointSide { get; init; }
    public PortSide EndPointSide { get; init; }
    
    public PipeViewModel(Pipe pipe, ConnectionPortRenderable startPort, ConnectionPortRenderable endPort)
    {
       pipe.SetStartPort(startPort.Model);
       pipe.SetEndPort(endPort.Model);
       
       _pipe = pipe;
       StartPort = startPort;
       EndPort = endPort;
       
       Id = pipe.Id;

       StartPointSide = StartPort.Model.PortSide;
       EndPointSide = EndPort.Model.PortSide;


       StartPoint = new Point(StartPort.X + (StartPort.Size / 2f), StartPort.Y + (StartPort.Size / 2f));
       EndPoint = new Point(EndPort.X + (EndPort.Size / 2f), EndPort.Y + (EndPort.Size / 2f));
    }

    public string Id { get; } 
    public double X { get; init; }
    public double Y { get; init; }
    public int Size { get; init; }
    public void AddToRender()
    {
        //
    }
}