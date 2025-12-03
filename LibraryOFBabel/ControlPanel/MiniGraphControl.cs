using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryOFBabel.ControlPanel
{
    /// <summary>
    /// Custom panel control that visualizes disk scheduling algorithms as an interactive graph
    /// </summary>
    public class MiniGraphControl : Panel
    {
        /// <summary>
        /// Text box for displaying distance calculation formulas
        /// </summary>
        public RichTextBox? FormulaBox { get; set; }
        
        /// <summary>
        /// Label displaying the count of served requests
        /// </summary>
        public Label? ServedLabel { get; set; }

        /// <summary>
        /// List of pending cylinder requests to be visualized
        /// </summary>
        private List<int> diagramRequests = new List<int>();
        
        /// <summary>
        /// Current position of the disk head
        /// </summary>
        private int diagramHeadPosition = 0;
        
        /// <summary>
        /// Total number of cylinders on the disk
        /// </summary>
        private int diagramDiskSize = 200;
        
        /// <summary>
        /// Animation progress from 0.0 to 1.0
        /// </summary>
        private float diagramProgress = 1f;
        
        /// <summary>
        /// Cancellation token source for stopping diagram animations
        /// </summary>
        private CancellationTokenSource? diagramAnimCts;
        
        /// <summary>
        /// Cached text for the diagram formula display
        /// </summary>
        private string? persistedDiagramText;
        
        /// <summary>
        /// Pre-calculated final visit order for visualization
        /// </summary>
        private List<int>? persistedFinalRequests;
        
        /// <summary>
        /// X-axis tick marks for cylinder positions
        /// </summary>
        private List<int> axisTicks = new List<int>();
        
        /// <summary>
        /// Sequence of cylinders that have been served
        /// </summary>
        private List<int> servedSequence = new List<int>();
        
        /// <summary>
        /// Snapshot of pending requests for change detection
        /// </summary>
        private string? lastPendingSnapshot;
        
        /// <summary>
        /// Last recorded head position for change detection
        /// </summary>
        private int lastHeadPosition = -1;
        
        /// <summary>
        /// Last recorded disk size for change detection
        /// </summary>
        private int lastDiskSize = -1;
        
        /// <summary>
        /// Context menu for export and clear operations
        /// </summary>
        private ContextMenuStrip miniCtxMenu = new ContextMenuStrip();
        
        /// <summary>
        /// Indicates if step-by-step mode is active
        /// </summary>
        private bool stepByStepEnabled = false;
        
        /// <summary>
        /// Indicates if progressive drawing mode is active
        /// </summary>
        private bool progressiveDrawingMode = false;

        /// <summary>
        /// Initializes the mini graph control with double buffering and context menu
        /// </summary>
        public MiniGraphControl()
        {
            DoubleBuffered = true;
            BackColor = Color.Black;

            var exportPng = new ToolStripMenuItem("Export PNG");
            exportPng.Click += (s, e) => ExportMiniGraphPng();
            var exportCsv = new ToolStripMenuItem("Export CSV");
            exportCsv.Click += (s, e) => ExportMiniGraphCsv();
            var clear = new ToolStripMenuItem("Clear");
            clear.Click += (s, e) => { ClearMiniGraphData(); };
            miniCtxMenu.Items.AddRange(new ToolStripItem[] { exportPng, exportCsv, clear });

            MouseMove += PnlMiniGraph_MouseMove;
            MouseClick += PnlMiniGraph_MouseClick;
        }
        
        /// <summary>
        /// Updates the served sequence based on current animation progress
        /// </summary>
        private void UpdateServedSequenceFromProgress()
        {
            if (persistedFinalRequests == null)
            {
                return;
            }

            int total = persistedFinalRequests.Count;
            if (total == 0)
            {
                servedSequence = new List<int>();
                UpdateServedLabel();
                return;
            }

            float p = Math.Clamp(diagramProgress, 0f, 1f);
            float segmentsToDrawF = p * total;
            int fullSegments = (int)Math.Floor(segmentsToDrawF);

            if (p >= 1f - 1e-6f)
            {
                servedSequence = persistedFinalRequests.ToList();
            }
            else
            {
                servedSequence = persistedFinalRequests.Take(fullSegments).ToList();
            }

            UpdateServedLabel();
        }

        /// <summary>
        /// Enables or disables step-by-step mode for manual progression
        /// </summary>
        public void EnableStepByStep(bool enabled)
        {
            stepByStepEnabled = enabled;
            if (enabled)
            {
                if (persistedFinalRequests != null && persistedFinalRequests.Count > 0)
                {
                    diagramProgress = 0f;
                    UpdateServedSequenceFromProgress();
                }
            }
            else
            {
                SetDiagramProgress(1f);
            }
            Invalidate();
        }

        /// <summary>
        /// Reveals the next step in the visualization sequence
        /// </summary>
        public void NextStep()
        {
            if (persistedFinalRequests == null || persistedFinalRequests.Count == 0) return;
            int total = persistedFinalRequests.Count;
            int cur = servedSequence?.Count ?? 0;
            int nextCount = Math.Min(total, cur + 1);
            if (nextCount <= cur) return;
            float p = nextCount / (float)total;
            SetDiagramProgress(p);
        }

        /// <summary>
        /// Hides the last revealed step in the visualization sequence
        /// </summary>
        public void PrevStep()
        {
            if (persistedFinalRequests == null || persistedFinalRequests.Count == 0) return;
            int total = persistedFinalRequests.Count;
            int cur = servedSequence?.Count ?? 0;
            int prevCount = Math.Max(0, cur - 1);
            float p = (prevCount == 0) ? 0f : (prevCount / (float)total);
            SetDiagramProgress(p);
        }

        /// <summary>
        /// Computes visual parameters based on rectangle size and point density
        /// </summary>
        private void ComputeVisualParams(Rectangle rect, out float markerRadius, out float penWidth, out int maxTickLabels)
        {
            float baseMarker = 4f;
            float basePen = 2f;

            int count = Math.Max(1, ((servedSequence?.Count ?? 0) + 1));
            int nAxis = Math.Max(1, axisTicks?.Distinct().Count() ?? 1);

            float verticalDensity = rect.Height / (float)Math.Max(1, count);
            float horizontalDensity = rect.Width / (float)Math.Max(1, nAxis);

            float scale = Math.Min(1f, Math.Min(verticalDensity / 14f, horizontalDensity / 10f));
            scale = Math.Max(0.35f, scale);

            markerRadius = Math.Max(1f, baseMarker * scale);
            penWidth = Math.Max(0.6f, basePen * scale);

            maxTickLabels = Math.Max(2, (int)Math.Ceiling((nAxis) / 8.0));
        }

        /// <summary>
        /// Returns the pre-built sorted unique axis tick list
        /// </summary>
        private List<int> GetSortedAxisTicks()
        {
            return axisTicks;
        }

        /// <summary>
        /// Maps a cylinder value to its X-axis pixel position
        /// </summary>
        private float MapCylinderToXPosition(int cylinder, List<int> sortedAxis, int left, int width)
        {
            if (sortedAxis == null || sortedAxis.Count == 0)
                return left;

            cylinder = Math.Clamp(cylinder, 0, Math.Max(0, diagramDiskSize - 1));

            int axisIdx = sortedAxis.IndexOf(cylinder);
            if (axisIdx < 0)
            {
                axisIdx = sortedAxis.Count(x => x < cylinder);
            }

            int n = sortedAxis.Count;
            if (n <= 1)
                return left;

            float t = axisIdx / (float)(n - 1);
            return left + t * width;
        }

        /// <summary>
        /// Performs hit testing to find which point is under the mouse cursor
        /// </summary>
        private int HitTestPoint(Point p)
        {
            var fullSeq = BuildFullSequenceWithHead();
            if (fullSeq == null || fullSeq.Count == 0) return -1;
            var rect = ClientRectangle;
            int left = 8, right = rect.Width - 8;
            int w = Math.Max(1, right - left);

            var sorted = GetSortedAxisTicks();
            int n = sorted.Count;
            if (n <= 1) return -1;

            ComputeVisualParams(rect, out float markerRadius, out _, out _);

            float px = p.X;
            float bestDist = float.MaxValue;
            int best = -1;
            for (int i = 0; i < fullSeq.Count; i++)
            {
                float x = MapCylinderToXPosition(fullSeq[i], sorted, left, w);
                float d = Math.Abs(px - x);
                if (d < bestDist) { bestDist = d; best = i; }
            }
            float threshold = Math.Max(8f, markerRadius * 2.5f);
            if (bestDist > threshold) return -1;
            return best;
        }

        /// <summary>
        /// Renders the graph visualization
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            var rect = ClientRectangle;
            using (var lg = new System.Drawing.Drawing2D.LinearGradientBrush(rect, Color.White, Color.FromArgb(245, 248, 250), 90f)) g.FillRectangle(lg, rect);

            if (axisTicks == null || axisTicks.Count == 0) BuildAxisTicks();

            int left = 8, right = rect.Width - 8, top = 26, bottom = rect.Height - 28;
            int w = Math.Max(1, right - left);
            int h = Math.Max(1, bottom - top);

            ComputeVisualParams(rect, out float markerRadius, out float penWidth, out int tickStep);

            using (var axisPen = new Pen(Color.FromArgb(200, 100, 100, 100), 1f))
            {
                g.DrawLine(axisPen, left, top - 12, right, top - 12);
            }

            var sorted = GetSortedAxisTicks();

            if (sorted.Count > 0)
            {
                int n = sorted.Count;
                using var tickPen = new Pen(Color.FromArgb(200, 150, 150, 150));
                using var font = new Font(FontFamily.GenericSansSerif, Math.Max(7f, 8f * (markerRadius / 4f)));
                
                for (int i = 0; i < n; i++)
                {
                    float x = MapCylinderToXPosition(sorted[i], sorted, left, w);
                    g.DrawLine(tickPen, x, top - 16, x, top - 8);
                    var s = sorted[i].ToString();
                    var sz = g.MeasureString(s, font);
                    g.DrawString(s, font, Brushes.DimGray, x - sz.Width / 2f, top - 26);
                }
            }

            if (persistedFinalRequests != null && persistedFinalRequests.Count > 0)
            {
                DrawPathProgressive(g, rect, left, top, w, h, markerRadius, penWidth, sorted);
            }
            else
            {
                var seq = BuildFullSequenceWithHead();
                if (seq != null && seq.Count > 0 && sorted.Count > 0)
                {
                    int nAxis = sorted.Count;
                    var points = new List<PointF>(seq.Count);
                    for (int i = 0; i < seq.Count; i++)
                    {
                        float x = MapCylinderToXPosition(seq[i], sorted, left, w);
                        float y = top + (i / (float)Math.Max(1, seq.Count - 1)) * h;
                        points.Add(new PointF(x, y));
                    }

                    if (points.Count > 1)
                    {
                        using (var shadowPen = new Pen(Color.FromArgb(40, 0, 0, 0), penWidth + 2f))
                        {
                            for (int i = 0; i < points.Count - 1; i++)
                                g.DrawLine(shadowPen, points[i].X + 2, points[i].Y + 2, points[i + 1].X + 2, points[i + 1].Y + 2);
                        }
                    }

                    using var pen = new Pen(Color.FromArgb(200, 34, 139, 34), penWidth);
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    using var labelFont = new Font(FontFamily.GenericSansSerif, Math.Max(7f, 8f * (markerRadius / 4f)), FontStyle.Regular);

                    for (int i = 0; i < points.Count - 1; i++)
                    {
                        var a = points[i];
                        var b = points[i + 1];
                        g.DrawLine(pen, a, b);
                        float ax = a.X + (b.X - a.X) * 0.5f;
                        float ay = a.Y + (b.Y - a.Y) * 0.5f;
                        DrawArrowhead(g, ax, ay, (float)Math.Atan2(b.Y - a.Y, b.X - a.X), markerRadius);

                        int distance = Math.Abs(seq[i] - seq[i + 1]);
                        DrawSegmentLabel(g, a, b, distance, labelFont, Color.FromArgb(220, 34, 139, 34));
                    }
                    
                    using var fillServed = new SolidBrush(Color.FromArgb(220, 34, 139, 34));
                    using var fillHead = new SolidBrush(Color.FromArgb(220, 30, 144, 255));
                    using var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0));

                    for (int i = 0; i < points.Count; i++)
                    {
                        var pnt = points[i];
                        g.FillEllipse(shadowBrush, pnt.X - markerRadius + 2, pnt.Y - markerRadius + 2, markerRadius * 2, markerRadius * 2);

                        if (i == 0)
                        {
                            g.FillEllipse(fillHead, pnt.X - markerRadius, pnt.Y - markerRadius, markerRadius * 2, markerRadius * 2);
                        }
                        else
                        {
                            g.FillEllipse(fillServed, pnt.X - markerRadius, pnt.Y - markerRadius, markerRadius * 2, markerRadius * 2);
                        }
                    }
                }
                else
                {
                    if (sorted.Count > 0)
                    {
                        float x = MapCylinderToXPosition(diagramHeadPosition, sorted, left, w);
                        float y = top;
                        using var fillHead = new SolidBrush(Color.FromArgb(220, 30, 144, 255));
                        using var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0));
                        g.FillEllipse(shadowBrush, x - markerRadius + 2, y - markerRadius + 2, markerRadius * 2, markerRadius * 2);
                        g.FillEllipse(fillHead, x - markerRadius, y - markerRadius, markerRadius * 2, markerRadius * 2);
                    }
                }
            }

            UpdateServedLabel();
            using var f2 = new Font(FontFamily.GenericSansSerif, Math.Max(7f, 9f * (markerRadius / 4f)), FontStyle.Bold);
            var labelText = ServedLabel?.Text ?? $"Served: {servedSequence.Count}";
            g.DrawString(labelText, f2, Brushes.DimGray, new PointF(6, rect.Height - 18));
        }

        /// <summary>
        /// Draws the path with progressive revelation based on animation progress
        /// </summary>
        private void DrawPathProgressive(Graphics g, Rectangle rect, int left, int top, int w, int h, float markerRadius, float penWidth, List<int> sorted)
        {
            if (persistedFinalRequests == null || persistedFinalRequests.Count == 0) return;

            var seq = new List<int> { diagramHeadPosition };
            seq.AddRange(persistedFinalRequests);

            int totalSegments = Math.Max(1, seq.Count - 1);
            float totalProgress = Math.Clamp(diagramProgress, 0f, 1f);
            float segmentsToDrawF = totalProgress * totalSegments;
            int fullSegments = (int)Math.Floor(segmentsToDrawF);
            float partial = segmentsToDrawF - fullSegments;

            int nAxis = sorted.Count;

            var pts = new List<PointF>(seq.Count);
            for (int i = 0; i < seq.Count; i++)
            {
                float x = MapCylinderToXPosition(seq[i], sorted, left, w);
                float y = top + (i / (float)Math.Max(1, seq.Count - 1)) * h;
                pts.Add(new PointF(x, y));
            }

            using var pen = new Pen(Color.FromArgb(220, 34, 139, 34), penWidth);
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var labelFont = new Font(FontFamily.GenericSansSerif, Math.Max(7f, 8f * (markerRadius / 4f)), FontStyle.Regular);

            for (int i = 0; i < fullSegments && i < pts.Count - 1; i++)
            {
                var a = pts[i];
                var b = pts[i + 1];
                g.DrawLine(pen, a, b);
                float ax = a.X + (b.X - a.X) * 0.5f;
                float ay = a.Y + (b.Y - a.Y) * 0.5f;
                DrawArrowhead(g, ax, ay, (float)Math.Atan2(b.Y - a.Y, b.X - a.X), markerRadius);

                int distance = Math.Abs(seq[i] - seq[i + 1]);
                DrawSegmentLabel(g, a, b, distance, labelFont, Color.FromArgb(220, 34, 139, 34));
            }

            PointF? partialPoint = null;
            if (partial > 1e-6f && fullSegments < pts.Count - 1)
            {
                var a = pts[fullSegments];
                var b = pts[fullSegments + 1];
                var mid = new PointF(a.X + (b.X - a.X) * partial, a.Y + (b.Y - a.Y) * partial);
                g.DrawLine(pen, a, mid);
                float ax = a.X + (mid.X - a.X) * 0.5f;
                float ay = a.Y + (mid.Y - a.Y) * 0.5f;
                DrawArrowhead(g, ax, ay, (float)Math.Atan2(mid.Y - a.Y, mid.X - a.X), markerRadius * 0.8f);
                partialPoint = mid;

                int fullDistance = Math.Abs(seq[fullSegments] - seq[fullSegments + 1]);
                DrawSegmentLabel(g, a, b, fullDistance, labelFont, Color.FromArgb(140, 34, 139, 34));
            }

            using var fill = new SolidBrush(Color.FromArgb(220, 34, 139, 34));
            using var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0));

            int markersToShow = Math.Min(pts.Count, fullSegments + 1);
            for (int i = 0; i < markersToShow; i++)
            {
                var p = pts[i];
                g.FillEllipse(shadowBrush, p.X - markerRadius + 2, p.Y - markerRadius + 2, markerRadius * 2, markerRadius * 2);
                g.FillEllipse(fill, p.X - markerRadius, p.Y - markerRadius, markerRadius * 2, markerRadius * 2);
            }

            if (partialPoint.HasValue)
            {
                var p = partialPoint.Value;
                g.FillEllipse(shadowBrush, p.X - markerRadius + 2, p.Y - markerRadius + 2, markerRadius * 2 * 0.9f, markerRadius * 2 * 0.9f);
                g.FillEllipse(fill, p.X - markerRadius * 0.9f, p.Y - markerRadius * 0.9f, markerRadius * 2 * 0.9f, markerRadius * 2 * 0.9f);
            }
        }

        /// <summary>
        /// Draws a distance label for a segment
        /// </summary>
        private void DrawSegmentLabel(Graphics g, PointF a, PointF b, int distance, Font font, Color textColor)
        {
            var mid = new PointF((a.X + b.X) * 0.5f, (a.Y + b.Y) * 0.5f);
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            float len = (float)Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy));
            float nx = -dy / len;
            float ny = dx / len;
            float offset = Math.Max(6f, len * 0.03f);
            var labelPos = new PointF(mid.X + nx * offset, mid.Y + ny * offset);

            string txt = distance.ToString();
            var sz = g.MeasureString(txt, font);

            var bgRect = new RectangleF(labelPos.X - sz.Width / 2f - 4f, labelPos.Y - sz.Height / 2f - 2f, sz.Width + 8f, sz.Height + 4f);
            using var bgBrush = new SolidBrush(Color.FromArgb(180, 250, 250, 250));
            using var borderPen = new Pen(Color.FromArgb(200, 200, 200, 200));
            g.FillRectangle(bgBrush, bgRect);
            g.DrawRectangle(borderPen, bgRect.X, bgRect.Y, bgRect.Width, bgRect.Height);

            using var txtBrush = new SolidBrush(textColor);
            g.DrawString(txt, font, txtBrush, labelPos.X - sz.Width / 2f, labelPos.Y - sz.Height / 2f);
        }

        /// <summary>
        /// Draws an arrowhead at the specified position and angle
        /// </summary>
        private void DrawArrowhead(Graphics g, float cx, float cy, float angle, float markerRadius)
        {
            float len = Math.Max(6f, markerRadius * 3f);
            float w = Math.Max(3f, markerRadius * 1.5f);
            var p1 = new PointF(cx, cy);
            var p2 = new PointF(cx - len * (float)Math.Cos(angle) + w * (float)Math.Sin(angle), cy - len * (float)Math.Sin(angle) - w * (float)Math.Cos(angle));
            var p3 = new PointF(cx - len * (float)Math.Cos(angle) - w * (float)Math.Sin(angle), cy - len * (float)Math.Sin(angle) + w * (float)Math.Cos(angle));
            using var brush = new SolidBrush(Color.Green);
            g.FillPolygon(brush, new PointF[] { p1, p2, p3 });
        }

        /// <summary>
        /// Updates the served label with current count
        /// </summary>
        private void UpdateServedLabel()
        {
            if (ServedLabel != null)
                ServedLabel.Text = $"Served: {servedSequence.Count}";
        }

        /// <summary>
        /// Builds the axis tick marks from current state
        /// </summary>
        private void BuildAxisTicks()
        {
            var set = new HashSet<int>();
            set.Add(0);
            set.Add(Math.Max(0, diagramDiskSize - 1));

            if (diagramRequests != null)
            {
                foreach (var r in diagramRequests) set.Add(Math.Clamp(r, 0, Math.Max(0, diagramDiskSize - 1)));
            }

            if (persistedFinalRequests != null)
            {
                foreach (var r in persistedFinalRequests) set.Add(Math.Clamp(r, 0, Math.Max(0, diagramDiskSize - 1)));
            }

            if (servedSequence != null)
            {
                foreach (var r in servedSequence) set.Add(Math.Clamp(r, 0, Math.Max(0, diagramDiskSize - 1)));
            }

            set.Add(Math.Clamp(diagramHeadPosition, 0, Math.Max(0, diagramDiskSize - 1)));

            axisTicks = set.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Ensures axis is initialized with provided parameters, rebuilding only if changed
        /// </summary>
        public void EnsureAxis(IEnumerable<int>? pending, int headPosition, int diskSize = 200)
        {
            var incoming = (pending ?? Enumerable.Empty<int>()).ToList();
            var snap = string.Join(",", incoming.OrderBy(x => x));
            if (string.Equals(lastPendingSnapshot, snap, StringComparison.Ordinal)
                && lastHeadPosition == headPosition
                && lastDiskSize == diskSize)
            {
                return;
            }

            diagramRequests = incoming;
            diagramHeadPosition = Math.Clamp(headPosition, 0, Math.Max(1, diskSize) - 1);
            diagramDiskSize = Math.Max(1, diskSize);

            BuildAxisTicks();

            lastPendingSnapshot = snap;
            lastHeadPosition = diagramHeadPosition;
            lastDiskSize = diagramDiskSize;

            UpdateOverrideDiagramText();
            Invalidate();
        }

        /// <summary>
        /// Sets the complete diagram data including requests, head position, and disk size
        /// </summary>
        public void SetDiagramData(IEnumerable<int>? requests, int headPosition, int diskSize = 200, bool preservePersistedFinalRequests = false)
        {
            var incoming = (requests ?? Enumerable.Empty<int>()).ToList();

            
            if (progressiveDrawingMode)
            {
                persistedDiagramText = null;
                persistedFinalRequests = null;
            }
            else if (incoming.Count > 0)
            {
                persistedDiagramText = null;
                if (!preservePersistedFinalRequests) persistedFinalRequests = null;
            }

            diagramRequests = incoming;
            diagramHeadPosition = Math.Clamp(headPosition, 0, Math.Max(1, diskSize) - 1);
            diagramDiskSize = Math.Max(1, diskSize);
            diagramProgress = Math.Clamp(diagramProgress, 0f, 1f);
            try { diagramAnimCts?.Cancel(); } catch { }

            BuildAxisTicks();

              if (persistedFinalRequests != null && !progressiveDrawingMode)
            {
                if (diagramProgress >= 1f)
                    servedSequence = persistedFinalRequests.ToList();
                else
                    servedSequence = new List<int>();
            }
            else
            {
                servedSequence = servedSequence ?? new List<int>();
            }

            UpdateServedLabel();
            Invalidate();

            UpdateOverrideDiagramText();
        }

        /// <summary>
        /// Sets the final predetermined visit order for visualization
        /// </summary>
        public void SetFinalVisitOrder(IEnumerable<int> visitOrder)
        {
          
            if (progressiveDrawingMode)
            {
                return;
            }
            
            persistedFinalRequests = (visitOrder ?? Enumerable.Empty<int>()).ToList();
            BuildAxisTicks();
            if (diagramProgress >= 1f)
                servedSequence = persistedFinalRequests.ToList();
            UpdateServedLabel();
            Invalidate();

            UpdateOverrideDiagramText();
        }

        /// <summary>
        /// Notifies the graph that a cylinder has been served
        /// </summary>
        public void NotifyServed(int cylinder)
        {
            servedSequence.Add(cylinder);
            BuildAxisTicks();
            UpdateServedLabel();
            Invalidate();
        }

        /// <summary>
        /// Clears the progressive served sequence without clearing the final visit order
        /// </summary>
        public void ClearServedSequence()
        {
            servedSequence.Clear();
            BuildAxisTicks();
            UpdateServedLabel();
            Invalidate();
        }

        /// <summary>
        /// Builds cumulative distance formulas as a formatted string
        /// </summary>
        private static string BuildCumulativeFormulas(IList<int> seq)
        {
            if (seq == null || seq.Count < 2) return string.Empty;

            var diffs = new List<int>(seq.Count - 1);
            long total = 0;
            for (int i = 1; i < seq.Count; i++)
            {
                int d = Math.Abs(seq[i - 1] - seq[i]);
                diffs.Add(d);
                total += d;
            }

            var sb = new StringBuilder();
            for (int inst = 0; inst < diffs.Count; inst++)
            {
                sb.Append($"{inst + 1}. ");
                long instanceSum = 0;
                for (int j = 0; j <= inst; j++)
                {
                    int a = seq[j];
                    int b = seq[j + 1];
                    int diff = diffs[j];
                    instanceSum += diff;

                    sb.Append($"|{a}-{b}|");
                    if (j < inst) sb.Append(" + ");
                }

                sb.Append($" = {instanceSum}");
                if (inst < diffs.Count - 1) sb.AppendLine();
            }

            if (diffs.Count > 0)
            {
                sb.AppendLine();
                sb.Append($"Total = {total}");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Computes the total seek distance for a sequence
        /// </summary>
        private static long ComputeTotalDistance(IList<int> seq)
        {
            if (seq == null || seq.Count < 2) return 0;
            long total = 0;
            for (int i = 1; i < seq.Count; i++)
            {
                total += Math.Abs(seq[i - 1] - seq[i]);
            }
            return total;
        }

        /// <summary>
        /// Updates the formula text box with distance calculations
        /// </summary>
        private void UpdateOverrideDiagramText()
        {
            if (FormulaBox == null) return;

            if ((diagramRequests == null || diagramRequests.Count == 0) && !string.IsNullOrEmpty(persistedDiagramText))
            {
                FormulaBox.Text = persistedDiagramText!;
                return;
            }

            if (diagramRequests == null || diagramRequests.Count == 0)
            {
                FormulaBox.Text = "No pending requests";
                return;
            }

            var effectiveRequests = (diagramProgress >= 1f - 1e-6f && persistedFinalRequests != null)
                ? persistedFinalRequests
                : diagramRequests;

            var seq = new List<int> { diagramHeadPosition };
            seq.AddRange(effectiveRequests);

            var sb = new StringBuilder();
            var full = BuildCumulativeFormulas(seq);
            sb.Append(full);

            long predicted = ComputeTotalDistance(seq);
            sb.AppendLine();
            sb.AppendLine();
            sb.Append($"Predicted distance (this visit order) = {predicted}");

            persistedDiagramText = sb.ToString();

            Action updateAction = () =>
            {
                try
                {
                    FormulaBox.SuspendLayout();
                    FormulaBox.Text = sb.ToString();
                    FormulaBox.SelectionStart = 0;
                    FormulaBox.SelectionLength = 0;
                    FormulaBox.ScrollToCaret();
                }
                finally
                {
                    FormulaBox.ResumeLayout();
                }
            };

            if (FormulaBox.InvokeRequired)
                FormulaBox.Invoke(updateAction);
            else
                updateAction();
        }

        /// <summary>
        /// Sets the animation progress value (0.0 to 1.0)
        /// </summary>
        public void SetDiagramProgress(float progress)
        {
            diagramProgress = Math.Clamp(progress, 0f, 1f);
            UpdateServedSequenceFromProgress();
            Invalidate();
        }

        /// <summary>
        /// Animates the visit order progressively over time
        /// </summary>
        public async Task AnimateVisitOrderAsync(IEnumerable<int> visitOrder, int startHead, TimeSpan perSegment, CancellationToken token = default)
        {
            diagramAnimCts?.Cancel();
            diagramAnimCts = CancellationTokenSource.CreateLinkedTokenSource(token);
            var ct = diagramAnimCts.Token;

            var reqs = (visitOrder ?? Enumerable.Empty<int>()).ToList();
            persistedFinalRequests = reqs.ToList();
            SetDiagramData(reqs, startHead, diagramDiskSize, preservePersistedFinalRequests: true);

            int segments = Math.Max(0, reqs.Count);
            if (segments == 0)
            {
                SetDiagramProgress(1f);
                return;
            }

            try
            {
                for (int s = 0; s < segments; s++)
                {
                    ct.ThrowIfCancellationRequested();
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    while (sw.Elapsed < perSegment)
                    {
                        ct.ThrowIfCancellationRequested();
                        float frac = (float)(sw.Elapsed.TotalMilliseconds / Math.Max(1.0, perSegment.TotalMilliseconds));
                        frac = Math.Clamp(frac, 0f, 1f);
                        float progress = ((float)s + frac) / (float)segments;
                        SetDiagramProgress(progress);
                        await Task.Delay(16, ct);
                    }

                    SetDiagramProgress(((float)(s + 1)) / (float)segments);
                    await Task.Delay(40, ct);
                }

                SetDiagramProgress(1f);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (diagramAnimCts != null && diagramAnimCts.IsCancellationRequested)
                {
                    diagramAnimCts.Dispose();
                    diagramAnimCts = null;
                }
            }
        }

        /// <summary>
        /// Stops any running diagram animation
        /// </summary>
        public void StopDiagramAnimation()
        {
            try { diagramAnimCts?.Cancel(); } catch { }
            diagramAnimCts?.Dispose();
            diagramAnimCts = null;
        }

        /// <summary>
        /// Clears all persisted diagram data
        /// </summary>
        public void ClearPersistedDiagram()
        {
            persistedDiagramText = null;
            persistedFinalRequests = null;
            progressiveDrawingMode = false;
            UpdateOverrideDiagramText();
            servedSequence.Clear();
            axisTicks.Clear();
            Invalidate();
        }

        /// <summary>
        /// Builds an axis list from disk size and pending requests
        /// </summary>
        public List<int> BuildAxisListFromState(int diskSize, IEnumerable<int> pending)
        {
            var set = new HashSet<int>();
            set.Add(0);
            set.Add(Math.Max(0, diskSize - 1));
            foreach (var r in pending) set.Add(Math.Clamp(r, 0, Math.Max(0, diskSize - 1)));
            return set.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Builds a full sequence starting with the head position followed by served items
        /// </summary>
        private List<int> BuildFullSequenceWithHead()
        {
            var seq = new List<int> { diagramHeadPosition };
            if (servedSequence != null && servedSequence.Count > 0) seq.AddRange(servedSequence);
            return seq;
        }

        /// <summary>
        /// Starts progressive drawing mode, clearing predictions
        /// </summary>
        public void StartProgressiveDrawing()
        {
            progressiveDrawingMode = true;
            persistedFinalRequests = null;
            persistedDiagramText = null;
            servedSequence.Clear();
            diagramProgress = 0f;
            UpdateServedLabel();
            Invalidate();
        }

        /// <summary>
        /// Stops progressive drawing mode, allowing predictions again
        /// </summary>
        public void StopProgressiveDrawing()
        {
            progressiveDrawingMode = false;
        }

        /// <summary>
        /// Gets whether progressive drawing mode is active
        /// </summary>
        public bool IsProgressiveDrawing => progressiveDrawingMode;

        /// <summary>
        /// Clears all graph data
        /// </summary>
        private void ClearMiniGraphData()
        {
            servedSequence.Clear();
            axisTicks.Clear();
            UpdateServedLabel();
            Invalidate();
        }

        /// <summary>
        /// Exports the served sequence to a CSV file
        /// </summary>
        private void ExportMiniGraphCsv()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Index,ServedCylinder");
                for (int i = 0; i < servedSequence.Count; i++) sb.AppendLine($"{i},{servedSequence[i]}");

                var dlg = new SaveFileDialog { Filter = "CSV files|*.csv", DefaultExt = "csv" };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(dlg.FileName, sb.ToString());
                }
            }
            catch { }
        }

        /// <summary>
        /// Exports the graph as a PNG image
        /// </summary>
        private void ExportMiniGraphPng()
        {
            try
            {
                using var bmp = new Bitmap(Width, Height);
                DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                var dlg = new SaveFileDialog { Filter = "PNG Image|*.png", DefaultExt = "png" };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    bmp.Save(dlg.FileName, System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            catch { }
        }

        /// <summary>
        /// Handles mouse click events, showing context menu on right-click
        /// </summary>
        private void PnlMiniGraph_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                miniCtxMenu.Show(this, e.Location);
            }
        }

        /// <summary>
        /// Handles mouse move events for hover effects
        /// </summary>
        private void PnlMiniGraph_MouseMove(object? sender, MouseEventArgs e)
        {
            var fullSeq = BuildFullSequenceWithHead();
            if (fullSeq == null || fullSeq.Count == 0) return;
            var idx = HitTestPoint(e.Location);
            if (idx >= 0 && idx < fullSeq.Count)
            {
                Invalidate();
            }
        }
    }
}
