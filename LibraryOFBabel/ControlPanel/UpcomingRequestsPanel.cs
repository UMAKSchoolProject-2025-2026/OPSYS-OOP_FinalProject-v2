using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryOFBabel.ControlPanel
{
    /// <summary>
    /// Displays the "upcoming requests" area: previous (top), current (center), and upcoming list (bottom).
    /// </summary>
    public class UpcomingRequestsPanel : UserControl
    {
        /// <summary>
        /// Label displaying the last served request at the top of the panel.
        /// </summary>
        private readonly Label lblPrevious;

        /// <summary>
        /// Label displaying the current request being processed in the center.
        /// </summary>
        private readonly Label lblCurrent;

        /// <summary>
        /// FlowLayoutPanel containing the list of upcoming requests.
        /// </summary>
        private readonly FlowLayoutPanel pnlUpcomingList;

        /// <summary>
        /// Header label for the upcoming requests section.
        /// </summary>
        private readonly Label lblUpcomingHeader;

        /// <summary>
        /// The last served request value, null if no request has been served yet.
        /// </summary>
        private int? lastServed;

        /// <summary>
        /// The currently targeted request, null if idle.
        /// </summary>
        private int? currentRequest;

        /// <summary>
        /// List of pending upcoming requests in arrival order, excluding the current request.
        /// </summary>
        private List<int> upcoming = new List<int>();

        /// <summary>
        /// Maximum number of upcoming items to display in the list.
        /// </summary>
        public int MaxUpcomingToShow { get; set; } = 8;

        /// <summary>
        /// Timer for controlling the slide animation when requests are served.
        /// </summary>
        private System.Windows.Forms.Timer? animTimer;

        /// <summary>
        /// Current animation progress from 0 (start) to 1 (complete).
        /// </summary>
        private float animProgress = 1f;

        /// <summary>
        /// Duration of the slide animation in milliseconds.
        /// </summary>
        private const int AnimMs = 220;

        /// <summary>
        /// Starting Y position of the previous label before animation.
        /// </summary>
        private int animFromYPrev;

        /// <summary>
        /// Starting Y position of the current label before animation.
        /// </summary>
        private int animFromYCurrent;

        /// <summary>
        /// Starting Y position of the upcoming list panel before animation.
        /// </summary>
        private int animFromYList;

        /// <summary>
        /// Initializes a new instance of the UpcomingRequestsPanel with default layout and styling.
        /// </summary>
        public UpcomingRequestsPanel()
        {
            this.BackColor = SystemColors.Control;

            lblPrevious = new Label()
            {
                AutoSize = false,
                Height = 24,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(SystemFonts.DefaultFont.FontFamily, 9f, FontStyle.Regular),
                ForeColor = SystemColors.GrayText,
                Text = string.Empty
            };

            lblCurrent = new Label()
            {
                AutoSize = false,
                Height = 48,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(SystemFonts.DefaultFont.FontFamily, 16f, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Text = "Idle"
            };

            lblUpcomingHeader = new Label()
            {
                AutoSize = false,
                Height = 20,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(SystemFonts.DefaultFont.FontFamily, 9f, FontStyle.Regular),
                Text = "Upcoming"
            };

            pnlUpcomingList = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(4),
            };

            Controls.Add(pnlUpcomingList);
            Controls.Add(lblUpcomingHeader);
            Controls.Add(lblCurrent);
            Controls.Add(lblPrevious);

            this.Size = new Size(200, 300);

            animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animTimer.Tick += (s, e) => AnimateTick();
        }

        /// <summary>
        /// Updates the queue display with new data. Thread-safe method that can be called from any thread.
        /// </summary>
        /// <param name="upcomingRequests">Collection of upcoming requests in arrival order.</param>
        /// <param name="currentRequest">The request currently being processed, or null if idle.</param>
        /// <param name="lastServed">The last served request value, or null if none.</param>
        public void SetQueue(IEnumerable<int>? upcomingRequests, int? currentRequest, int? lastServed = null)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => SetQueue(upcomingRequests, currentRequest, lastServed)));
                return;
            }

            this.lastServed = lastServed;
            this.currentRequest = currentRequest;
            this.upcoming = upcomingRequests == null ? new List<int>() : upcomingRequests.ToList();

            UpdateVisuals();
        }

        /// <summary>
        /// Notifies the panel that a request was served, triggering a slide animation and updating the queue.
        /// </summary>
        /// <param name="servedValue">The value of the request that was just served.</param>
        /// <param name="newPending">Collection of new pending requests after serving.</param>
        public void NotifyServed(int servedValue, IEnumerable<int>? newPending)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => NotifyServed(servedValue, newPending)));
                return;
            }

            // start slide animation: store previous positions and replace data at end of animation
            if (animTimer != null && !animTimer.Enabled)
            {
                animProgress = 0f;
                // record initial layout Y offsets (we'll simply fade/translate visually)
                animFromYPrev = lblPrevious.Top;
                animFromYCurrent = lblCurrent.Top;
                animFromYList = pnlUpcomingList.Top;
                animTimer.Start();
            }

            // update data now so during animation new items are available to draw
            lastServed = servedValue;
            var list = (newPending ?? Enumerable.Empty<int>()).ToList();
            currentRequest = list.FirstOrDefault();
            upcoming = list.Skip(1).ToList();

            // ensure visuals reflect the new data at end of animation
        }

        /// <summary>
        /// Handles the animation tick event, updating control positions with eased motion.
        /// </summary>
        private void AnimateTick()
        {
            // simple linear animation
            animProgress += 16f / AnimMs;
            if (animProgress >= 1f)
            {
                animProgress = 1f;
                animTimer?.Stop();
            }

            // compute small translate offsets
            float t = Math.Min(1f, animProgress);
            float ease = 1f - (1f - t) * (1f - t);

            // translate current upwards and previous fades in
            lblCurrent.Top = animFromYCurrent - (int)(ease * 20);
            lblPrevious.Top = animFromYPrev - (int)(ease * 20);
            pnlUpcomingList.Top = animFromYList + (int)(ease * 20);

            if (animProgress >= 1f)
            {
                // restore normal layout and refresh list
                UpdateVisuals();
            }
        }

        /// <summary>
        /// Refreshes the visual display of all labels and the upcoming list based on current data.
        /// </summary>
        private void UpdateVisuals()
        {
            lblPrevious.Text = lastServed.HasValue ? $"Last: {lastServed.Value}" : string.Empty;
            lblCurrent.Text = currentRequest.HasValue ? currentRequest.Value.ToString() : "Idle";

            // update upcoming list items
            pnlUpcomingList.SuspendLayout();
            pnlUpcomingList.Controls.Clear();

            int countToShow = Math.Min(MaxUpcomingToShow, upcoming.Count);
            if (countToShow == 0)
            {
                var empty = CreateUpcomingItem("-- no upcoming requests --", subdued: true);
                pnlUpcomingList.Controls.Add(empty);
            }
            else
            {
                for (int i = 0; i < countToShow; i++)
                {
                    var v = upcoming[i];
                    var lbl = CreateUpcomingItem(v.ToString(), subdued: false);
                    pnlUpcomingList.Controls.Add(lbl);
                }

                if (upcoming.Count > countToShow)
                {
                    var more = CreateUpcomingItem($"... and {upcoming.Count - countToShow} more", subdued: true);
                    pnlUpcomingList.Controls.Add(more);
                }
            }

            pnlUpcomingList.ResumeLayout();
        }

        /// <summary>
        /// Creates a label control for displaying an item in the upcoming list.
        /// </summary>
        /// <param name="text">The text to display in the label.</param>
        /// <param name="subdued">Whether to style the label with subdued colors for secondary information.</param>
        /// <returns>A configured Label control ready to be added to the panel.</returns>
        private Control CreateUpcomingItem(string text, bool subdued)
        {
            var lbl = new Label()
            {
                AutoSize = false,
                Height = 28,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Regular),
                Text = text,
                Margin = new Padding(2),
            };

            if (subdued)
            {
                lbl.ForeColor = SystemColors.GrayText;
            }
            else
            {
                lbl.ForeColor = Color.Black;
                lbl.BackColor = Color.FromArgb(240, 240, 255);
                lbl.BorderStyle = BorderStyle.FixedSingle;
            }

            return lbl;
        }
    }
}
