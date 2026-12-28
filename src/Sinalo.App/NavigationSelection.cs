using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Sinalo.Domain;

namespace Sinalo.App;

public sealed class NavigationSelection : IMultiValueConverter
{
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached(
        "IsSelected",typeof(bool),typeof(NavigationSelection),new PropertyMetadata(false));
    public static bool GetIsSelected(DependencyObject target) => (bool)target.GetValue(IsSelectedProperty);
    public static void SetIsSelected(DependencyObject target,bool value) => target.SetValue(IsSelectedProperty,value);
    public object Convert(object[] values,Type targetType,object parameter,CultureInfo culture)
    {
        if(values.Length<2 || values[1] is not string active) return false;
        var key=values[0] is MediaCategory category ? "category:"+category.Id : values[0] as string;
        return key is not null && (key==active || "program:"+key==active);
    }
    public object[] ConvertBack(object value,Type[] targetTypes,object parameter,CultureInfo culture) =>
        throw new NotSupportedException();
}
