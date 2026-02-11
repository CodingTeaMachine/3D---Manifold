namespace Frontend.ViewModels.BaseViewModels;

public interface IRenderableViewModel
{
    public string Id { get; }
    double X { get; set; }
    double Y { get; set; }
    int Size { get; init; }

    public void AddToRender();
}