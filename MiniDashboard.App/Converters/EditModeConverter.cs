using System;
using System.Globalization;
using System.Windows.Data;

namespace MiniDashboard.App.Converters
{
    public class EditModeConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            int id = 0;
            if (values?.Length > 0 && values[0] != null)
            {
                if (values[0] is int i) id = i;
                else int.TryParse(values[0].ToString(), out id);
            }

            var name = values?.Length > 1 && values[1] != null ? values[1].ToString() : string.Empty;
            return id > 0 ? $"Edit: {name}" : "Add New Item";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
