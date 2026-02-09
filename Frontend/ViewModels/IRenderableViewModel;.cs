namespace Frontend.ViewModels;

public interface IRenderableViewModel
{
    double X { get; init; }
    double Y { get; init; }
    int Size { get; init; }

    public void AddToRender();
}