using SkiaSharp;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Central factory for creating SKPaint instances with consistent settings (antialiasing on).
    /// Callers are responsible for disposing the returned SKPaint when no longer needed.
    /// </summary>
    public static class SKPaintFactory
    {
        /// <summary>
        /// Creates a fill paint with the specified color and antialiasing enabled
        /// </summary>
        public static SKPaint CreateFill(SKColor color)
            => new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Fill };

        /// <summary>
        /// Creates a stroke paint with the specified color, width, and antialiasing enabled
        /// </summary>
        public static SKPaint CreateStroke(SKColor color, float strokeWidth)
            => new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = strokeWidth };

        /// <summary>
        /// Creates a stroke paint with the specified color, width, cap style, and antialiasing enabled
        /// </summary>
        public static SKPaint CreateStroke(SKColor color, float strokeWidth, SKStrokeCap cap)
            => new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = strokeWidth, StrokeCap = cap };

        /// <summary>
        /// Creates a fill paint with the specified color and alpha transparency
        /// </summary>
        public static SKPaint CreateFillWithAlpha(SKColor color, byte alpha)
            => new SKPaint { Color = color.WithAlpha(alpha), IsAntialias = true, Style = SKPaintStyle.Fill };
    }
}
