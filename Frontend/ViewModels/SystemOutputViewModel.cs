using System.Collections.ObjectModel;
using System.Windows;
using Backend.Constants;
using Backend.Parts;
using Backend.Parts.Components;
using Frontend.Calculators;
using Frontend.Constants;
using Frontend.Models;
using Frontend.Renderables;

namespace Frontend.ViewModels;

public class SystemOutputViewModel(SystemOutput input, double x = 0, double y = 0, int size = 40) : ContainerViewModel(input, x, y , size)
{
}