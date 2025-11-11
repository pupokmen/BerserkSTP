using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Berserk_STP.MVVM.Models
{
    public class CardCropper
    {

        public static CroppedBitmap Crop(string position, string path)
        {
            var nums = position
                .Split(' ')
                .Where(x => int.TryParse(x, out _))
                .Select(int.Parse)
            .ToList();

            Int32Rect rect = new Int32Rect(nums[0] * 496, nums[1] * 700, 496, 700);
            BitmapImage bitmapImage = new BitmapImage(new Uri(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName + "\\" + path));
            return new CroppedBitmap(bitmapImage, rect);
        }

    }
}
