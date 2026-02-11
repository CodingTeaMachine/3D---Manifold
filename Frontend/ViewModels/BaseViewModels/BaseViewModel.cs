using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.ViewModels.BaseViewModels;

public class BaseViewModel(double x, double y) : INotifyPropertyChanged
{
    public double X
    {
        get; 
        set { if(field == value) return; field = value; OnPropertyChanged(); }
    } = x;

    public double Y
    {
        get; 
        set { if(field == value) return; field = value; OnPropertyChanged(); }
    } = y;
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    } 
}