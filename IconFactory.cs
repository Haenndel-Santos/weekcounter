using System.Drawing;
using System.Drawing.Text;

namespace WeekCounter;

internal static class IconFactory
{
    private const int CanvasSize = 32;
    private const int Padding = 2;

    public static Icon CreateWeekIcon(string text, IconTheme theme)
    {
        IconThemeColors colors = GetThemeColors(theme);
        using var bitmap = new Bitmap(CanvasSize, CanvasSize);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        graphics.Clear(colors.Background);

        DrawCenteredText(graphics, text, colors);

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

    private static void DrawCenteredText(Graphics graphics, string text, IconThemeColors colors)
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
            colors.Text,
            colors.Background,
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

    private static IconThemeColors GetThemeColors(IconTheme theme)
    {
        return theme switch
        {
            IconTheme.ElectricBlue => new IconThemeColors(Color.Black, Color.FromArgb(0, 220, 255)),
            IconTheme.Amber => new IconThemeColors(Color.Black, Color.FromArgb(255, 176, 0)),
            IconTheme.White => new IconThemeColors(Color.Black, Color.White),
            IconTheme.Inverted => new IconThemeColors(Color.White, Color.Black),
            _ => new IconThemeColors(Color.Black, Color.FromArgb(57, 255, 20))
        };
    }

    private sealed record IconThemeColors(Color Background, Color Text);
}
