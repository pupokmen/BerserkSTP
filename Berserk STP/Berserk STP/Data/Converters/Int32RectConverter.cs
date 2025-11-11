using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows;

namespace Berserk_STP.Data.Converters
{
    public class Int32RectConverter
    {
        public object Convert(object value, Type targetType, object[] parameter, CultureInfo culture)
        {
            return new Int32Rect((int)parameter[0], (int)parameter[1], (int)parameter[2], (int)parameter[3]);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
