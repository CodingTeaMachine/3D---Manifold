using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Renderables;

public class BaseRenderableLine(double x1, double y1, double x2, double y2) : INotifyPropertyChanged
{
    public double X1
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = x1;

    public double Y1
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = y1;

    public double X2
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = x2;

    public double Y2
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = y2;

    public event PropertyChangedEventHandler? PropertyChanged;
    
    public void UpdatePosition(double newX1, double newY1, double newX2, double newY2)
    {
        if (X1 == newX1 && Y1 == newY1 && X2 == newX2 && Y2 == newY2) return;

        X1 = newX1;
        Y1 = newY1;
        X2 = newX2;
        Y2 = newY2;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}