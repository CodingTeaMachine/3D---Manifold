namespace Frontend.ViewModels;

public class ConnectionPortViewModel(string id, double x, double y)
{
    public string Id { get; } = id;
    public double X { get; } = x;
    public double Y { get; } = y;
    public static int Size { get; } = 15;
}