using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class PipeViewModel : BaseViewModel, IRenderableViewModel, IDisposable
{
    public ConnectionPortRenderable StartPort { get; init; }
    public ConnectionPortRenderable EndPort { get; init; }
    public string Color => _pipe.ContainedResourceConfiguration.Color;
    private readonly Pipe _pipe;
    
    public Point StartPoint { get; init; }
    public Point EndPoint { get; init; }

    public PortSide StartPointSide { get; init; }
    public PortSide EndPointSide { get; init; }
    
    private IEventBus EventBus { get; init; }
    
    private ICollection<IDisposable> _eventSubscriptions = [];
    
    public PipeViewModel(Pipe pipe, IEventBus eventBus, ConnectionPortRenderable startPort, ConnectionPortRenderable endPort) : base(0,0)
    {
        EventBus = eventBus;

        _eventSubscriptions.Add(EventBus.Subscribe<MovePipeConnectionEvent>(OnMovePipeEvent));
        _eventSubscriptions.Add(EventBus.Subscribe<SendResourceToPipeEvent>(OnSendResourceEvent));
        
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
    public int Size { get; init; }
    public void AddToRender()
    {
        //
    }

    private void OnMovePipeEvent(MovePipeConnectionEvent @event)
    {
        _pipe.UpdatePort(@event.OldPort, @event.NewPort);
    }

    private void OnSendResourceEvent(SendResourceToPipeEvent @event)
    {
        if(!_pipe.HasPort(@event.SourcePort))
            return;
        
        _pipe.SetResource(@event.Resource);
        OnPropertyChanged(nameof(Color));
        
        _pipe.GetOtherPorts(@event.SourcePort).ForEach(p =>
        {
            ConnectionPort? connectedPort = p.GetInternallyConnectedPort();
            
            if(connectedPort == null)
                return;

            var sendResourceToPipeEvent = @event with { SourcePort = connectedPort };
            EventBus.Publish(sendResourceToPipeEvent);
        });
        
    }

    public void Dispose()
    {
        foreach (var eventSubscription in _eventSubscriptions)
        {
            eventSubscription.Dispose();
        }
    }
}