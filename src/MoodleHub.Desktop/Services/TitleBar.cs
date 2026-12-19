using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Colours of the native title bar (Windows 11).</summary>
    public static class TitleBar
    {
        private const int DarkModeAttribute = 20;
        private const int CaptionColorAttribute = 35;

        public static void Apply(Window window, bool isDark, Color color)
        {
            var handle = new WindowInteropHelper(window).Handle;
            Set(handle, DarkModeAttribute, isDark ? 1 : 0);
            Set(handle, CaptionColorAttribute, color.R | (color.G << 8) | (color.B << 16));
        }

        private static void Set(nint window, int attribute, int value)
            => DwmSetWindowAttribute(window, attribute, ref value, sizeof(int));

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
    }
}
