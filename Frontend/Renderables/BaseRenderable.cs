using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Renderables;

public class BaseRenderable(double x, double y) : INotifyPropertyChanged
{
    public double X
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = x;

    public double Y
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
        }
    } = y;
    
    public void UpdatePosition(double newX, double newY)
    {
        if (X == newX && Y == newY) return;

        X = newX;
        Y = newY;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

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