using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Backend.Constants;
using Frontend.Renderables;

namespace Frontend.Components;

public partial class Pipe : UserControl
{
    private const double OverhandLength = 25;
    
    public Pipe()
    {
        InitializeComponent();
    }
    
    public static readonly DependencyProperty PortsProperty =
        DependencyProperty.Register(
            nameof(Ports),
            typeof(List<ConnectionPortRenderable>),
            typeof(Pipe),
            new PropertyMetadata(new List<ConnectionPortRenderable>(), OnPortsChanged));

    public List<ConnectionPortRenderable> Ports
    {
        get => (List<ConnectionPortRenderable>)GetValue(PortsProperty);
        set => SetValue(PortsProperty, value);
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
    
    private static void OnPortsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Pipe)d;
        control.RecalculatePath();
    }

    private void RecalculatePath()
    {
        if (Ports == null || Ports.Count < 2)
        {
            PathGeometry = Geometry.Empty;
            return;
        }

        var geometry = new StreamGeometry();

        using (var ctx = geometry.Open())
        {
            Point firstPoint = GetPortCenter(Ports[0]);
            ctx.BeginFigure(firstPoint, true, false);
        
            for (int i = 0; i < Ports.Count - 1; i++)
            {
                var startPort = Ports[i];
                var endPort = Ports[i + 1];
            
                Point startPoint = GetPortCenter(startPort);
                Point endPoint = GetPortCenter(endPort);
            
                Point startOverhangPoint = GetOverhangPoint(startPoint, startPort.Model.PortSide);
                Point endOverhangPoint = GetOverhangPoint(endPoint, endPort.Model.PortSide);
                
                if (i > 0)
                {
                    ctx.LineTo(startPoint, true, false);
                }
            
                ctx.LineTo(startOverhangPoint, true, false);

                bool horizontalFirst = Math.Abs(endOverhangPoint.X - startOverhangPoint.X) > 
                                       Math.Abs(endOverhangPoint.Y - startOverhangPoint.Y);

                Point mid = horizontalFirst
                    ? new Point(endOverhangPoint.X, startOverhangPoint.Y)
                    : new Point(startOverhangPoint.X, endOverhangPoint.Y);

                ctx.LineTo(mid, true, false);
                ctx.LineTo(endOverhangPoint, true, false);
                ctx.LineTo(endPoint, true, false);  // <-- ADD THIS LINE
            }
        }

        geometry.Freeze();
        PathGeometry = geometry.GetWidenedPathGeometry(new Pen(Brushes.Black, 4));
    }
    
    private Point GetPortCenter(ConnectionPortRenderable port)
    {
        double centerX = port.X + (port.Size / 2f);
        double centerY = port.Y + (port.Size / 2f);
        return new Point(centerX, centerY);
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