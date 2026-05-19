using System.Drawing;
using System.Drawing.Text;

namespace WeekCounter;

internal static class IconFactory
{
    private const int CanvasSize = 32;
    private const int Padding = 2;
    private static readonly Color NeonGreen = Color.FromArgb(57, 255, 20);

    public static Icon CreateWeekIcon(string text)
    {
        using var bitmap = new Bitmap(CanvasSize, CanvasSize);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        graphics.Clear(Color.Black);

        DrawCenteredText(graphics, text);

        IntPtr handle = bitmap.GetHicon();
        try
        {
            using Icon tempIcon = Icon.FromHandle(handle);
            return (Icon)tempIcon.Clone();
        }
        finally
        {
            NativeMethods.DestroyIcon(handle);
        }
    }

    private static void DrawCenteredText(Graphics graphics, string text)
    {
        using Font font = CreateLargestFittingFont(graphics, text);
        Size textSize = TextRenderer.MeasureText(
            graphics,
            text,
            font,
            new Size(CanvasSize, CanvasSize),
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        int x = (CanvasSize - textSize.Width) / 2;
        int y = (CanvasSize - textSize.Height) / 2;

        // TextRenderer gives crisper tiny tray text than DrawString after scaling.
        TextRenderer.DrawText(
            graphics,
            text,
            font,
            new Point(x, y),
            NeonGreen,
            Color.Black,
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }

    private static Font CreateLargestFittingFont(Graphics graphics, string text)
    {
        var available = new Size(CanvasSize - (Padding * 2), CanvasSize - (Padding * 2));

        for (float size = 22f; size >= 8f; size -= 0.5f)
        {
            var candidate = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
            Size measured = TextRenderer.MeasureText(
                graphics,
                text,
                candidate,
                new Size(CanvasSize, CanvasSize),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            if (measured.Width <= available.Width && measured.Height <= available.Height)
            {
                return candidate;
            }

            candidate.Dispose();
        }

        return new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Pixel);
    }
}
