using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryOFBabel.Simulation
{
    /// <summary>
    /// Records each step of a simulation so that the user can navigate forward and backward through the history.
    /// Provides time-travel debugging capabilities for disk scheduling simulations.
    /// </summary>
    public sealed class SimulationStepRecorder
    {
        /// <summary>
        /// Collection of all recorded simulation snapshots in chronological order.
        /// </summary>
        private readonly List<SimulationSnapshot> history = new();
        
        /// <summary>
        /// Index of the currently viewed step in the history (-1 means at the "live" state before any recorded steps).
        /// </summary>
        private int currentIndex = -1;
        
        /// <summary>
        /// Represents a snapshot of the simulation state at a particular point in time.
        /// Captures all necessary information to restore the simulation to that exact state.
        /// </summary>
        public sealed class SimulationSnapshot
        {
            /// <summary>
            /// The position of the disk head at this snapshot.
            /// </summary>
            public int HeadPosition { get; set; }
            
            /// <summary>
            /// The direction of head movement at this snapshot (+1 for increasing, -1 for decreasing).
            /// </summary>
            public int Direction { get; set; }
            
            /// <summary>
            /// The list of pending requests at this snapshot.
            /// </summary>
            public List<int> PendingRequests { get; set; } = new();
            
            /// <summary>
            /// The cumulative total seek distance at this snapshot.
            /// </summary>
            public long TotalSeekDistance { get; set; }
            
            /// <summary>
            /// The total number of requests served up to this snapshot.
            /// </summary>
            public int RequestsServed { get; set; }
            
            /// <summary>
            /// The request that was served in this step, if any (null if this step moved to a boundary without serving).
            /// </summary>
            public int? ServedRequest { get; set; }
            
            /// <summary>
            /// The seek distance that was added in this specific step.
            /// </summary>
            public int SeekDistanceForThisStep { get; set; }
            
            /// <summary>
            /// Creates a deep copy of this snapshot to prevent external modifications.
            /// </summary>
            /// <returns>A new SimulationSnapshot instance with the same values.</returns>
            public SimulationSnapshot Clone()
            {
                return new SimulationSnapshot
                {
                    HeadPosition = HeadPosition,
                    Direction = Direction,
                    PendingRequests = new List<int>(PendingRequests),
                    TotalSeekDistance = TotalSeekDistance,
                    RequestsServed = RequestsServed,
                    ServedRequest = ServedRequest,
                    SeekDistanceForThisStep = SeekDistanceForThisStep
                };
            }
        }
        
        /// <summary>
        /// Gets whether we can navigate to a previous step in the history.
        /// Returns true if currentIndex is greater than 0.
        /// </summary>
        public bool CanStepBack => currentIndex > 0;
        
        /// <summary>
        /// Gets whether we can navigate to a next step in the recorded history.
        /// Returns true when viewing a historical step and not at the most recent step.
        /// </summary>
        public bool CanStepForward => currentIndex >= 0 && currentIndex < history.Count - 1;
        
        /// <summary>
        /// Gets whether we're currently viewing a historical step (not at the live/most recent state).
        /// </summary>
        public bool IsInHistoryView => currentIndex >= 0 && currentIndex < history.Count - 1;
        
        /// <summary>
        /// Gets the current step index (0-based). Returns -1 if at the live state before any recorded steps.
        /// </summary>
        public int CurrentStepIndex => currentIndex;
        
        /// <summary>
        /// Gets the total number of recorded steps in the history.
        /// </summary>
        public int TotalSteps => history.Count;
        
        /// <summary>
        /// Records a new simulation step after it has been executed.
        /// If currently viewing a historical step, all future steps are discarded (creating a new timeline branch).
        /// </summary>
        /// <param name="state">The current simulation state after the step was executed.</param>
        /// <param name="stats">The current simulation statistics after the step was executed.</param>
        /// <param name="servedRequest">The request that was served in this step, or null if none.</param>
        /// <param name="seekDistanceForStep">The seek distance that was added in this step.</param>
        public void RecordStep(SimulationState state, SimulationStats stats, int? servedRequest, int seekDistanceForStep)
        {
            /// <summary>
            /// Create a snapshot capturing the post-step state.
            /// </summary>
            var snapshot = new SimulationSnapshot
            {
                HeadPosition = state.HeadPosition,
                Direction = state.Direction,
                PendingRequests = new List<int>(state.PendingRequests),
                TotalSeekDistance = stats.TotalSeekDistance,
                RequestsServed = stats.RequestsServed,
                ServedRequest = servedRequest,
                SeekDistanceForThisStep = seekDistanceForStep
            };
            
            // If we're in the middle of history and taking a new step, discard all steps after current position
            if (currentIndex >= 0 && currentIndex < history.Count - 1)
            {
                history.RemoveRange(currentIndex + 1, history.Count - currentIndex - 1);
            }
            
            history.Add(snapshot);
            currentIndex = history.Count - 1; // Move to the newly added step
        }
        
        /// <summary>
        /// Navigates to the previous step in the history and returns its snapshot.
        /// Decrements the current index and returns a clone of the snapshot at the new position.
        /// </summary>
        /// <returns>A cloned snapshot of the previous step, or null if already at the beginning.</returns>
        public SimulationSnapshot? StepBack()
        {
            if (!CanStepBack) return null;
            
            currentIndex--;
            return history[currentIndex].Clone();
        }
        
        /// <summary>
        /// Navigates to the next step in the recorded history and returns its snapshot.
        /// Increments the current index and returns a clone of the snapshot at the new position.
        /// </summary>
        /// <returns>A cloned snapshot of the next step, or null if already at the end.</returns>
        public SimulationSnapshot? StepForward()
        {
            if (!CanStepForward) return null;
            
            currentIndex++;
            return history[currentIndex].Clone();
        }
        
        /// <summary>
        /// Gets the snapshot at the current position in the history.
        /// Useful for retrieving the current state when navigating through history.
        /// </summary>
        /// <returns>A cloned snapshot at the current index, or null if no history exists or index is invalid.</returns>
        public SimulationSnapshot? GetCurrentSnapshot()
        {
            if (currentIndex < 0 || currentIndex >= history.Count) return null;
            return history[currentIndex].Clone();
        }
        
        /// <summary>
        /// Jumps directly to a specific step index in the history.
        /// Updates the current index and returns the snapshot at that position.
        /// </summary>
        /// <param name="stepIndex">The 0-based index of the step to jump to.</param>
        /// <returns>A cloned snapshot at the specified index, or null if the index is out of range.</returns>
        public SimulationSnapshot? JumpToStep(int stepIndex)
        {
            if (stepIndex < -1 || stepIndex >= history.Count)
            {
                // Allow -1 to jump to before first step
                if (stepIndex != -1) return null;
            }
            
            currentIndex = stepIndex;
            
            // Return null for -1 (before first step), otherwise return the snapshot
            if (stepIndex < 0) return null;
            return history[currentIndex].Clone();
        }
        
        /// <summary>
        /// Clears all recorded history and resets the current index to the live state.
        /// Used when resetting the simulation or changing algorithms.
        /// </summary>
        public void Clear()
        {
            history.Clear();
            currentIndex = -1;
        }
        
        /// <summary>
        /// Returns to the live state by moving the current index to the most recent recorded step.
        /// Useful for exiting history view mode and returning to the latest state.
        /// </summary>
        /// <returns>A cloned snapshot of the most recent step, or null if no history exists.</returns>
        public SimulationSnapshot? ReturnToLive()
        {
            if (history.Count == 0) return null;
            
            currentIndex = history.Count - 1;
            return history[currentIndex].Clone();
        }
        
        /// <summary>
        /// Gets all recorded snapshots as a read-only collection.
        /// Useful for debugging, visualization, or building timeline UI components.
        /// </summary>
        /// <returns>A read-only list of all recorded snapshots.</returns>
        public IReadOnlyList<SimulationSnapshot> GetAllSnapshots()
        {
            return history.AsReadOnly();
        }
        
        /// <summary>
        /// Previews the snapshot we would navigate to if stepping back, without actually navigating.
        /// Useful for displaying tooltips or preview information in the UI.
        /// </summary>
        /// <returns>A cloned snapshot of the previous step, or null if cannot step back.</returns>
        public SimulationSnapshot? PeekPreviousStep()
        {
            if (!CanStepBack) return null;
            return history[currentIndex - 1].Clone();
        }
        
        /// <summary>
        /// Previews the snapshot we would navigate to if stepping forward, without actually navigating.
        /// Useful for displaying tooltips or preview information in the UI.
        /// </summary>
        /// <returns>A cloned snapshot of the next step, or null if cannot step forward.</returns>
        public SimulationSnapshot? PeekNextStep()
        {
            if (!CanStepForward) return null;
            return history[currentIndex + 1].Clone();
        }
        
        /// <summary>
        /// Gets the snapshot at a specific index without changing the current position.
        /// Useful for rebuilding the served sequence during navigation or for timeline visualization.
        /// </summary>
        /// <param name="index">The 0-based index of the step to retrieve.</param>
        /// <returns>A cloned snapshot at the specified index, or null if the index is out of range.</returns>
        public SimulationSnapshot? GetStepAtIndex(int index)
        {
            if (index < 0 || index >= history.Count) return null;
            return history[index].Clone();
        }
    }
}
