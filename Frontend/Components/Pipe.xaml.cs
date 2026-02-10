using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Backend.Constants;

namespace Frontend.Components;

public partial class Pipe : UserControl
{
    private const double OverhandLength = 25;
    
    public Pipe()
    {
        InitializeComponent();
    }
    
    public PortSide StartPointSide
    {
        get => (PortSide)GetValue(StartPointSideProperty); 
        set => SetValue(StartPointSideProperty, value);
    }
    
    public static readonly DependencyProperty StartPointSideProperty =
        DependencyProperty.Register(
            nameof(StartPointSide),
            typeof(PortSide),
            typeof(Pipe));

    public PortSide EndPointSide
    {
        get => (PortSide)GetValue(EndPointSideProperty); 
        set => SetValue(EndPointSideProperty, value);
    }
    
    public static readonly DependencyProperty EndPointSideProperty =
        DependencyProperty.Register(
            nameof(EndPointSide),
            typeof(PortSide),
            typeof(Pipe));


    public static readonly DependencyProperty StartPointProperty =
        DependencyProperty.Register(
            nameof(StartPoint),
            typeof(Point),
            typeof(Pipe),
            new PropertyMetadata(default(Point), OnPointsChanged));

    public static readonly DependencyProperty EndPointProperty =
        DependencyProperty.Register(
            nameof(EndPoint),
            typeof(Point),
            typeof(Pipe),
            new PropertyMetadata(default(Point), OnPointsChanged));

    public Point StartPoint
    {
        get => (Point)GetValue(StartPointProperty);
        set => SetValue(StartPointProperty, value);
    }

    public Point EndPoint
    {
        get => (Point)GetValue(EndPointProperty);
        set => SetValue(EndPointProperty, value);
    }
    
    public static readonly DependencyProperty ColorProperty =
        DependencyProperty.Register(
            nameof(Color),
            typeof(string),
            typeof(Pipe),
            new PropertyMetadata(Brushes.Black.ToString()));

    public string Color
    {
        get => (string)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public Geometry PathGeometry
    {
        get => (Geometry)GetValue(PathGeometryProperty);
        private set => SetValue(PathGeometryProperty, value);
    }

    public static readonly DependencyProperty PathGeometryProperty =
        DependencyProperty.Register(
            nameof(PathGeometry),
            typeof(Geometry),
            typeof(Pipe),
            new PropertyMetadata(Geometry.Empty));
    
    private static void OnPointsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Pipe)d;
        control.RecalculatePath();
    }

    private void RecalculatePath()
    {
        var geometry = new StreamGeometry();
        
        Point startOverhangPoint = GetOverhangPoint(StartPoint, StartPointSide);
        Point endOverhangPoint   = GetOverhangPoint(EndPoint, EndPointSide);

        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(StartPoint, false, false);
            ctx.LineTo(startOverhangPoint, true, false);

            bool horizontalFirst = Math.Abs(endOverhangPoint.X - startOverhangPoint.X) > Math.Abs(endOverhangPoint.Y - startOverhangPoint.Y);

            Point mid = horizontalFirst
                ? new Point(endOverhangPoint.X, startOverhangPoint.Y)
                : new Point(startOverhangPoint.X, endOverhangPoint.Y);

            ctx.LineTo(mid, true, false);
            
            ctx.LineTo(endOverhangPoint, true, false);
            ctx.LineTo(EndPoint, true, false);
        }

        geometry.Freeze();
        PathGeometry = geometry;
    }
    
    private Point GetOverhangPoint(Point p, PortSide side)
    {
        return side switch
        {
            PortSide.Top    => new Point(p.X, p.Y - OverhandLength),
            PortSide.Bottom => new Point(p.X, p.Y + OverhandLength),
            PortSide.Left   => new Point(p.X - OverhandLength, p.Y),
            PortSide.Right  => new Point(p.X + OverhandLength, p.Y),
            _ => p
        };
    }
}