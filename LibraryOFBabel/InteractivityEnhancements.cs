using System;
using System.Windows.Forms;
using LibraryOFBabel.Simulation;
using LibraryOFBabel.Visualization;

namespace LibraryOFBabel
{
    /// <summary>
    /// Provides additional interactivity features: context menus and visual feedback
    /// </summary>
    public class InteractivityEnhancements
    {
        /// <summary>Reference to the parent Form1 instance</summary>
        private readonly Form1 parentForm;
        
        /// <summary>Reference to the radial renderer for visualization</summary>
        private readonly RadialRenderer? renderer;
        
        /// <summary>Reference to the simulation engine</summary>
        private readonly SimulationEngine? engine;
        
        /// <summary>Context menu for node interaction</summary>
        private ContextMenuStrip? nodeContextMenu;

        /// <summary>
        /// Initializes interactivity enhancements with required dependencies
        /// </summary>
        public InteractivityEnhancements(Form1 form, RadialRenderer? renderer, SimulationEngine? engine)
        {
            parentForm = form;
            this.renderer = renderer;
            this.engine = engine;
        }

        /// <summary>
        /// Initializes all interactivity enhancements including context menus
        /// </summary>
        public void Initialize()
        {
            SetupContextMenu();
        }

        /// <summary>
        /// Sets up right-click context menu on visualization with node interaction options
        /// </summary>
        private void SetupContextMenu()
        {
            if (renderer == null) return;

            nodeContextMenu = new ContextMenuStrip();
            
            var addItem = new ToolStripMenuItem("?? Add Request Here");
            addItem.Click += (s, e) => OnContextMenuAddRequest();
            nodeContextMenu.Items.Add(addItem);

            var removeItem = new ToolStripMenuItem("? Remove Request");
            removeItem.Click += (s, e) => OnContextMenuRemoveRequest();
            nodeContextMenu.Items.Add(removeItem);

            nodeContextMenu.Items.Add(new ToolStripSeparator());

            var setHeadItem = new ToolStripMenuItem("?? Set Head Position Here");
            setHeadItem.Click += (s, e) => OnContextMenuSetHead();
            nodeContextMenu.Items.Add(setHeadItem);

            nodeContextMenu.Items.Add(new ToolStripSeparator());

            var infoItem = new ToolStripMenuItem("?? View Track Info");
            infoItem.Click += (s, e) => OnContextMenuViewInfo();
            nodeContextMenu.Items.Add(infoItem);

            var control = renderer.GetVisualizationControl();
            control.ContextMenuStrip = nodeContextMenu;

            control.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    lastRightClickX = e.X;
                    lastRightClickY = e.Y;
                }
            };
        }

        /// <summary>X coordinate of last right-click position</summary>
        private float lastRightClickX;
        
        /// <summary>Y coordinate of last right-click position</summary>
        private float lastRightClickY;

        /// <summary>
        /// Gets the node index at the last right-click position using hit testing
        /// </summary>
        /// <returns>Node index or -1 if no node was clicked</returns>
        private int GetNodeIndexAtLastRightClick()
        {
            // Hit testing logic needs to be exposed from RadialRenderer
            return -1;
        }

        #region Context Menu Handlers

        /// <summary>
        /// Handles context menu action to add a request at the clicked node
        /// </summary>
        private void OnContextMenuAddRequest()
        {
            int nodeIndex = GetNodeIndexAtLastRightClick();
            if (nodeIndex >= 0 && engine != null)
            {
                engine.EnqueueRequest(nodeIndex);
                MessageBox.Show($"?? Added request at track {nodeIndex}", "Request Added", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Context menu is not fully implemented yet.\nUse left-click to add requests.", 
                    "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles context menu action to remove a request at the clicked node
        /// </summary>
        private void OnContextMenuRemoveRequest()
        {
            int nodeIndex = GetNodeIndexAtLastRightClick();
            if (nodeIndex >= 0 && engine != null)
            {
                var state = engine.CurrentState;
                var pending = state.PendingRequests;
                
                if (pending.Contains(nodeIndex))
                {
                    MessageBox.Show($"Removed request at track {nodeIndex}", "Request Removed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No pending request at this track.", "Remove Request", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Context menu is not fully implemented yet.", 
                    "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles context menu action to set head position to the clicked node
        /// </summary>
        private void OnContextMenuSetHead()
        {
            int nodeIndex = GetNodeIndexAtLastRightClick();
            if (nodeIndex >= 0 && engine != null)
            {
                engine.Reset(nodeIndex);
                MessageBox.Show($"?? Head position set to track {nodeIndex}", "Head Position Changed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Context menu is not fully implemented yet.", 
                    "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Handles context menu action to view detailed information about the clicked node
        /// </summary>
        private void OnContextMenuViewInfo()
        {
            int nodeIndex = GetNodeIndexAtLastRightClick();
            if (nodeIndex >= 0 && engine != null)
            {
                var state = engine.CurrentState;
                int distance = Math.Abs(nodeIndex - state.HeadPosition);
                bool hasPending = state.PendingRequests.Contains(nodeIndex);
                int count = state.PendingRequests.Count(r => r == nodeIndex);

                string info = $"?? Track {nodeIndex} Information\n\n" +
                             $"Distance from head: {distance} tracks\n" +
                             $"Status: {(hasPending ? "PENDING" : "Empty")}\n" +
                             $"Pending requests: {count}\n" +
                             $"Algorithm: {state.Algorithm}";

                MessageBox.Show(info, "Track Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Context menu is not fully implemented yet.\nHover over tracks for information.", 
                    "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion
    }
}
