using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryOFBabel
{
    /// <summary>
    /// ===========================================
    /// DEPRACTED - WALA NA TO - DEPREACTED
    /// ===========================================
    /// </summary>

    /// <summary>
    /// Welcome dialog shown on first launch with quick tips
    /// </summary>
    public class WelcomeDialog : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private RichTextBox txtInstructions;
        private CheckBox chkDontShowAgain;
        private Button btnGetStarted;
        private Button btnKeyboardShortcuts;

        public bool DontShowAgain => chkDontShowAgain?.Checked ?? false;

        public WelcomeDialog()
        {
            InitializeComponents();
            SetupContent();
        }

        private void InitializeComponents()
        {
            this.Text = "Welcome to Disk Scheduling Simulator";
            this.Size = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 250);

            // Title
            lblTitle = new Label
            {
                Text = "?? Welcome to Disk Scheduling Simulator!",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Subtitle
            lblSubtitle = new Label
            {
                Text = "Learn disk scheduling algorithms interactively",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 55)
            };

            // Instructions
            txtInstructions = new RichTextBox
            {
                Location = new Point(20, 90),
                Size = new Size(540, 320),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5f)
            };

            // Don't show again checkbox
            chkDontShowAgain = new CheckBox
            {
                Text = "Don't show this again",
                Location = new Point(20, 425),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            // Buttons
            btnGetStarted = new Button
            {
                Text = "Get Started!",
                Location = new Point(440, 420),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGetStarted.FlatAppearance.BorderSize = 0;
            btnGetStarted.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

            btnKeyboardShortcuts = new Button
            {
                Text = "?? Shortcuts",
                Location = new Point(310, 420),
                Size = new Size(120, 35),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 120, 215),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnKeyboardShortcuts.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnKeyboardShortcuts.Click += BtnKeyboardShortcuts_Click;

            // Add controls
            this.Controls.AddRange(new Control[] 
            { 
                lblTitle, 
                lblSubtitle, 
                txtInstructions, 
                chkDontShowAgain,
                btnKeyboardShortcuts,
                btnGetStarted 
            });
        }

        private void SetupContent()
        {
            txtInstructions.Clear();

            // Add formatted instructions
            AppendBoldText("?? Quick Start Guide\n\n");
            
            AppendBoldText("1. Select an Algorithm\n");
            AppendRegularText("   Choose from FCFS, SSTF, SCAN, C-SCAN, LOOK, or C-LOOK\n");
            AppendRegularText("   Press 1-6 on your keyboard for quick switching!\n\n");

            AppendBoldText("2. Add Requests\n");
            AppendRegularText("   ? Click directly on any track in the circular disk\n");
            AppendRegularText("   ? Or type comma-separated values: 50, 100, 150\n");
            AppendRegularText("   ? Or generate random requests with the button\n\n");

            AppendBoldText("3. Run the Simulation\n");
            AppendRegularText("   ? Press Space or click Play to start\n");
            AppendRegularText("   ? Watch the cyan pointer move to serve requests\n");
            AppendRegularText("   ? Orange markers show pending requests\n");
            AppendRegularText("   ? Pulsing cyan glow highlights the next target\n\n");

            AppendBoldText("?? Pro Tips\n");
            AppendRegularText("   • Hover over tracks to see distance and status\n");
            AppendRegularText("   • Right-click for quick actions menu\n");
            AppendRegularText("   • Use arrow keys to step through requests\n");
            AppendRegularText("   • Check out the stats panel for seek distance formulas\n");
            AppendRegularText("   • Try different algorithms to compare efficiency!\n\n");

            AppendBoldText("?? What You'll Learn\n");
            AppendRegularText("   • How different algorithms choose the next request\n");
            AppendRegularText("   • Total seek distance and average seek time\n");
            AppendRegularText("   • Trade-offs between fairness and efficiency\n");

            txtInstructions.Select(0, 0);
        }

        private void AppendBoldText(string text)
        {
            int start = txtInstructions.TextLength;
            txtInstructions.AppendText(text);
            txtInstructions.Select(start, text.Length);
            txtInstructions.SelectionFont = new Font(txtInstructions.Font, FontStyle.Bold);
            txtInstructions.SelectionColor = Color.FromArgb(0, 102, 204);
            txtInstructions.Select(txtInstructions.TextLength, 0);
        }

        private void AppendRegularText(string text)
        {
            int start = txtInstructions.TextLength;
            txtInstructions.AppendText(text);
            txtInstructions.Select(start, text.Length);
            txtInstructions.SelectionFont = new Font(txtInstructions.Font, FontStyle.Regular);
            txtInstructions.SelectionColor = Color.FromArgb(60, 60, 60);
            txtInstructions.Select(txtInstructions.TextLength, 0);
        }

        private void BtnKeyboardShortcuts_Click(object? sender, EventArgs e)
        {
            string shortcuts = @"?? Keyboard Shortcuts

? Space          Play / Pause
? ?              Step forward
? ?              Step backward  
? R              Reset
? Delete         Clear all requests

? + / =          Speed up
? - / _          Speed down

? 1-6            Quick switch algorithms
? F1             Show help

??? Mouse Controls
? Left Click     Add request
? Right Click    Context menu
? Hover          Show info";

            MessageBox.Show(shortcuts, "Keyboard Shortcuts", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool ShouldShowWelcome()
        {
            try
            {
                // Check if user has disabled welcome screen
                string settingKey = "DiskScheduler_HideWelcome";
                string? value = Microsoft.Win32.Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\DiskScheduler", 
                    settingKey, 
                    "false") as string;
                
                return value != "true";
            }
            catch
            {
                return true; // Show on error
            }
        }

        public static void SaveWelcomePreference(bool dontShowAgain)
        {
            try
            {
                if (dontShowAgain)
                {
                    Microsoft.Win32.Registry.SetValue(
                        @"HKEY_CURRENT_USER\Software\DiskScheduler",
                        "DiskScheduler_HideWelcome",
                        "true");
                }
            }
            catch
            {
                // Ignore registry errors
            }
        }
    }
}
