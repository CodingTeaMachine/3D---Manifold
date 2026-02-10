namespace Frontend.ViewModels.BaseViewModels;

public interface IRenderableViewModel
{
    public string Id { get; }
    double X { get; init; }
    double Y { get; init; }
    int Size { get; init; }

    public void AddToRender();
}