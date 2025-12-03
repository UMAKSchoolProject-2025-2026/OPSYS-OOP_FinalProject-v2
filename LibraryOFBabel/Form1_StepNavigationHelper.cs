using System;
using System.Linq;
using System.Windows.Forms;
using LibraryOFBabel.ControlPanel;

namespace LibraryOFBabel
{
    /// <summary>
    /// Partial class extension providing step navigation helper functionality for Form1
    /// </summary>
    public partial class Form1
    {
        /// <summary>
        /// Updates step navigation button states based on simulation history availability
        /// </summary>
        private void UpdateStepNavigationButtons()
        {
            try
            {
                var modeCtrl = controlManager?.GetInstance("mode") as ModeControl;
                if (modeCtrl == null || engine == null) return;

                // Find the prev/next buttons
                var btnPrevStep = modeCtrl.Controls.Find("btnPrevStep", true).FirstOrDefault() as Button;
                var btnNextStep = modeCtrl.Controls.Find("btnNextStep", true).FirstOrDefault() as Button;

                if (btnPrevStep != null)
                {
                    btnPrevStep.Enabled = engine.CanNavigateBack;
                }

                if (btnNextStep != null)
                {
                    // Enable if we can navigate forward OR if there are pending requests to process
                    bool canStep = engine.CanNavigateForward || engine.CurrentState.PendingRequests.Any();
                    btnNextStep.Enabled = canStep;
                }
            }
            catch { /* Ignore button update errors */ }
        }
    }
}
