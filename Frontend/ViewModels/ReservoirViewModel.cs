using Backend.Parts;
using Backend.Parts.Reservoir;
using Backend.Resources;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class ReservoirViewModel : ContainerViewModel
{
    
    private IEventBus EventBus { get; init;  }
    
    public ReservoirViewModel(Reservoir reservoir, IEventBus eventBus, double x = 0, double y = 0, int size = 180) : base(reservoir, x, y, size)
    {
        EventBus = eventBus;
        reservoir.FillPort.NotifyParentOnInput = SetChamberResource;
    }

    public override void OnClick()
    {
        
    }
    
    private void SetChamberResource(ResourceConfiguration resource)
    {
        var reservoir = (Reservoir)Container;
     
        if (resource == ResourceConfigurations.Air)
        {
            var resourceEvent = new SendResourceToPipeEvent(reservoir.DrainPort, reservoir.ContainedResourceConfiguration);
            EventBus.Publish(resourceEvent);
        }
        else
        {
            if(reservoir.ContainedResourceConfiguration != ResourceConfigurations.Air && resource != reservoir.ContainedResourceConfiguration)
                return;
        }

        reservoir.SetResource(resource);
        OnPropertyChanged(nameof(Color));
    }

}