using System;
using System.Collections.Generic;
using SkiaSharp;

namespace LibraryOFBabel.Visualization
{
    /// <summary>
    /// Renders optional debug overlays for radial scenes: node position markers, anchor lines, and bounding boxes.
    /// Controlled by the <see cref="DebugEnabled"/> flag. Callers should translate the canvas to scene origin
    /// (center) before invoking these helpers so node coordinates match.
    /// </summary>
    public sealed class DebugOverlayRenderer
    {
        /// <summary>
        /// Gets or sets whether debug overlays are enabled.
        /// When false, all rendering methods become no-ops.
        /// </summary>
        public bool DebugEnabled { get; set; } = false;

        /// <summary>
        /// Draws debug overlays for the provided nodes, including anchor lines, position markers, and bounding boxes.
        /// This method is a no-op when <see cref="DebugEnabled"/> is false.
        /// </summary>
        /// <param name="canvas">The SkiaSharp canvas to draw on (should already be translated to scene center).</param>
        /// <param name="nodes">The collection of node positions to visualize.</param>
        /// <param name="cfg">The radial configuration containing visualization parameters.</param>
        /// <param name="viewportScale">The effective world-to-device pixels scale applied by the renderer.</param>
        /// <param name="densityScale">The density scale factor applied to node sizes and positions.</param>
        public void DrawOverlays(SKCanvas canvas, IEnumerable<NodePos> nodes, RadialConfig cfg, float viewportScale, float densityScale)
        {
            if (!DebugEnabled || canvas == null || nodes == null || cfg == null) return;

            /// <summary>
            /// Safe viewport scale to avoid divide-by-zero errors when computing device pixel sizes.
            /// </summary>
            float vs = Math.Max(0.0001f, viewportScale);

            /// <summary>
            /// Paint for drawing anchor lines from center to each node (orange, 1 device pixel width).
            /// </summary>
            using var anchorPaint = SKPaintFactory.CreateStroke(new SKColor(255, 165, 0), 1f / vs);
            
            /// <summary>
            /// Paint for drawing position markers at each node center (red filled circles).
            /// </summary>
            using var posPaint = SKPaintFactory.CreateFill(SKColors.Red);
            
            /// <summary>
            /// Paint for drawing bounding boxes around each node (lime green, 1 device pixel width).
            /// </summary>
            using var boxPaint = SKPaintFactory.CreateStroke(SKColors.Lime, 1f / vs);

            /// <summary>
            /// Radius of the position marker circle in world units.
            /// Set to at least 1 device pixel or 25% of the scaled node size, whichever is larger.
            /// </summary>
            float markerRadius = Math.Max(1f / vs, cfg.NodeSize * 0.25f * densityScale);

            /// <summary>
            /// Size of the bounding box in world units.
            /// Set to at least 2 device pixels or twice the scaled node size, whichever is larger.
            /// </summary>
            float boxSize = Math.Max(2f / vs, cfg.NodeSize * 2f * densityScale);

            foreach (var n in nodes)
            {
                // Draw anchor line from center (0,0) to node position
                canvas.DrawLine(0f, 0f, n.X, n.Y, anchorPaint);

                // Draw position marker (small filled circle at node center)
                canvas.DrawCircle(n.X, n.Y, markerRadius, posPaint);

                // Draw bounding box centered at node position
                var left = n.X - boxSize * 0.5f;
                var top = n.Y - boxSize * 0.5f;
                var rect = new SKRect(left, top, left + boxSize, top + boxSize);
                canvas.DrawRect(rect, boxPaint);
            }
        }
    }
}
