using System;
using System.Linq;
using System.Windows.Forms;
using LibraryOFBabel.Simulation;
using System.Collections.Generic;

namespace LibraryOFBabel.ControlPanel
{
    /// <summary>
    /// User control for managing simulation playback, algorithm selection, and disk configuration
    /// </summary>
    public partial class ModeControl : UserControl
    {
        /// <summary>
        /// Raised when play/pause state changes
        /// </summary>
        public event EventHandler<bool>? PlayToggled;
        
        /// <summary>
        /// Raised when simulation speed changes (1-10 scale)
        /// </summary>
        public event EventHandler<int>? SpeedChanged;
        
        /// <summary>
        /// Raised when the scheduling algorithm selection changes
        /// </summary>
        public event EventHandler<SchedulingAlgorithm>? AlgorithmChanged;
        
        /// <summary>
        /// Raised when step button is clicked
        /// </summary>
        public event EventHandler? StepRequested;
        
        /// <summary>
        /// Raised when reset button is clicked
        /// </summary>
        public event EventHandler? ResetRequested;

        /// <summary>
        /// Raised when requests should be added to the simulation
        /// </summary>
        public event EventHandler<IEnumerable<int>>? AddRequests;
        
        /// <summary>
        /// Raised when random requests should be generated
        /// </summary>
        public event EventHandler<int>? GenerateRandomRequests;
        
        /// <summary>
        /// Raised when all requests should be cleared
        /// </summary>
        public event EventHandler? ClearRequests;
        
        /// <summary>
        /// Raised when disk size value changes
        /// </summary>
        public event EventHandler<int>? DiskSizeChanged;
        
        /// <summary>
        /// Raised when head start position changes
        /// </summary>
        public event EventHandler<int>? HeadStartPositionChanged;

        /// <summary>
        /// Raised when step-by-step mode is toggled
        /// </summary>
        public event EventHandler<bool>? StepByStepToggled;
        
        /// <summary>
        /// Raised when next step button is clicked
        /// </summary>
        public event EventHandler? StepNextRequested;
        
        /// <summary>
        /// Raised when previous step button is clicked
        /// </summary>
        public event EventHandler? StepPrevRequested;

        /// <summary>
        /// Current play/pause state
        /// </summary>
        private bool isPlaying;

        /// <summary>
        /// Number of random requests to generate
        /// </summary>
        public int RandomRequestCount { get; set; } = 10;

        /// <summary>
        /// Flag to prevent value change events during programmatic updates
        /// </summary>
        private bool suppressValueChangedEvents;

        /// <summary>
        /// Placeholder text for algorithm combo box when no selection is made
        /// </summary>
        private const string AlgorithmPlaceholderText = "Please select an algorithm";

        /// <summary>
        /// Default disk size value for reset
        /// </summary>
        private const int InitialDiskSize = 50;
        
        /// <summary>
        /// Default head start position value for reset
        /// </summary>
        private const int InitialHeadStartPosition = 0;
        
        /// <summary>
        /// Default speed slider value for reset
        /// </summary>
        private const int InitialSpeedValue = 50;

        /// <summary>
        /// Initializes the mode control and wires up event handlers
        /// </summary>
        public ModeControl()
        {
            InitializeComponent();
            WireInternals();

            UpdateHeadStartMaximumFromDiskSize();
        }

        /// <summary>
        /// Finds a control by name in the control hierarchy
        /// </summary>
        private T? FindControl<T>(string name) where T : Control
        {
            try
            {
                return this.Controls.Find(name, true).FirstOrDefault() as T;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Wires up all internal event handlers and populates controls
        /// </summary>
        private void WireInternals()
        {
            cboBoxSchedulingAlgorithm.Items.Clear();
            cboBoxSchedulingAlgorithm.Items.Add(AlgorithmPlaceholderText);
            cboBoxSchedulingAlgorithm.Items.Add("FCFS");
            cboBoxSchedulingAlgorithm.Items.Add("SSTF");
            cboBoxSchedulingAlgorithm.Items.Add("SCAN");
            cboBoxSchedulingAlgorithm.Items.Add("C-SCAN");
            cboBoxSchedulingAlgorithm.Items.Add("LOOK");
            cboBoxSchedulingAlgorithm.Items.Add("C-LOOK");
            
            cboBoxSchedulingAlgorithm.SelectedIndex = 0;
            
            UpdateControlsEnabledState(false);

            nudDiskSize.ValueChanged += NudDiskSize_ValueChanged;
            nudHeadStartPos.ValueChanged += NudHeadStartPos_ValueChanged;

            btnPlay.Click += (s, e) =>
            {
                isPlaying = !isPlaying;
                btnPlay.Text = isPlaying ? "Pause" : "Play";
                PlayToggled?.Invoke(this, isPlaying);
            };

            trkBarSimSpeed.ValueChanged += (s, e) =>
            {
                SpeedChanged?.Invoke(this, trkBarSimSpeed.Value);
            };

            cboBoxSchedulingAlgorithm.SelectedIndexChanged += (s, e) =>
            {
                var text = cboBoxSchedulingAlgorithm.SelectedItem?.ToString() ?? string.Empty;
                if (text == AlgorithmPlaceholderText)
                {
                    UpdateControlsEnabledState(false);
                    return;
                }

                UpdateControlsEnabledState(true);

                SchedulingAlgorithm alg = SchedulingAlgorithm.FCFS;
                if (string.Equals(text, "FCFS", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.FCFS;
                else if (string.Equals(text, "SSTF", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.SSTF;
                else if (string.Equals(text, "SCAN", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.SCAN;
                else if (string.Equals(text, "C-SCAN", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.CSCAN;
                else if (string.Equals(text, "LOOK", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.LOOK;
                else if (string.Equals(text, "C-LOOK", StringComparison.OrdinalIgnoreCase)) alg = SchedulingAlgorithm.CLOOK;
                AlgorithmChanged?.Invoke(this, alg);
            };

            btnReset.Click += (s, e) => 
            { 
                ResetToInitialState();
                
                ResetRequested?.Invoke(this, EventArgs.Empty); 
            };

            btnGenRandRequest.Click += (s, e) =>
            {
                GenerateRandomRequests?.Invoke(this, RandomRequestCount);
            };

            btnAddRequest.Click += (s, e) =>
            {
                var list = ParseRequestsFromText(rTxtBoxRequestList.Text).ToList();
                if (list.Count > 0)
                {
                    AddRequests?.Invoke(this, list);
                }
                else
                {
                    MessageBox.Show(this, "No valid requests found in the textbox.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnClearRequest.Click += (s, e) =>
            {
                rTxtBoxRequestList.Clear();
                ClearRequests?.Invoke(this, EventArgs.Empty);
            };

            try
            {
                chkBoxShowStepbyStep.CheckedChanged += (s, e) =>
                {
                    StepByStepToggled?.Invoke(this, chkBoxShowStepbyStep.Checked);
                };

                btnNextStep.Click += (s, e) => StepNextRequested?.Invoke(this, EventArgs.Empty);
                btnPrevStep.Click += (s, e) => StepPrevRequested?.Invoke(this, EventArgs.Empty);
            }
            catch { }
        }

        /// <summary>
        /// Enables or disables interactive controls based on algorithm selection state
        /// </summary>
        private void UpdateControlsEnabledState(bool enabled)
        {
            try { btnPlay.Enabled = enabled; } catch { }
            try { trkBarSimSpeed.Enabled = enabled; } catch { }
            try { btnReset.Enabled = enabled; } catch { }
            try { nudHeadStartPos.Enabled = enabled; } catch { }
            try { nudDiskSize.Enabled = enabled; } catch { }

            try { btnAddRequest.Enabled = enabled; } catch { }
            try { btnClearRequest.Enabled = enabled; } catch { }

            try { btnGenRandRequest.Enabled = enabled; } catch { }

            try { btnNextStep.Enabled = enabled; } catch { }
            try { btnPrevStep.Enabled = enabled; } catch { }
        }

        /// <summary>
        /// Handles disk size numeric control value changes
        /// </summary>
        private void NudDiskSize_ValueChanged(object? sender, EventArgs e)
        {
            if (suppressValueChangedEvents) return;

            UpdateHeadStartMaximumFromDiskSize();
            DiskSizeChanged?.Invoke(this, (int)nudDiskSize.Value);
        }

        /// <summary>
        /// Handles head start position numeric control value changes
        /// </summary>
        private void NudHeadStartPos_ValueChanged(object? sender, EventArgs e)
        {
            if (suppressValueChangedEvents) return;

            HeadStartPositionChanged?.Invoke(this, (int)nudHeadStartPos.Value);
        }

        /// <summary>
        /// Gets the current disk size value
        /// </summary>
        public int DiskSize => (int)nudDiskSize.Value;
        
        /// <summary>
        /// Gets the current head start position value
        /// </summary>
        public int HeadStartPosition => (int)nudHeadStartPos.Value;

        /// <summary>
        /// Sets disk size programmatically without triggering events
        /// </summary>
        public void SetDiskSize(int size)
        {
            suppressValueChangedEvents = true;
            try
            {
                var newVal = Math.Max((int)nudDiskSize.Minimum, Math.Min((int)nudDiskSize.Maximum, size));
                nudDiskSize.Value = newVal;
                UpdateHeadStartMaximumFromDiskSize();
            }
            finally
            {
                suppressValueChangedEvents = false;
            }
        }

        /// <summary>
        /// Sets head start position programmatically without triggering events
        /// </summary>
        public void SetHeadStartPosition(int pos)
        {
            suppressValueChangedEvents = true;
            try
            {
                var max = (int)nudHeadStartPos.Maximum;
                var min = (int)nudHeadStartPos.Minimum;
                var newVal = Math.Max(min, Math.Min(max, pos));
                nudHeadStartPos.Value = newVal;
            }
            finally
            {
                suppressValueChangedEvents = false;
            }
        }

        /// <summary>
        /// Updates head start maximum to match disk size and clamps current value
        /// </summary>
        private void UpdateHeadStartMaximumFromDiskSize()
        {
            int disk = Math.Max(1, (int)nudDiskSize.Value);
            int maxHead = Math.Max(0, disk - 1);

            suppressValueChangedEvents = true;
            try
            {
                nudHeadStartPos.Maximum = maxHead;
                if (nudHeadStartPos.Value > maxHead) nudHeadStartPos.Value = maxHead;
            }
            finally
            {
                suppressValueChangedEvents = false;
            }
        }

        /// <summary>
        /// Sets the request text box content from a list of cylinder numbers
        /// </summary>
        public void SetRequestText(IEnumerable<int> requests)
        {
            if (requests == null) rTxtBoxRequestList.Clear();
            else rTxtBoxRequestList.Text = string.Join(", ", requests);
        }

        /// <summary>
        /// Parses integer cylinder requests from delimited text
        /// </summary>
        private static IEnumerable<int> ParseRequestsFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Array.Empty<int>();
            var parts = text.Split(new[] { ',', ';', '\n', ' ', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<int>(parts.Length);
            foreach (var p in parts)
            {
                if (int.TryParse(p.Trim(), out var v)) list.Add(v);
            }
            return list;
        }

        /// <summary>
        /// Sets the play/pause state without triggering events
        /// </summary>
        public void SetPlaying(bool playing)
        {
            isPlaying = playing;
            btnPlay.Text = isPlaying ? "Pause" : "Play";
        }

        /// <summary>
        /// Sets the speed slider value without triggering events
        /// </summary>
        public void SetSpeed(int value)
        {
            if (value < trkBarSimSpeed.Minimum || value > trkBarSimSpeed.Maximum) return;
            trkBarSimSpeed.Value = value;
        }

        /// <summary>
        /// Sets the selected algorithm programmatically
        /// </summary>
        public void SetAlgorithm(SchedulingAlgorithm alg)
        {
            var text = alg switch
            {
                SchedulingAlgorithm.FCFS => "FCFS",
                SchedulingAlgorithm.SSTF => "SSTF",
                SchedulingAlgorithm.SCAN => "SCAN",
                SchedulingAlgorithm.CSCAN => "C-SCAN",
                SchedulingAlgorithm.LOOK => "LOOK",
                SchedulingAlgorithm.CLOOK => "C-LOOK",
                _ => "FCFS"
            };
            var idx = cboBoxSchedulingAlgorithm.Items.IndexOf(text);
            if (idx >= 0) cboBoxSchedulingAlgorithm.SelectedIndex = idx;
            if (idx >= 0) UpdateControlsEnabledState(true);
        }

        /// <summary>
        /// Resets all controls to their initial startup values
        /// </summary>
        public void ResetToInitialState()
        {
            suppressValueChangedEvents = true;
            try
            {
                cboBoxSchedulingAlgorithm.SelectedIndex = 0;

                nudDiskSize.Value = InitialDiskSize;
                nudHeadStartPos.Value = InitialHeadStartPosition;

                UpdateHeadStartMaximumFromDiskSize();

                rTxtBoxRequestList.Clear();

                trkBarSimSpeed.Value = InitialSpeedValue;

                isPlaying = false;
                btnPlay.Text = "Play";

                try { chkBoxShowStepbyStep.Checked = false; } catch { }

                UpdateControlsEnabledState(false);
            }
            finally
            {
                suppressValueChangedEvents = false;
            }
        }

        /// <summary>
        /// Handles control load event
        /// </summary>
        private void ModeControl_Load(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// Handles request text box text changed event
        /// </summary>
        private void rTxtBoxRequestList_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
