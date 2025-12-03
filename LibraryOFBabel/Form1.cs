using System;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using LibraryOFBabel.UI;
using LibraryOFBabel.Visualization;
using LibraryOFBabel.ControlPanel;
using LibraryOFBabel.Simulation;
using System.Collections.Generic;

namespace LibraryOFBabel
{
    public partial class Form1 : Form
    {
        /// <summary>Handles the radial disk visualization rendering</summary>
        private RadialRenderer? renderer;
        
        /// <summary>Manages the lifecycle of control panels in the host container</summary>
        private ControlManager? controlManager;
        
        /// <summary>Shared tooltip instance for displaying contextual information</summary>
        private ToolTip? sharedToolTip;
        
        /// <summary>Core simulation engine managing disk scheduling logic</summary>
        private SimulationEngine? engine;
        
        /// <summary>Timer driving simulation update loop at 60Hz</summary>
        private System.Windows.Forms.Timer? simulationUpdateTimer;
        
        /// <summary>Tracks elapsed time for simulation stepping calculations</summary>
        private Stopwatch? simulationStopwatch;
        
        /// <summary>Last recorded simulation time in seconds for delta calculation</summary>
        private double lastSimulationTime = 0.0;
        
        /// <summary>Speed multiplier derived from UI trackbar (1.0 = normal speed)</summary>
        private double simulationSpeedMultiplier = 1.0;
        
        /// <summary>Accumulates fractional time toward next simulation step</summary>
        private double simulationAccumulator = 0.0;
        
        /// <summary>Base simulation rate in steps per second when multiplier is 1.0 (~1 node per 1.5s)</summary>
        private const double StepsPerSecondBase = 0.6666666666667;

        /// <summary>Event handlers for engine state/statistics changes</summary>
        private EventHandler<SimulationState>? engineStateChangedHandler;
        private EventHandler<SimulationStats>? engineStatsChangedHandler;

        /// <summary>Target node index for the current animation step</summary>
        private int? plannedStepTarget = null;

        /// <summary>Controls whether play/pause drives mini-graph and pointer animation updates</summary>
        private bool miniGraphFollowPlayback = true;

        /// <summary>Provides context menu and enhanced interactivity features</summary>
        private InteractivityEnhancements? interactivityEnhancements;
        
        /// <summary>Initial head position for visualization reference (fixed at simulation start)</summary>
        private int visualizationStartingHeadPosition = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeVisualization();
            InitializeControlHost();
            InitializeSimulationEngine();
            InitializeInteractivityFeatures();
        }

        /// <summary>
        /// Sets up context menu and keyboard shortcuts for enhanced user interaction
        /// </summary>
        private void InitializeInteractivityFeatures()
        {
            try
            {
                interactivityEnhancements = new InteractivityEnhancements(this, renderer, engine);
                interactivityEnhancements.Initialize();

                this.KeyPreview = true;
                this.KeyDown += Form1_KeyDown;
            }
            catch
            {
                // Continue without enhanced interactivity if initialization fails
            }
        }

        /// <summary>
        /// Handles keyboard shortcuts for simulation control (Space, Arrow keys, R, Delete, 1-6, F1, +/-)
        /// </summary>
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            try
            {
                var modeCtrl = controlManager?.GetInstance("mode") as ModeControl;
                if (modeCtrl == null) return;

                // Space - Play/Pause
                if (e.KeyCode == Keys.Space && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    bool isPlaying = simulationUpdateTimer?.Enabled ?? false;
                    if (isPlaying)
                        PauseSimulationUpdates();
                    else
                        StartSimulationUpdates();
                    modeCtrl.SetPlaying(!isPlaying);
                    return;
                }

                // Right Arrow - Step Forward
                if (e.KeyCode == Keys.Right && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    engine?.Step();
                    UpdateStatsInUI();
                    ShowStatusMessage("➡️ Step Forward", 1000);
                    return;
                }

                // R - Reset
                if (e.KeyCode == Keys.R && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    int headStartPos = modeCtrl.HeadStartPosition;
                    engine?.Reset(headStartPos);
                    var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                    statsCtrl?.ClearPersistedDiagram();
                    statsCtrl?.StopProgressiveDrawing();
                    statsCtrl?.ForcePredictionRefresh();
                    UpdateStatsInUI();
                    ShowStatusMessage("🔄 Reset Simulation", 1000);
                    return;
                }

                // Delete - Clear Requests
                if (e.KeyCode == Keys.Delete && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    engine?.ClearRequests();
                    UpdateStatsInUI();
                    ShowStatusMessage("🗑️ Cleared All Requests", 1000);
                    return;
                }

                // 1-6 - Quick switch algorithms
                if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D6 && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    
                    var algorithms = new[] 
                    { 
                        SchedulingAlgorithm.FCFS, 
                        SchedulingAlgorithm.SSTF, 
                        SchedulingAlgorithm.SCAN, 
                        SchedulingAlgorithm.CSCAN, 
                        SchedulingAlgorithm.LOOK, 
                        SchedulingAlgorithm.CLOOK 
                    };

                    int index = e.KeyCode - Keys.D1;
                    if (index >= 0 && index < algorithms.Length)
                    {
                        engine?.ChangeAlgorithm(algorithms[index]);
                        modeCtrl.SetAlgorithm(algorithms[index]);
                        
                        var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                        statsCtrl?.ForcePredictionRefresh();
                        UpdateStatsInUI();
                        
                        ShowStatusMessage($"📋 Switched to {algorithms[index]}", 1500);
                    }
                    return;
                }

                // F1 - Show Help
                if (e.KeyCode == Keys.F1)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    ShowKeyboardHelp();
                    return;
                }

                // Plus/Minus - Speed control
                if ((e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add) && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    AdjustSpeed(increase: true, modeCtrl);
                    return;
                }

                if ((e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract) && !e.Control && !e.Alt)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    AdjustSpeed(increase: false, modeCtrl);
                    return;
                }
            }
            catch
            {
                // Silently ignore keyboard errors
            }
        }

        /// <summary>
        /// Adjusts simulation speed via trackbar control
        /// </summary>
        private void AdjustSpeed(bool increase, ModeControl modeCtrl)
        {
            try
            {
                var trackbar = modeCtrl.Controls.OfType<TrackBar>().FirstOrDefault();
                if (trackbar != null)
                {
                    int step = (trackbar.Maximum - trackbar.Minimum) / 10;
                    int newValue = trackbar.Value + (increase ? step : -step);
                    newValue = Math.Max(trackbar.Minimum, Math.Min(trackbar.Maximum, newValue));
                    
                    if (newValue != trackbar.Value)
                    {
                        trackbar.Value = newValue;
                        ShowStatusMessage(increase ? "⏩ Speed Increased" : "⏪ Speed Decreased", 1000);
                      }
                }
            }
            catch { }
        }

        /// <summary>
        /// Displays help dialog with keyboard shortcuts and mouse controls
        /// </summary>
        private void ShowKeyboardHelp()
        {
            string help = @"⌨️ Keyboard Shortcuts

Basic Controls:
  Space       - Play / Pause simulation
  →           - Step forward (next request)
  R           - Reset simulation
  Delete      - Clear all requests

Speed Control:
  + or =      - Increase speed
  - or _      - Decrease speed

Quick Algorithm Switch:
  1           - FCFS
  2           - SSTF
  3           - SCAN
  4           - C-SCAN
  5           - LOOK
  6           - C-LOOK

Help:
  F1          - Show this help

🖱️ Mouse Controls:
  Left Click      - Add request at track
  Right Click     - Context menu (soon!)
  Hover           - Show track information

💡 Tip: Try different algorithms to compare efficiency!";

            MessageBox.Show(help, "Keyboard Shortcuts & Tips", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Sets up the radial visualization renderer and wires node interaction events
        /// </summary>
        private void InitializeVisualization()
        {
            renderer = new RadialRenderer();
            renderer.EnableDiagnostics = false;

            var vis = renderer.GetVisualizationControl();
            vis.Dock = DockStyle.Fill;
            panelVisualizer.Controls.Add(vis);
            try { vis.SendToBack(); } catch { }

            try
            {
                pnlMiniGraph?.BringToFront();
            }
            catch { }

            renderer.NodeClicked += OnNodeClicked;
            renderer.NodeHovered += OnNodeHovered;
            renderer.Start();

            this.FormClosing += OnFormClosing;
        }

        /// <summary>
        /// Handles node click events to add requests at clicked track positions
        /// </summary>
        private void OnNodeClicked(object? sender, int nodeIndex)
        {
            if (engine == null) return;

            try
            {
                engine.EnqueueRequest(nodeIndex);

                var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                statsCtrl?.ForcePredictionRefresh();
                UpdateStatsInUI();

                if (statsCtrl != null)
                {
                    var st = engine.CurrentState;
                    statsCtrl.SetDiagramData(st.PendingRequests, visualizationStartingHeadPosition, st.DiskSize);
                    statsCtrl.SetDiagramProgress(1f);
                }

                ShowStatusMessage($"✓ Added request at track {nodeIndex}", 2000);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error adding request: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles node hover events to display informative tooltips
        /// </summary>
        private void OnNodeHovered(object? sender, NodeHoverEventArgs args)
        {
            if (sharedToolTip == null) return;

            try
            {
                string status = args.HasPendingRequest ? "PENDING" : "Empty";
                if (args.IsNextTarget) status = "NEXT TARGET";

                string tooltipText = $"Track: {args.NodeIndex}\n" +
                                   $"Distance from head: {args.DistanceFromHead}\n" +
                                   $"Status: {status}";

                if (args.HasPendingRequest && engine?.CurrentState != null)
                {
                    int count = engine.CurrentState.PendingRequests.Count(r => r == args.NodeIndex);
                    if (count > 1)
                        tooltipText += $"\nRequests: {count}";
                }

                var control = renderer?.GetVisualizationControl();
                if (control != null)
                {
                    var mousePos = control.PointToClient(Cursor.Position);
                    sharedToolTip.Show(tooltipText, control, mousePos.X + 15, mousePos.Y + 15, 2000);
                }
            }
            catch { }
        }

        /// <summary>Timer for auto-hiding status messages</summary>
        private System.Windows.Forms.Timer? statusMessageTimer;
        
        /// <summary>Label displaying temporary status notifications</summary>
        private Label? statusMessageLabel;

        /// <summary>
        /// Displays a temporary status message at the top center of the form
        /// </summary>
        private void ShowStatusMessage(string message, int durationMs = 2000)
        {
            try
            {
                if (statusMessageLabel == null)
                {
                    statusMessageLabel = new Label
                    {
                        AutoSize = true,
                        BackColor = Color.FromArgb(230, 255, 230),
                        ForeColor = Color.DarkGreen,
                        Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
                        Padding = new Padding(10, 5, 10, 5),
                        BorderStyle = BorderStyle.FixedSingle,
                        Visible = false
                    };
                    this.Controls.Add(statusMessageLabel);
                    statusMessageLabel.BringToFront();
                }

                statusMessageLabel.Text = message;
                statusMessageLabel.Left = (this.ClientSize.Width - statusMessageLabel.Width) / 2;
                statusMessageLabel.Top = 10;
                statusMessageLabel.Visible = true;

                statusMessageTimer?.Stop();
                statusMessageTimer?.Dispose();
                statusMessageTimer = new System.Windows.Forms.Timer { Interval = durationMs };
                statusMessageTimer.Tick += (s, e) =>
                {
                    if (statusMessageLabel != null)
                        statusMessageLabel.Visible = false;
                    statusMessageTimer?.Stop();
                };
                statusMessageTimer.Start();
            }
            catch { }
        }

        /// <summary>
        /// Initializes control panels (Mode, Statistics) and wires their events to the simulation engine
        /// </summary>
        private void InitializeControlHost()
        {
            sharedToolTip = new ToolTip
            {
                AutoPopDelay = 5000,
                InitialDelay = 500,
                ReshowDelay = 100,
                ShowAlways = true
            };

            controlManager = new ControlManager(panelControlsHost, sharedToolTip);

            var mode = new ModeControl();
            var stats = new StasticsAndInfo();

            controlManager.RegisterControl("mode", mode, takeOwnership: true);
            controlManager.RegisterControl("stats", stats, takeOwnership: true);

            try
            {
                var mini = new MiniGraphControl()
                {
                    Dock = DockStyle.Fill
                };
                pnlMiniGraph.Controls.Clear();
                pnlMiniGraph.Controls.Add(mini);
                stats.SetMiniGraphHost(mini, null);
            }
            catch { }

            visualizationStartingHeadPosition = mode.HeadStartPosition;

            stats.SetDiagramData(Enumerable.Empty<int>(), visualizationStartingHeadPosition, mode.DiskSize);
            
            try
            {
                var statsInit = controlManager.GetInstance("stats") as StasticsAndInfo;
                statsInit?.SetDiagramProgress(1f);
            }
            catch { }

            try
            {
                var tb = mode.Controls.OfType<TrackBar>().FirstOrDefault();
                var speedInit = tb?.Value ?? 5;
                if (renderer != null && tb != null)
                {
                    int min = tb.Minimum;
                    int max = tb.Maximum;
                    if (speedInit == min)
                    {
                        renderer.PointerAnimationEnabled = false;
                        simulationSpeedMultiplier = 0.0;
                    }
                    else
                    {
                        const double MaxMultiplier = 20.0;
                        double f = (speedInit - min) / (double)Math.Max(1, (max - min));
                        simulationSpeedMultiplier = 1.0 + f * (MaxMultiplier - 1.0);
                        renderer.PointerAnimationEnabled = true;
                    }

                    var dur = simulationSpeedMultiplier > 0.0
                        ? 1.0f / (float)(Math.Max(0.001, StepsPerSecondBase * simulationSpeedMultiplier))
                        : 1.0f;
                    renderer.PointerAnimationDuration = dur;
                }
            }
            catch { }

            modeControlToolStripMenuItem.Click += (s, e) => controlManager.Show("mode");
            statsAndInfoToolStripMenuItem.Click += (s, e) => controlManager.Show("stats");

            controlManager.Show("mode");

            mode.AddRequests += (s, list) =>
            {
                if (engine == null) return;
                var arr = list.ToList();
                engine.EnqueueRequests(arr);
                
                var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                statsCtrl?.ForcePredictionRefresh();
                
                UpdateStatsInUI();
                statsCtrl?.SetDiagramData(engine.CurrentState.PendingRequests, visualizationStartingHeadPosition, engine.CurrentState.DiskSize);
                statsCtrl?.SetDiagramProgress(1f);
                MessageBox.Show(this, $"Added {arr.Count} request(s)", "Requests Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            
            mode.GenerateRandomRequests += (s, count) =>
            {
                if (engine == null) return;
                var rand = new Random();
                var disk = Math.Max(1, engine.CurrentState.DiskSize);
                var gen = Enumerable.Range(0, count).Select(_ => rand.Next(0, disk)).ToList();
                mode.SetRequestText(gen);
                MessageBox.Show(this, $"Generated {gen.Count} random request(s). Review and click 'Add Request' to enqueue.", "Random Requests Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            mode.ClearRequests += (s, e) =>
            {
                engine?.ClearRequests();
                UpdateStatsInUI();

                try
                {
                    var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                    if (statsCtrl?.MiniGraphPanel is MiniGraphControl mini)
                    {
                        mini.ClearServedSequence();
                    }
                }
                catch { }
            };

            mode.DiskSizeChanged += (s, newSize) =>
            {
                if (engine == null) return;
                engine.ChangeDiskSize(newSize);
                if (renderer != null)
                {
                    renderer.Config.NodeCount = newSize;
                    renderer.Config.Recalculate();
                }
                UpdateStatsInUI();
            };

            mode.HeadStartPositionChanged += (s, pos) =>
            {
                if (engine == null) return;
                
                visualizationStartingHeadPosition = pos;
                engine.Reset(pos);
                UpdateStatsInUI();

                try
                {
                    var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                    if (statsCtrl?.MiniGraphPanel is MiniGraphControl mini)
                    {
                        mini.ClearServedSequence();
                        statsCtrl.SetDiagramData(engine.CurrentState.PendingRequests, visualizationStartingHeadPosition, engine.CurrentState.DiskSize);
                        statsCtrl.SetDiagramProgress(1f);
                    }
                }
                catch { }
            };

            mode.StepByStepToggled += (s, enabled) =>
            {
                miniGraphFollowPlayback = !enabled;

                if (enabled)
                {
                    try { PauseSimulationUpdates(); } catch { }
                    try { mode.SetPlaying(false); } catch { }
                    
                    var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                    statsCtrl?.StartProgressiveDrawing();
                    
                    if (statsCtrl?.MiniGraphPanel is MiniGraphControl mini)
                    {
                        mini.ClearServedSequence();
                    }
                }
                else
                {
                    var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                    statsCtrl?.StopProgressiveDrawing();
                }

                if (engine != null)
                {
                    engine.EnableStepRecording(enabled);
                }

                try
                {
                    if (renderer != null)
                    {
                        renderer.PointerAnimationEnabled = !enabled;
                        renderer.IsDimmed = false;
                    }
                }
                catch { }

                try
                {
                    var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                    if (statsCtrl?.MiniGraphPanel is MiniGraphControl mgc)
                    {
                        mgc.EnableStepByStep(enabled);
                    }
                    statsCtrl?.SetStepByStepMode(enabled);
                }
                catch { }
                
                UpdateStepNavigationButtons();
            };

            mode.StepNextRequested += (s, e) =>
            {
                try
                {
                    if (engine == null) return;

                    if (engine.CanNavigateForward)
                    {
                        engine.StepForward();
                        UpdateStatsInUI();
                        UpdateStepNavigationButtons();
                        
                        var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                        if (statsCtrl != null)
                        {
                            var state = engine.CurrentState;
                            
                            statsCtrl.SetDiagramData(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                            statsCtrl.SetDiagramProgress(1f);
                            
                            if (statsCtrl.MiniGraphPanel is MiniGraphControl mini)
                            {
                                mini.ClearServedSequence();
                                
                                var recorder = engine.StepRecorder;
                                if (recorder != null && recorder.CurrentStepIndex >= 0)
                                {
                                    for (int i = 1; i <= recorder.CurrentStepIndex; i++)
                                    {
                                        var step = recorder.GetStepAtIndex(i);
                                        if (step != null && step.ServedRequest.HasValue)
                                        {
                                            mini.NotifyServed(step.ServedRequest.Value);
                                        }
                                    }
                                }
                                
                                mini.EnsureAxis(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                            }
                        }
                        
                        ShowStatusMessage($"➡️ Navigated to step {engine.StepRecorder.CurrentStepIndex + 1}/{engine.StepRecorder.TotalSteps}", 1500);
                        return;
                    }

                    var pendingBefore = engine.CurrentState.PendingRequests.ToList();
                    bool served = engine.Step();
                    var pendingAfter = engine.CurrentState.PendingRequests.ToList();

                    int? servedValue = null;
                    if (served && pendingBefore.Count > pendingAfter.Count)
                    {
                        var counts = new Dictionary<int, int>();
                        foreach (var v in pendingBefore)
                        {
                            if (!counts.TryGetValue(v, out var c)) c = 0;
                            counts[v] = c + 1;
                        }
                        foreach (var v in pendingAfter)
                        {
                            if (counts.TryGetValue(v, out var c2))
                            {
                                if (c2 <= 1) counts.Remove(v);
                                else counts[v] = c2 - 1;
                            }
                        }
                        foreach (var kv in counts)
                        {
                            if (kv.Value > 0) { servedValue = kv.Key; break; }
                        }
                    }

                    var statsCtrlNext = controlManager.GetInstance("stats") as StasticsAndInfo;
                    var upcomingPanel = statsCtrlNext?.UpcomingPanel;
                    var miniNext = statsCtrlNext?.MiniGraphPanel as MiniGraphControl;

                    if (served)
                    {
                        int notifyVal = servedValue ?? pendingBefore.FirstOrDefault();
                        try { upcomingPanel?.NotifyServed(notifyVal, engine.CurrentState.PendingRequests); } catch { }
                        try { miniNext?.NotifyServed(notifyVal); } catch { }
                        
                        try 
                        {
                            var state = engine.CurrentState;
                            statsCtrlNext?.SetDiagramData(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                            statsCtrlNext?.SetDiagramProgress(1f);
                            miniNext?.EnsureAxis(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                        } 
                        catch { }
                    }

                    UpdateStatsInUI();
                    UpdateStepNavigationButtons();
                }
                catch { }
            };

            mode.StepPrevRequested += (s, e) =>
            {
                try
                {
                    if (engine == null) return;

                    if (!engine.CanNavigateBack)
                    {
                        ShowStatusMessage("⚠️ Cannot go back further", 1000);
                        return;
                    }

                    engine.StepBack();
                    UpdateStatsInUI();
                    UpdateStepNavigationButtons();

                    var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                    if (statsCtrl != null)
                    {
                        var state = engine.CurrentState;
                        
                        statsCtrl.SetDiagramData(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                        statsCtrl.SetDiagramProgress(1f);
                        
                        if (statsCtrl.MiniGraphPanel is MiniGraphControl mini)
                        {
                            mini.ClearServedSequence();
                            
                            var recorder = engine.StepRecorder;
                            if (recorder != null && recorder.CurrentStepIndex >= 0)
                            {
                                for (int i = 1; i <= recorder.CurrentStepIndex; i++)
                                {
                                    var step = recorder.GetStepAtIndex(i);
                                    if (step != null && step.ServedRequest.HasValue)
                                    {
                                        mini.NotifyServed(step.ServedRequest.Value);
                                    }
                                }
                            }
                            
                            mini.EnsureAxis(state.PendingRequests, visualizationStartingHeadPosition, state.DiskSize);
                        }
                    }
                    
                    int currentIndex = engine.StepRecorder.CurrentStepIndex;
                    if (currentIndex < 0)
                    {
                        ShowStatusMessage("⬅️ Returned to initial state", 1500);
                    }
                    else
                    {
                        ShowStatusMessage($"⬅️ Navigated to step {currentIndex + 1}/{engine.StepRecorder.TotalSteps}", 1500);
                    }
                }
                catch (Exception ex)
                {
                    ShowStatusMessage($"⚠️ Error navigating back: {ex.Message}", 2000);
                }
            };

        }

        /// <summary>
        /// Creates the simulation engine with initial parameters and wires its events to UI controls
        /// </summary>
        private void InitializeSimulationEngine()
        {
            engine = new SimulationEngine(diskSize: 200, initialHead: 0, initialAlgorithm: SchedulingAlgorithm.FCFS);
            
            visualizationStartingHeadPosition = 0;

            if (renderer != null) renderer.Engine = engine;

            if (controlManager is null) return;

            controlManager.Show("mode");
            var modeCtrl = controlManager.CurrentControl as ModeControl;

            if (modeCtrl != null)
            {
                var tb = modeCtrl.Controls.OfType<TrackBar>().FirstOrDefault();
                if (tb != null)
                {
                    int min = tb.Minimum;
                    int max = tb.Maximum;
                    int initVal = tb.Value;
                    if (initVal == min)
                    {
                        simulationSpeedMultiplier = 0.0;
                        if (renderer != null) renderer.PointerAnimationEnabled = false;
                    }
                    else
                    {
                        const double MaxMultiplier = 20.0;
                        double normalizedValue = (initVal - min) / (double)Math.Max(1, (max - min));
                        simulationSpeedMultiplier = Math.Exp(normalizedValue * Math.Log(MaxMultiplier));
                        if (simulationSpeedMultiplier < 1.0) simulationSpeedMultiplier = 1.0;
                        if (renderer != null) renderer.PointerAnimationEnabled = true;
                    }
                }

                modeCtrl.PlayToggled += (s, playing) =>
                {
                    if (playing)
                    {
                        var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                        if (statsCtrl?.MiniGraphPanel is MiniGraphControl mini)
                        {
                            mini.ClearServedSequence();
                        }
                        StartSimulationUpdates();
                    }
                    else
                    {
                        PauseSimulationUpdates();
                    }
                };

                modeCtrl.SpeedChanged += (s, speed) =>
                {
                    var tb2 = modeCtrl.Controls.OfType<TrackBar>().FirstOrDefault();
                    if (tb2 == null) return;
                    int min = tb2.Minimum;
                    int max = tb2.Maximum;

                    if (speed <= min)
                    {
                        simulationSpeedMultiplier = 0.0;
                        if (renderer != null) renderer.PointerAnimationEnabled = false;
                    }
                    else
                    {
                        const double MaxMultiplier = 20.0;
                        double normalizedValue = (speed - min) / (double)Math.Max(1, (max - min));
                        simulationSpeedMultiplier = Math.Exp(normalizedValue * Math.Log(MaxMultiplier));
                        if (simulationSpeedMultiplier < 1.0) simulationSpeedMultiplier = 1.0;

                        if (renderer != null) renderer.PointerAnimationEnabled = true;
                    }

                    if (renderer != null)
                    {
                        var dur = simulationSpeedMultiplier > 0.0
                            ? 1.0f / (float)(Math.Max(0.001, StepsPerSecondBase * simulationSpeedMultiplier))
                            : 1.0f;
                        renderer.PointerAnimationDuration = dur;
                    }
                };

                modeCtrl.AlgorithmChanged += (s, alg) =>
                {
                    if (engine == null) return;

                    engine.ChangeAlgorithm(alg);

                    try
                    {
                        var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                        
                        statsCtrl?.ForcePredictionRefresh();
                        
                        if (statsCtrl != null)
                        {
                            var st = engine.CurrentState;
                            statsCtrl.SetDiagramData(st.PendingRequests, visualizationStartingHeadPosition, st.DiskSize);
                        }
                    }
                    catch { }

                    UpdateStatsInUI();

                    try
                    {
                        var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                        statsCtrl?.SetDiagramProgress(1f);
                    }
                    catch { }
                };

                modeCtrl.StepRequested += (s, e) =>
                {
                    engine?.Step();
                    UpdateStatsInUI();
                };

                modeCtrl.ResetRequested += (s, e) =>
                {
                    PerformCompleteReset(modeCtrl);
                };
            }

            simulationUpdateTimer = new System.Windows.Forms.Timer { Interval = 16 };
            simulationStopwatch = new Stopwatch();

            simulationUpdateTimer.Tick += (s, e) =>
            {
                if (engine == null || simulationStopwatch == null) return;

                var now = simulationStopwatch.Elapsed.TotalSeconds;
                var delta = now - lastSimulationTime;
                if (delta <= 0)
                {
                    lastSimulationTime = now;
                    return;
                }

                simulationAccumulator += delta;

                double m = Math.Max(0.0, simulationSpeedMultiplier);

                double stepInterval = double.PositiveInfinity;
                if (m > 0.0)
                {
                    stepInterval = 1.0 / (StepsPerSecondBase * m);
                }

                float progress = 0f;
                if (!double.IsInfinity(stepInterval) && stepInterval > 0.0)
                {
                    progress = (float)Math.Clamp(simulationAccumulator / stepInterval, 0.0, 1.0);
                }

                try
                {
                    if (miniGraphFollowPlayback && renderer != null && renderer.PointerAnimationEnabled && engine != null && !double.IsInfinity(stepInterval) && stepInterval > 0.0)
                    {
                        var st = engine.CurrentState;
                        int head = st.HeadPosition;
                        int? next = engine.NextRequest;
                        if (next.HasValue && next.Value != head && plannedStepTarget == null && progress < 0.999f)
                        {
                            int fullTarget = Math.Clamp(next.Value, 0, st.DiskSize - 1);
                            renderer.AnimatePointerAlong(head, fullTarget, (float)stepInterval);
                            plannedStepTarget = fullTarget;
                        }
                    }
                }
                catch { }

                if (miniGraphFollowPlayback && renderer != null && renderer.PointerAnimationEnabled)
                {
                    renderer.UpdatePointerProgress(progress);
                }

                int guard = 0;
                while (!double.IsInfinity(stepInterval) && simulationAccumulator >= stepInterval && guard < 100)
                {
                    var pendingBefore = engine.CurrentState.PendingRequests.ToList();

                    bool served = engine.Step();

                    plannedStepTarget = null;

                    var pendingAfter = engine.CurrentState.PendingRequests.ToList();

                    if (served)
                    {
                        int? servedValue = null;
                        if (pendingBefore.Count > pendingAfter.Count)
                        {
                            var counts = new Dictionary<int, int>();
                            foreach (var v in pendingBefore)
                            {
                                if (!counts.TryGetValue(v, out var c)) c = 0;
                                counts[v] = c + 1;
                            }
                            foreach (var v in pendingAfter)
                            {
                                if (counts.TryGetValue(v, out var c2))
                                {
                                    if (c2 <= 1) counts.Remove(v);
                                    else counts[v] = c2 - 1;
                                }
                            }
                            foreach (var kv in counts)
                            {
                                if (kv.Value > 0) { servedValue = kv.Key; break; }
                            }
                        }

                        var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                        var upcomingPanel = statsCtrl?.UpcomingPanel;

                        if (miniGraphFollowPlayback)
                        {
                            if (upcomingPanel != null && servedValue.HasValue)
                            {
                                upcomingPanel.NotifyServed(servedValue.Value, engine.CurrentState.PendingRequests);
                            }
                            else if (upcomingPanel != null && !servedValue.HasValue)
                            {
                                upcomingPanel.NotifyServed(pendingBefore.FirstOrDefault(), engine.CurrentState.PendingRequests);
                            }
                            
                            if (statsCtrl?.MiniGraphPanel is MiniGraphControl mini && servedValue.HasValue)
                            {
                                mini.NotifyServed(servedValue.Value);
                            }
                        }
                    }

                    simulationAccumulator -= stepInterval;
                    guard++;
                }

                UpdateStatsInUI();

                lastSimulationTime = now;
            };

            engineStateChangedHandler = new EventHandler<SimulationState>((s, st) =>
            {
                var modeInstance = controlManager.GetInstance("mode") as ModeControl;
                if (modeInstance != null)
                {
                    modeInstance.SetDiskSize(st.DiskSize);
                }
            });
            engine.StatisticsChanged += engineStatsChangedHandler = new EventHandler<SimulationStats>((s, st) => UpdateStatsInUI());
            engine.StateChanged += engineStateChangedHandler;

            try
            {
                UpdateStatsInUI();
                var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
                if (statsCtrl != null && engine != null)
                {
                    try
                    {
                        if (pnlMiniGraph.Controls.OfType<MiniGraphControl>().FirstOrDefault() is MiniGraphControl mini)
                        {
                            statsCtrl.SetMiniGraphHost(mini, null);
                        }
                        else
                        {
                            var mini2 = new MiniGraphControl() { Dock = DockStyle.Fill };
                            pnlMiniGraph.Controls.Clear();
                            pnlMiniGraph.Controls.Add(mini2);
                            statsCtrl.SetMiniGraphHost(mini2, null);
                        }
                    }
                    catch { }
                    statsCtrl.SetDiagramData(engine.CurrentState.PendingRequests, visualizationStartingHeadPosition, engine.CurrentState.DiskSize);
                    statsCtrl.SetDiagramProgress(1f);
                }
            }
            catch { }
        }

        /// <summary>
        /// Starts the simulation update loop and resumes pointer animation
        /// </summary>
        private void StartSimulationUpdates()
        {
            if (simulationUpdateTimer == null || simulationStopwatch == null) return;
            simulationAccumulator = 0.0;
            simulationStopwatch.Restart();
            lastSimulationTime = simulationStopwatch.Elapsed.TotalSeconds;
            simulationUpdateTimer.Start();

            if (renderer != null) renderer.IsDimmed = false;

            try
            {
                var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                statsCtrl?.NotifySimulationStarted();
            }
            catch { }
        }

        /// <summary>
        /// Pauses the simulation update loop and dims the visualization
        /// </summary>
        private void PauseSimulationUpdates()
        {
            try
            {
                simulationUpdateTimer?.Stop();
                simulationStopwatch?.Stop();
            }
            catch { }

            if (renderer != null) renderer.IsDimmed = true;

            try
            {
                var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                statsCtrl?.NotifySimulationStopped();
            }
            catch { }
        }

        /// <summary>
        /// Refreshes the statistics control panel with current engine state and stats
        /// </summary>
        private void UpdateStatsInUI()
        {
            if (controlManager == null) return;

            var statsCtrl = controlManager.GetInstance("stats") as StasticsAndInfo;
            if (statsCtrl == null) return;

            if (engine == null) return;

            statsCtrl.PopulateFromState(engine.CurrentState, engine.CurrentStats);
            statsCtrl.UpdateUpcomingFromState(engine.CurrentState);
        }

        /// <summary>
        /// Cleans up resources when the form is closing
        /// </summary>
        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                if (engine != null)
                {
                    if (engineStateChangedHandler != null) engine.StateChanged -= engineStateChangedHandler;
                    if (engineStatsChangedHandler != null) engine.StatisticsChanged -= engineStatsChangedHandler;
                }
            }
            catch { }

            try { if (renderer != null) renderer.Engine = null; } catch { }
            try { renderer?.Dispose(); } catch { }
            try { controlManager?.Dispose(); } catch { }
            try { sharedToolTip?.Dispose(); } catch { }
            try { engine?.Dispose(); } catch { }
            try { simulationUpdateTimer?.Stop(); simulationUpdateTimer?.Dispose(); } catch { }
            try { simulationStopwatch?.Stop(); } catch { }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Form load event handler (intentionally empty - initialization done in constructor)
        /// </summary>
        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// Resets the entire application to its initial startup state
        /// </summary>
        private void PerformCompleteReset(ModeControl modeCtrl)
        {
            try
            {
                PauseSimulationUpdates();

                const int InitialDiskSize = 50;
                const int InitialHeadPosition = 0;
                visualizationStartingHeadPosition = InitialHeadPosition;
                
                if (engine != null)
                {
                    engine.ChangeDiskSize(InitialDiskSize);
                    engine.Reset(InitialHeadPosition);
                    engine.ClearRequests();
                    engine.ChangeAlgorithm(SchedulingAlgorithm.FCFS);
                    engine.EnableStepRecording(false);
                }

                if (renderer != null)
                {
                    renderer.Config.NodeCount = InitialDiskSize;
                    renderer.Config.Recalculate();
                    renderer.IsDimmed = true;
                    renderer.PointerAnimationEnabled = true;
                    
                    const double InitialSpeedMultiplier = 1.0;
                    simulationSpeedMultiplier = InitialSpeedMultiplier;
                    var dur = 1.0f / (float)(Math.Max(0.001, StepsPerSecondBase * simulationSpeedMultiplier));
                    renderer.PointerAnimationDuration = dur;
                }

                var statsCtrl = controlManager?.GetInstance("stats") as StasticsAndInfo;
                if (statsCtrl != null)
                {
                    statsCtrl.ClearPersistedDiagram();
                    statsCtrl.StopProgressiveDrawing();
                    
                    if (statsCtrl.MiniGraphPanel is MiniGraphControl mini)
                    {
                        mini.ClearServedSequence();
                    }
                    
                    statsCtrl.ForcePredictionRefresh();
                    statsCtrl.SetDiagramData(Enumerable.Empty<int>(), InitialHeadPosition, InitialDiskSize);
                    statsCtrl.SetDiagramProgress(1f);
                }

                simulationAccumulator = 0.0;
                lastSimulationTime = 0.0;
                plannedStepTarget = null;
                miniGraphFollowPlayback = true;

                UpdateStatsInUI();
                UpdateStepNavigationButtons();

                ShowStatusMessage("🔄 Reset to Initial State", 2000);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error during reset: {ex.Message}", "Reset Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}