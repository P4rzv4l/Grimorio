// =============================================================================
//  ColorStringToBrushConverter.cs
// =============================================================================

using Grimorio.Views.Theme;
using Grimorio.Core.Models;
using Grimorio.Core.Models.Alerts;
using Grimorio.Core.Models.Incident;
using Grimorio.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Grimorio.Views;

public class ColorStringToBrushConverter : System.Windows.Data.IValueConverter
{
    public object Convert(object value, Type t, object p, System.Globalization.CultureInfo c)
    {
        try
        {
            if (value is string hex)
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                return new SolidColorBrush(color);
            }
        }
        catch { }
        return Brushes.White;
    }
    public object ConvertBack(object v, Type t, object p, System.Globalization.CultureInfo c)
        => throw new NotImplementedException();
}

