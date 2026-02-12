using Backend.Parts.SystemInput;
using Backend.Resources;
using Frontend.EventBus;
using Frontend.Events;
using Frontend.ViewModels.BaseViewModels;


namespace Frontend.ViewModels;

public class SystemInputViewModel(SystemInput input, IEventBus eventBus, double x = 0, double y = 0, int size = 40)
    : ContainerViewModel(input, x, y, size)
{
    
    public override bool IsActive
    {
        get;
        set
        {
            if(field == value)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public override void OnClick()
    {
        if (IsActive)
        {
            var sendResourceEvent = new SendResourceToPipeEvent(input.GetInput(), ResourceConfigurations.DefaultResource);
            eventBus.Publish(sendResourceEvent);
            IsActive = false;
        }
        else
        {
            var sendResourceEvent = new SendResourceToPipeEvent(input.GetInput(), input.ContainedResourceConfiguration);
            eventBus.Publish(sendResourceEvent);
            IsActive = true;
        }
    }
}