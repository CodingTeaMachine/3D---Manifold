using System.Windows;

namespace Frontend.ViewModels;

public class PipeViewModel(Point a, Point b)
{
    public double X1 { get; } = a.X;
    public double Y1 { get; } = a.Y;
    public double X2 { get; } = b.X;
    public double Y2 { get; } = b.Y;
}