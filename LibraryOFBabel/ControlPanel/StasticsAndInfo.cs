using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryOFBabel.Simulation;
using LibraryOFBabel.Simulation.Algorithms;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using System.IO;

namespace LibraryOFBabel.ControlPanel
{
    /// <summary>
    /// Control displaying simulation statistics, formulas, and predictions
    /// </summary>
    public partial class StasticsAndInfo : UserControl
    {
        /// <summary>
        /// Panel showing upcoming request queue
        /// </summary>
        public UpcomingRequestsPanel? UpcomingPanel { get; set; }

        /// <summary>
        /// External panel hosting the mini-graph visualization
        /// </summary>
        public Panel? MiniGraphPanel { get; private set; }
        
        /// <summary>
        /// Label displaying the count of served requests in mini-graph
        /// </summary>
        public Label? MiniServedLabel { get; private set; }

        /// <summary>
        /// Current pending cylinder requests for diagram
        /// </summary>
        private List<int> diagramRequests = new List<int>();
        
        /// <summary>
        /// Current disk head position for diagram
        /// </summary>
        private int diagramHeadPosition = 0;
        
        /// <summary>
        /// Total disk size for diagram
        /// </summary>
        private int diagramDiskSize = 200;

        /// <summary>
        /// Animation progress from 0.0 to 1.0
        /// </summary>
        private float diagramProgress = 1f;

        /// <summary>
        /// Cancellation token source for diagram animations
        /// </summary>
        private CancellationTokenSource? diagramAnimCts;

        /// <summary>
        /// Cached diagram formula text persisted until reset
        /// </summary>
        private string? persistedDiagramText;

        /// <summary>
        /// Complete visit order used for final formula calculations
        /// </summary>
        private List<int>? persistedFinalRequests;

        /// <summary>
        /// Indicates if step-by-step mode is currently active
        /// </summary>
        private bool isStepByStepMode = false;

        /// <summary>
        /// Indicates if simulation playback is currently running
        /// </summary>
        private bool isSimulationActive = false;

        /// <summary>
        /// Cached statistics from last update
        /// </summary>
        private SimulationStats? lastStats;

        /// <summary>
        /// Initializes the statistics control and tooltips
        /// </summary>
        public StasticsAndInfo()
        {
            InitializeComponent();
            InitializeTooltips();
        }

        /// <summary>
        /// Configures tooltips for user guidance
        /// </summary>
        private void InitializeTooltips()
        {
            var tooltip = new ToolTip
            {
                AutoPopDelay = 5000,
                InitialDelay = 500,
                ReshowDelay = 100,
                ShowAlways = true
            };

            tooltip.SetToolTip(txtBoxSeekDistance, "Total seek distance calculated from the formula above.\nIncludes both completed and predicted movements.");
            tooltip.SetToolTip(label9, "Summary of the total seek distance");
            tooltip.SetToolTip(txtShowFormula, "Step-by-step calculation of seek distances.\nShows the formula breakdown and totals.");
        }

        /// <summary>
        /// Enables or disables step-by-step mode for prediction updates
        /// </summary>
        public void SetStepByStepMode(bool enabled)
        {
            isStepByStepMode = enabled;
            if (enabled)
            {
                isSimulationActive = false;
            }
        }

        /// <summary>
        /// Marks simulation playback as started to prevent prediction updates
        /// </summary>
        public void NotifySimulationStarted()
        {
            if (!isStepByStepMode)
            {
                isSimulationActive = true;
            }
        }

        /// <summary>
        /// Marks simulation playback as stopped to allow prediction updates
        /// </summary>
        public void NotifySimulationStopped()
        {
            isSimulationActive = false;
        }

        /// <summary>
        /// Clears cached predictions to force recalculation
        /// </summary>
        public void ForcePredictionRefresh()
        {
            persistedFinalRequests = null;
            persistedDiagramText = null;
        }

        /// <summary>
        /// Assigns the mini-graph host controls and wires event handlers
        /// </summary>
        public void SetMiniGraphHost(Panel panel, Label? servedLabel)
        {
            if (MiniGraphPanel != null && !(MiniGraphPanel is MiniGraphControl))
            {
                try
                {
                    MiniGraphPanel.Paint -= PnlMiniGraph_Paint;
                    MiniGraphPanel.MouseMove -= PnlMiniGraph_MouseMove;
                    MiniGraphPanel.MouseClick -= PnlMiniGraph_MouseClick;
                }
                catch { }
            }

            MiniGraphPanel = panel ?? throw new ArgumentNullException(nameof(panel));
            MiniServedLabel = servedLabel;

            if (panel is MiniGraphControl mgc)
            {
                mgc.FormulaBox = this.txtShowFormula;
                mgc.ServedLabel = servedLabel;
                mgc.Invalidate();
            }
            else
            {
                MiniGraphPanel.Paint += PnlMiniGraph_Paint;
                MiniGraphPanel.MouseMove += PnlMiniGraph_MouseMove;
                MiniGraphPanel.MouseClick += PnlMiniGraph_MouseClick;
                MiniGraphPanel.BackColor = Color.Black;
            }
        }

        /// <summary>
        /// Handles mouse click events for fallback panel
        /// </summary>
        private void PnlMiniGraph_MouseClick(object? sender, MouseEventArgs e)
        {
        }

        /// <summary>
        /// Handles mouse move events for fallback panel
        /// </summary>
        private void PnlMiniGraph_MouseMove(object? sender, MouseEventArgs e)
        {
        }

        /// <summary>
        /// Renders fallback content when MiniGraphControl is not available
        /// </summary>
        private void PnlMiniGraph_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var rect = MiniGraphPanel?.ClientRectangle ?? Rectangle.Empty;
            using (var f = new Font(FontFamily.GenericSansSerif, 9f))
            {
                g.DrawString("Mini graph host not available. Use MiniGraphControl for full visuals.", f, Brushes.Gray, new PointF(6, 6));
            }
        }

        /// <summary>
        /// Builds cumulative distance formulas from a cylinder sequence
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
        /// Computes total seek distance for a cylinder sequence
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
        private void UpdateOverrideDiagramText(SimulationStats? stats = null)
        {
            if (txtShowFormula == null) return;

            if ((diagramRequests == null || diagramRequests.Count == 0) && !string.IsNullOrEmpty(persistedDiagramText))
            {
                txtShowFormula.Text = persistedDiagramText!;
                UpdateSeekDistanceFromFormula(persistedDiagramText);
                return;
            }

            if (diagramRequests == null || diagramRequests.Count == 0)
            {
                txtShowFormula.Text = "No pending requests";
                if (txtBoxSeekDistance != null)
                {
                    txtBoxSeekDistance.Text = "0";
                }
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

            long alreadyMoved = 0;
            if (stats != null)
            {
                alreadyMoved = stats.TotalSeekDistance;
            }
            else if (lastStats != null)
            {
                alreadyMoved = lastStats.TotalSeekDistance;
            }
            else
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(txtBoxDistanceMoved.Text))
                        long.TryParse(txtBoxDistanceMoved.Text, out alreadyMoved);
                }
                catch { alreadyMoved = 0; }
            }

            long combined = alreadyMoved + predicted;

            sb.AppendLine();
            sb.AppendLine();
            sb.Append($"Predicted distance (this visit order) = {predicted}");
            sb.AppendLine();
            sb.Append($"Total including already moved = {combined}");

            persistedDiagramText = sb.ToString();

            UpdateSeekDistanceTextBox(combined);

            Action updateAction = () =>
            {
                try
                {
                    txtShowFormula.SuspendLayout();
                    txtShowFormula.Text = sb.ToString();
                    txtShowFormula.SelectionStart = 0;
                    txtShowFormula.SelectionLength = 0;
                    txtShowFormula.ScrollToCaret();
                }
                finally
                {
                    txtShowFormula.ResumeLayout();
                }
            };

            if (txtShowFormula.InvokeRequired)
            {
                txtShowFormula.Invoke(updateAction);
            }
            else
            {
                updateAction();
            }
        }

        /// <summary>
        /// Extracts and updates seek distance from formula text
        /// </summary>
        private void UpdateSeekDistanceFromFormula(string formulaText)
        {
            if (txtBoxSeekDistance == null || string.IsNullOrEmpty(formulaText))
                return;

            try
            {
                var lines = formulaText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.StartsWith("Total including already moved = ", StringComparison.OrdinalIgnoreCase))
                    {
                        var valueStr = line.Substring("Total including already moved = ".Length).Trim();
                        if (long.TryParse(valueStr, out var total))
                        {
                            UpdateSeekDistanceTextBox(total);
                            return;
                        }
                    }
                }
                
                foreach (var line in lines)
                {
                    if (line.StartsWith("Total = ", StringComparison.OrdinalIgnoreCase))
                    {
                        var valueStr = line.Substring("Total = ".Length).Trim();
                        if (long.TryParse(valueStr, out var total))
                        {
                            UpdateSeekDistanceTextBox(total);
                            return;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Updates seek distance text box in a thread-safe manner
        /// </summary>
        private void UpdateSeekDistanceTextBox(long distance)
        {
            if (txtBoxSeekDistance == null)
                return;

            Action updateAction = () =>
            {
                try
                {
                    txtBoxSeekDistance.Text = distance.ToString();
                }
                catch { }
            };

            if (txtBoxSeekDistance.InvokeRequired)
            {
                txtBoxSeekDistance.Invoke(updateAction);
            }
            else
            {
                updateAction();
            }
        }

        /// <summary>
        /// Sets animation progress value (0.0 to 1.0)
        /// </summary>
        public void SetDiagramProgress(float progress)
        {
            diagramProgress = Math.Clamp(progress, 0f, 1f);
            if (MiniGraphPanel is MiniGraphControl mgc) mgc.SetDiagramProgress(progress);
            else MiniGraphPanel?.Invalidate();
        }

        /// <summary>
        /// Animates the visit order progressively over time
        /// </summary>
        public async Task AnimateVisitOrderAsync(IEnumerable<int> visitOrder, int startHead, TimeSpan perSegment, CancellationToken token = default)
        {
            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                await mgc.AnimateVisitOrderAsync(visitOrder, startHead, perSegment, token);
                return;
            }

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
            try
            {
                diagramAnimCts?.Cancel();
            }
            catch { }
            diagramAnimCts?.Dispose();
            diagramAnimCts = null;

            if (MiniGraphPanel is MiniGraphControl mgc) mgc.StopDiagramAnimation();
        }

        /// <summary>
        /// Clears all persisted diagram data and resets display
        /// </summary>
        public void ClearPersistedDiagram()
        {
            persistedDiagramText = null;
            persistedFinalRequests = null;
            UpdateOverrideDiagramText(lastStats);
            
            if (txtBoxSeekDistance != null)
            {
                txtBoxSeekDistance.Text = "0";
            }
            
            if (MiniGraphPanel is MiniGraphControl mgc) mgc.ClearPersistedDiagram();
        }

        /// <summary>
        /// Starts progressive drawing mode in mini-graph
        /// </summary>
        public void StartProgressiveDrawing()
        {
            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                mgc.StartProgressiveDrawing();
            }
        }

        /// <summary>
        /// Stops progressive drawing mode in mini-graph
        /// </summary>
        public void StopProgressiveDrawing()
        {
            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                mgc.StopProgressiveDrawing();
            }
        }

        /// <summary>
        /// Updates the current head position display
        /// </summary>
        public void UpdateHeadPosition(int pos)
        {
            txtBoxCurrentHeadPos.Text = pos.ToString();
        }

        /// <summary>
        /// Updates the total seek time display
        /// </summary>
        public void UpdateTotalSeekTime(long totalSeekDistance)
        {
            txtBoxTotalSeekTime.Text = totalSeekDistance.ToString();
        }

        /// <summary>
        /// Updates the average seek time display
        /// </summary>
        public void UpdateAverageSeekTime(double average)
        {
            txtBoxAverageSeekTime.Text = average.ToString("F2");
        }

        /// <summary>
        /// Populates all statistics from current simulation state
        /// </summary>
        public void PopulateFromState(SimulationState state, SimulationStats stats)
        {
            if (state == null || stats == null) return;

            lastStats = stats;

            txtBoxTotalSeekTime.Text = stats.TotalSeekDistance.ToString();
            txtBoxAverageSeekTime.Text = stats.AverageSeek.ToString("F2");
            txtBoxNumofReqServed.Text = stats.RequestsServed.ToString();
            txtBoxCurrentHeadPos.Text = state.HeadPosition.ToString();
            txtBoxCurrentDirection.Text = (state.Direction >= 0) ? "Right/Increasing" : "Left/Decreasing";
            txtBoxDistanceMoved.Text = stats.TotalSeekDistance.ToString();
            

            bool shouldUpdatePrediction = false;

            if (isStepByStepMode)
            {
                shouldUpdatePrediction = state.PendingRequests.Any();
            }
            else if (!isSimulationActive)
            {
                shouldUpdatePrediction = (persistedFinalRequests == null || persistedFinalRequests.Count == 0)
                                         && state.PendingRequests.Any();
            }

            switch (state.Algorithm)
            {
                case SchedulingAlgorithm.FCFS:
                    {
                        var simf = FCFS.Simulate(state);
                        if (simf.VisitOrder != null && simf.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + simf.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + simf.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + simf.TotalDistance) / (stats.RequestsServed + simf.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(true);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(simf.VisitOrder);
                        }
                        break;
                    }

                case SchedulingAlgorithm.SSTF:
                    {
                        var sims = SSTF.Simulate(state);
                        if (sims.VisitOrder != null && sims.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + sims.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + sims.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + sims.TotalDistance) / (stats.RequestsServed + sims.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(false);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(sims.VisitOrder);
                        }
                        break;
                    }

                case SchedulingAlgorithm.SCAN:
                    {
                        var simscan = SCAN.Simulate(state, circular: false);
                        if (simscan.VisitOrder != null && simscan.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + simscan.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + simscan.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + simscan.TotalDistance) / (stats.RequestsServed + simscan.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(false);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(simscan.VisitOrder);
                        }
                        break;
                    }

                case SchedulingAlgorithm.CSCAN:
                    {
                        var simcscan = SCAN.Simulate(state, circular: true);
                        if (simcscan.VisitOrder != null && simcscan.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + simcscan.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + simcscan.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + simcscan.TotalDistance) / (stats.RequestsServed + simcscan.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(false);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(simcscan.VisitOrder);
                        }
                        break;
                    }

                case SchedulingAlgorithm.LOOK:
                    {
                        var simlook = LOOK.Simulate(state, circular: false);
                        if (simlook.VisitOrder != null && simlook.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + simlook.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + simlook.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + simlook.TotalDistance) / (stats.RequestsServed + simlook.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(false);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(simlook.VisitOrder);
                        }
                        break;
                    }

                case SchedulingAlgorithm.CLOOK:
                    {
                        var simclook = CLOOK.Simulate(state);
                        if (simclook.VisitOrder != null && simclook.TotalDistance >= 0)
                        {
                            txtBoxTotalSeekTime.Text = (stats.TotalSeekDistance + simclook.TotalDistance).ToString();
                            txtBoxAverageSeekTime.Text = ((stats.RequestsServed + simclook.VisitOrder.Count) == 0
                                ? 0
                                : (double)(stats.TotalSeekDistance + simclook.TotalDistance) / (stats.RequestsServed + simclook.VisitOrder.Count)).ToString("F2");
                            SetVisibilityForAlgorithm(false);
                            if (shouldUpdatePrediction) SetFinalVisitOrder(simclook.VisitOrder);
                        }
                        break;
                    }
            }

            UpdateUpcomingFromState(state);
        }

        /// <summary>
        /// Sets visibility of algorithm-specific controls
        /// </summary>
        private void SetVisibilityForAlgorithm(bool isFcfs)
        {
            txtBoxTotalSeekTime.Visible = true;
            label2.Visible = true;
            txtBoxAverageSeekTime.Visible = true;
            label3.Visible = true;
            txtBoxNumofReqServed.Visible = true;
            label4.Visible = true;
            txtBoxCurrentHeadPos.Visible = true;
            label5.Visible = true;
            txtBoxCurrentDirection.Visible = true;
            label6.Visible = true;
            txtBoxDistanceMoved.Visible = true;
            label7.Visible = true;
        }

        /// <summary>
        /// Handles control load event
        /// </summary>
        private void StasticsAndInfo_Load(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// Updates the upcoming requests panel from simulation state
        /// </summary>
        public void UpdateUpcomingFromState(SimulationState state)
        {
            if (UpcomingPanel == null) return;
            if (state == null) return;

            var pending = state.PendingRequests.ToList();
            int? current = null;
            if (pending.Any())
            {
                current = state.Algorithm switch
                {
                    SchedulingAlgorithm.FCFS => pending.First(),
                    SchedulingAlgorithm.SSTF => pending.OrderBy(r => Math.Abs(r - state.HeadPosition)).First(),
                    SchedulingAlgorithm.SCAN => DetermineScanUpcoming(state),
                    SchedulingAlgorithm.CSCAN => DetermineCScanUpcoming(state),
                    SchedulingAlgorithm.LOOK => DetermineLookUpcoming(state),
                    SchedulingAlgorithm.CLOOK => DetermineCLookUpcoming(state),
                    _ => pending.First()
                };
            }

            var upcoming = new List<int>(pending);
            if (current.HasValue) upcoming.Remove(current.Value);

            UpcomingPanel.SetQueue(upcoming, current, lastServed: null);

            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                mgc.EnsureAxis(pending, state.HeadPosition, state.DiskSize);
            }
        }

        /// <summary>
        /// Determines next request for SCAN algorithm
        /// </summary>
        private int DetermineScanUpcoming(SimulationState state)
        {
            var pending = state.PendingRequests;
            int head = state.HeadPosition;
            int dir = state.Direction >= 0 ? 1 : -1;
            int disk = Math.Max(1, state.DiskSize);

            if (dir >= 0)
            {
                var ahead = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                if (ahead.Any()) return ahead.First();
                return disk - 1;
            }
            else
            {
                var behind = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                if (behind.Any()) return behind.First();
                return 0;
            }
        }

        /// <summary>
        /// Determines next request for C-SCAN algorithm
        /// </summary>
        private int DetermineCScanUpcoming(SimulationState state)
        {
            var pending = state.PendingRequests;
            int head = state.HeadPosition;
            int dir = state.Direction >= 0 ? 1 : -1;
            int disk = Math.Max(1, state.DiskSize);

            if (dir >= 0)
            {
                var ahead = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                if (ahead.Any()) return ahead.First();
                return disk - 1;
            }
            else
            {
                var behind = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                if (behind.Any()) return behind.First();
                return 0;
            }
        }

        /// <summary>
        /// Determines next request for LOOK algorithm
        /// </summary>
        private int DetermineLookUpcoming(SimulationState state)
        {
            var pending = state.PendingRequests;
            int head = state.HeadPosition;
            int dir = state.Direction >= 0 ? 1 : -1;

            if (dir >= 0)
            {
                var ahead = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                if (ahead.Any()) return ahead.First();
                var behind = pending.Where(r => r < head).OrderByDescending(r => r).ToList();
                if (behind.Any()) return behind.First();
                return pending.OrderBy(r => r).First();
            }
            else
            {
                var behind = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                if (behind.Any()) return behind.First();
                var ahead = pending.Where(r => r > head).OrderBy(r => r).ToList();
                if (ahead.Any()) return ahead.First();
                return pending.OrderByDescending(r => r).First();
            }
        }

        /// <summary>
        /// Determines next request for C-LOOK algorithm
        /// </summary>
        private int DetermineCLookUpcoming(SimulationState state)
        {
            var pending = state.PendingRequests;
            int head = state.HeadPosition;
            int dir = state.Direction >= 0 ? 1 : -1;

            if (dir >= 0)
            {
                var ahead = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                if (ahead.Any()) return ahead.First();
                return pending.OrderBy(r => r).First();
            }
            else
            {
                var behind = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                if (behind.Any()) return behind.First();
                return pending.OrderByDescending(r => r).First();
            }
        }

        /// <summary>
        /// Builds sorted list of axis tick positions from simulation state
        /// </summary>
        private List<int> BuildAxisListFromState(SimulationState state)
        {
            var set = new HashSet<int>();
            set.Add(0);
            set.Add(Math.Max(0, state.DiskSize - 1));
            foreach (var r in state.PendingRequests) set.Add(Math.Clamp(r, 0, Math.Max(0, state.DiskSize - 1)));
            return set.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Sets diagram data for visualization
        /// </summary>
        public void SetDiagramData(IEnumerable<int>? requests, int headPosition, int diskSize = 200, bool preservePersistedFinalRequests = false)
        {
            var incoming = (requests ?? Enumerable.Empty<int>()).ToList();

            if (incoming.Count > 0)
            {
                persistedDiagramText = null;
                if (!preservePersistedFinalRequests) persistedFinalRequests = null;
            }

            diagramRequests = incoming;
            diagramHeadPosition = Math.Clamp(headPosition, 0, Math.Max(1, diskSize) - 1);
            diagramDiskSize = Math.Max(1, diskSize);
            diagramProgress = Math.Clamp(diagramProgress, 0f, 1f);
            try { diagramAnimCts?.Cancel(); } catch { }

            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                mgc.SetDiagramData(requests, headPosition, diskSize, preservePersistedFinalRequests);
            }

            UpdateOverrideDiagramText(lastStats);
        }

        /// <summary>
        /// Sets the final predetermined visit order for visualization
        /// </summary>
        public void SetFinalVisitOrder(IEnumerable<int> visitOrder)
        {
            persistedFinalRequests = (visitOrder ?? Enumerable.Empty<int>()).ToList();
            if (MiniGraphPanel is MiniGraphControl mgc)
            {
                mgc.SetFinalVisitOrder(visitOrder);
            }
        }

        /// <summary>
        /// Handles label click event
        /// </summary>
        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
