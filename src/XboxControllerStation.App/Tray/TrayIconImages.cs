using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace XboxControllerStation.App.Tray;

internal static partial class TrayIconImages
{
    private const int Size = 32;

    public static Icon On() => Create(Color.FromArgb(0x2E, 0x7D, 0x32));

    public static Icon Off() => Create(Color.FromArgb(0x9E, 0x9E, 0x9E));

    private static Icon Create(Color color)
    {
        using var bitmap = new Bitmap(Size, Size);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            using var body = new SolidBrush(color);
            graphics.FillEllipse(body, 1, 9, 13, 19);
            graphics.FillEllipse(body, 18, 9, 13, 19);
            graphics.FillRectangle(body, 7, 9, 18, 12);

            using var detail = new SolidBrush(Color.White);
            graphics.FillRectangle(detail, 5, 14, 7, 2);
            graphics.FillRectangle(detail, 7, 12, 2, 6);
            graphics.FillEllipse(detail, 21, 11, 4, 4);
            graphics.FillEllipse(detail, 24, 15, 4, 4);
        }

        var handle = bitmap.GetHicon();
        try
        {
            return (Icon)Icon.FromHandle(handle).Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyIcon(nint handle);
}
