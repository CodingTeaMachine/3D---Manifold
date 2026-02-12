using System.Collections.ObjectModel;
using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Backend.Resources;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class PipeViewModel : BaseViewModel, IRenderableViewModel, IDisposable
{
    public ObservableCollection<ConnectionPortRenderable> ConnectedPorts = [];
    
    public string Color => _pipe.ContainedResourceConfiguration.Color;
    private readonly Pipe _pipe;
    public List<ConnectionPortRenderable> Ports { get; } = [];
    
    private IEventBus EventBus { get; init; }
    
    private readonly ICollection<IDisposable> _eventSubscriptions = [];
    
    public PipeViewModel(Pipe pipe, IEventBus eventBus, IEnumerable<ConnectionPortRenderable> connectedPorts) : base(0,0)
    {
        EventBus = eventBus;

        _eventSubscriptions.Add(EventBus.Subscribe<MovePipeConnectionEvent>(OnMovePipeEvent));
        _eventSubscriptions.Add(EventBus.Subscribe<SendResourceToPipeEvent>(OnSendResourceEvent));
        
        foreach (var connectedPort in connectedPorts)
        {
            Ports.Add(connectedPort);
        }
        
        _pipe = pipe;
        Id = pipe.Id;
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
            p.NotifyParentOnInput?.Invoke(@event.Resource);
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