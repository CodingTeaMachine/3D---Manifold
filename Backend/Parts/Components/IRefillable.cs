using Backend.Resources;

namespace Backend.Parts.Components;

public interface IRefillable
{
    public void SetResource(ResourceConfiguration resourceConfiguration);
}