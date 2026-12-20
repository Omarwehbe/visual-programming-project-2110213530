using System;
using System.Windows.Media.Imaging;

namespace WPF_LoginForm.Core
{
    // Loads a game cover. If the path is empty or wrong, returns null
    // (blank picture) instead of crashing the whole app.
    public static class ImageHelper
    {
        public static BitmapImage Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;
            try
            {
                return new BitmapImage(new Uri(path.Trim(), UriKind.RelativeOrAbsolute));
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
