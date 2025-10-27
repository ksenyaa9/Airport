using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Airport  // Должно быть Airport, а не library
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string imagePath = value as string;

            if (string.IsNullOrEmpty(imagePath))
            {
                return GetDefaultImage();
            }

            try
            {
                // Если путь уже абсолютный, используем как есть
                if (Path.IsPathRooted(imagePath))
                {
                    if (File.Exists(imagePath))
                    {
                        return LoadImage(imagePath);
                    }
                }
                else
                {
                    // Пробуем разные варианты относительных путей
                    string[] possiblePaths = {
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Клиенты", Path.GetFileName(imagePath)),
                        Path.Combine(@"C:\Users\kseni\Desktop\курсаделтя\Клиенты", Path.GetFileName(imagePath))
                    };

                    foreach (string fullPath in possiblePaths)
                    {
                        if (File.Exists(fullPath))
                        {
                            return LoadImage(fullPath);
                        }
                    }
                }

                return GetDefaultImage();
            }
            catch
            {
                return GetDefaultImage();
            }
        }

        private BitmapImage LoadImage(string path)
        {
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.EndInit();
            return bitmap;
        }

        private BitmapImage GetDefaultImage()
        {
            string[] defaultPaths = {
                @"C:\Users\kseni\Desktop\курсаделтя\Клиенты\picture.jpg",
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Клиенты", "picture.jpg"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "picture.jpg")
            };

            foreach (string path in defaultPaths)
            {
                if (File.Exists(path))
                {
                    return LoadImage(path);
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}