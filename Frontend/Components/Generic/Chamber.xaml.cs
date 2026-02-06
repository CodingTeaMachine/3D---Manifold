using System.Windows;
using System.Windows.Controls;
using Frontend.ViewModels;

namespace Frontend.Components.Generic;

public partial class Chamber : UserControl
{
    public static readonly DependencyProperty ChamberModelProperty =
        DependencyProperty.Register(
            nameof(ChamberViewModel),
            typeof(Backend.Parts.Chamber),
            typeof(Chamber),
            new PropertyMetadata(null, OnChamberModelChanged));
    
    public Backend.Parts.Chamber ChamberModel
    {
        get => (Backend.Parts.Chamber)GetValue(ChamberModelProperty);
        set => SetValue(ChamberModelProperty, value);
    }
    
    private static void OnChamberModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Chamber)d;
        if (e.NewValue is Backend.Parts.Chamber chamber)
        {
            control.DataContext = new ChamberViewModel(chamber);
        }
    }
    
    public Chamber()
    {
        InitializeComponent();
    }
}