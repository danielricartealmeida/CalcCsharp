using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace CalcCSharp.Visual;

// Native frame retains Windows dragging, taskbar, corners and DWM shadow.
public static class WindowTheme
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd, int attribute, ref int value, int size);

    public static void Apply(Window window)
    {
        window.SourceInitialized += (_, _) =>
        {
            window.Icon = System.Windows.Media.Imaging.BitmapFrame.Create(
                new Uri("pack://application:,,,/Assets/logo.ico", UriKind.Absolute));
            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            int darkMode = 1, roundedCorners = 2, background = 0x202020, white = 0xFAFAFA;
            DwmSetWindowAttribute(hwnd, 20, ref darkMode, sizeof(int));
            DwmSetWindowAttribute(hwnd, 33, ref roundedCorners, sizeof(int));
            DwmSetWindowAttribute(hwnd, 35, ref background, sizeof(int));
            DwmSetWindowAttribute(hwnd, 36, ref white, sizeof(int));
        };
    }
}
