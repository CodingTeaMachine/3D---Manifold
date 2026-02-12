using System.Collections.ObjectModel;
using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Backend.Parts.Reservoir;
using Backend.Parts.SystemOutput;
using Backend.Resources;
using Frontend.Calculators;
using Frontend.Constants;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.Models;
using Frontend.Renderables;
using Frontend.ViewModels.BaseViewModels;

namespace Frontend.ViewModels;

public class SystemOutputViewModel : ContainerViewModel
{
    
    private IEventBus EventBus { get; init;  }
    
    public SystemOutputViewModel(SystemOutput output, IEventBus eventBus, double x = 0, double y = 0, int size = 40) : base(output, x, y , size)
    {
        EventBus = eventBus;

        output.Input.NotifyParentOnInput = SetChamberResource;
    }


    public override void OnClick()
    { }
    
    private void SetChamberResource(ResourceConfiguration resource)
    {
        var output = (SystemOutput)Container;
     
        var resourceEvent = new SendResourceToPipeEvent(output.Input, ResourceConfigurations.DefaultResource);
        EventBus.Publish(resourceEvent);

        output.SetResource(resource);
        OnPropertyChanged(nameof(Color));
    }
}