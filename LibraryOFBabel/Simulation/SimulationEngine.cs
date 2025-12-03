using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation.Algorithms;

namespace LibraryOFBabel.Simulation
{
    /// <summary>
    /// Defines the available disk scheduling algorithms.
    /// </summary>
    public enum SchedulingAlgorithm
    {
        /// <summary>First-Come, First-Served - services requests in arrival order.</summary>
        FCFS,
        /// <summary>Shortest Seek Time First - services the closest request to current head position.</summary>
        SSTF,
        /// <summary>SCAN - moves to disk edge, then reverses direction.</summary>
        SCAN,
        /// <summary>Circular SCAN - moves to disk edge, then wraps to opposite edge.</summary>
        CSCAN,
        /// <summary>LOOK - moves until no more requests, then reverses direction.</summary>
        LOOK,
        /// <summary>Circular LOOK - wraps to furthest request in same direction.</summary>
        CLOOK
    }

    /// <summary>
    /// Contains statistical information about the simulation's performance.
    /// </summary>
    public sealed class SimulationStats
    {
        /// <summary>
        /// Total accumulated seek distance across all serviced requests.
        /// </summary>
        public long TotalSeekDistance { get; internal set; }
        
        /// <summary>
        /// Total number of requests that have been serviced.
        /// </summary>
        public int RequestsServed { get; internal set; }
        
        /// <summary>
        /// Average seek distance per request, calculated as TotalSeekDistance / RequestsServed.
        /// </summary>
        public double AverageSeek => RequestsServed == 0 ? 0.0 : (double)TotalSeekDistance / RequestsServed;
    }

    /// <summary>
    /// Represents the current state of the disk scheduling simulation.
    /// Contains all information needed by scheduling algorithms to make decisions.
    /// </summary>
    public sealed class SimulationState
    {
        /// <summary>
        /// The total size of the disk (number of tracks/cylinders).
        /// </summary>
        public int DiskSize { get; internal set; }
        
        /// <summary>
        /// The current position of the disk head (0 to DiskSize-1).
        /// </summary>
        public int HeadPosition { get; internal set; }
        
        /// <summary>
        /// The current direction of head movement: +1 for increasing (right), -1 for decreasing (left).
        /// </summary>
        public int Direction { get; internal set; }
        
        /// <summary>
        /// Read-only list of pending requests waiting to be serviced.
        /// </summary>
        public IReadOnlyList<int> PendingRequests => pendingRequests.AsReadOnly();
        
        /// <summary>
        /// The currently active scheduling algorithm.
        /// </summary>
        public SchedulingAlgorithm Algorithm { get; internal set; }

        /// <summary>
        /// Internal mutable list of pending requests.
        /// </summary>
        internal List<int> pendingRequests = new();
        
        /// <summary>
        /// Per-layer rotation offsets for visualization purposes.
        /// </summary>
        internal List<double> layerRotationOffsets = new();

        /// <summary>
        /// Reusable buffer for algorithms to copy pending requests into without allocations.
        /// This buffer is internal and intended for single-threaded use.
        /// </summary>
        internal int[] reusableRequestBuffer = Array.Empty<int>();
        
        /// <summary>
        /// The number of valid entries currently in the reusable request buffer.
        /// </summary>
        internal int reusableRequestCount = 0;

        /// <summary>
        /// Indicates the algorithm chose a target via a wrap/jump (C-LOOK / C-SCAN behavior).
        /// When true, the SimulationEngine treats the head movement as instantaneous (no seek cost).
        /// </summary>
        internal bool LastOperationWasWrap = false;

        /// <summary>
        /// Ensures the reusable request buffer has at least the specified capacity.
        /// Grows the buffer if needed using a doubling strategy.
        /// </summary>
        /// <param name="capacity">The minimum required capacity.</param>
        internal void EnsureReusableRequestBufferCapacity(int capacity)
        {
            if (reusableRequestBuffer.Length >= capacity) return;
            int newSize = Math.Max(capacity, Math.Max(4, reusableRequestBuffer.Length * 2));
            reusableRequestBuffer = new int[newSize];
        }

        /// <summary>
        /// Copies the current pending requests into the reusable buffer and returns the count copied.
        /// Used by algorithms to efficiently process requests without allocation overhead.
        /// </summary>
        /// <returns>The number of requests copied into the buffer.</returns>
        internal int FillReusableRequestBuffer()
        {
            int c = pendingRequests.Count;
            if (c == 0)
            {
                reusableRequestCount = 0;
                return 0;
            }

            EnsureReusableRequestBufferCapacity(c);
            for (int i = 0; i < c; i++) reusableRequestBuffer[i] = pendingRequests[i];
            reusableRequestCount = c;
            return c;
        }
    }

    /// <summary>
    /// The main simulation engine that manages disk scheduling simulation.
    /// Handles state management, algorithm execution, statistics tracking, and step-by-step navigation.
    /// </summary>
    public sealed class SimulationEngine : IDisposable
    {
        /// <summary>
        /// The current state of the simulation.
        /// </summary>
        private readonly SimulationState state;
        
        /// <summary>
        /// Accumulated statistics about the simulation's performance.
        /// </summary>
        private readonly SimulationStats stats = new();
        
        /// <summary>
        /// Indicates whether this engine has been disposed.
        /// </summary>
        private bool disposed;

        /// <summary>
        /// The current scheduling algorithm strategy being used.
        /// </summary>
        private IDiskSchedulingAlgorithm strategy;
        
        /// <summary>
        /// Records simulation steps for history navigation (back/forward through steps).
        /// </summary>
        private readonly SimulationStepRecorder stepRecorder = new();
        
        /// <summary>
        /// Snapshot of the simulation state before any steps were taken.
        /// Used to navigate back to the initial state.
        /// </summary>
        private SimulationStepRecorder.SimulationSnapshot? initialSnapshot;
        
        /// <summary>
        /// Flag indicating whether step-by-step recording is currently enabled.
        /// </summary>
        private bool recordingSteps = false;

        /// <summary>
        /// Raised when the simulation state changes (head moves, requests added/removed, etc.).
        /// </summary>
        public event EventHandler<SimulationState>? StateChanged;
        
        /// <summary>
        /// Raised when the simulation statistics change (after serving a request).
        /// </summary>
        public event EventHandler<SimulationStats>? StatisticsChanged;

        /// <summary>
        /// Initializes a new instance of the SimulationEngine with the specified parameters.
        /// </summary>
        /// <param name="diskSize">The total size of the disk (number of tracks/cylinders).</param>
        /// <param name="initialHead">The initial position of the disk head.</param>
        /// <param name="initialAlgorithm">The initial scheduling algorithm to use.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when diskSize is less than or equal to zero.</exception>
        public SimulationEngine(int diskSize = 200, int initialHead = 0, SchedulingAlgorithm initialAlgorithm = SchedulingAlgorithm.FCFS)
        {
            if (diskSize <= 0) throw new ArgumentOutOfRangeException(nameof(diskSize));
            state = new SimulationState
            {
                DiskSize = diskSize,
                HeadPosition = Math.Clamp(initialHead, 0, diskSize - 1),
                Direction = +1,
                Algorithm = initialAlgorithm
            };

            strategy = new SchedulingStrategy(state.Algorithm);
            
            CaptureInitialSnapshot();
        }

        /// <summary>
        /// Gets the current simulation state.
        /// </summary>
        public SimulationState CurrentState => state;
        
        /// <summary>
        /// Gets the current simulation statistics.
        /// </summary>
        public SimulationStats CurrentStats => stats;
        
        /// <summary>
        /// Gets the next request that will be serviced according to the current algorithm.
        /// Returns null if no pending requests exist.
        /// </summary>
        public int? NextRequest => state.pendingRequests.Any() ? strategy.ChooseNextRequest(state) : null;
        
        /// <summary>
        /// Gets the step recorder instance for accessing step history.
        /// </summary>
        public SimulationStepRecorder StepRecorder => stepRecorder;
        
        /// <summary>
        /// Gets whether step recording is currently enabled.
        /// </summary>
        public bool IsRecordingSteps => recordingSteps;
        
        /// <summary>
        /// Gets whether navigation to the previous step is possible.
        /// </summary>
        public bool CanNavigateBack => stepRecorder.CanStepBack || (stepRecorder.CurrentStepIndex == 0 && initialSnapshot != null);
        
        /// <summary>
        /// Gets whether navigation to the next step in history is possible.
        /// </summary>
        public bool CanNavigateForward => stepRecorder.CanStepForward;

        /// <summary>
        /// Enables or disables step recording. When enabled, captures the initial state.
        /// </summary>
        /// <param name="enable">True to enable step recording, false to disable.</param>
        public void EnableStepRecording(bool enable)
        {
            if (enable && !recordingSteps)
            {
                CaptureInitialSnapshot();
                stepRecorder.Clear();
            }
            recordingSteps = enable;
        }
        
        /// <summary>
        /// Captures the current simulation state as the initial snapshot for history navigation.
        /// </summary>
        private void CaptureInitialSnapshot()
        {
            initialSnapshot = new SimulationStepRecorder.SimulationSnapshot
            {
                HeadPosition = state.HeadPosition,
                Direction = state.Direction,
                PendingRequests = new List<int>(state.pendingRequests),
                TotalSeekDistance = stats.TotalSeekDistance,
                RequestsServed = stats.RequestsServed,
                ServedRequest = null,
                SeekDistanceForThisStep = 0
            };
        }

        /// <summary>
        /// Enqueues a single request at the specified disk position.
        /// Ignores out-of-range positions.
        /// </summary>
        /// <param name="position">The disk position (track/cylinder) to add to the request queue.</param>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public void EnqueueRequest(int position)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (position < 0 || position >= state.DiskSize) return;
            state.pendingRequests.Add(position);
            RaiseStateChanged();
        }

        /// <summary>
        /// Enqueues multiple requests at once.
        /// </summary>
        /// <param name="positions">The collection of disk positions to add to the request queue.</param>
        public void EnqueueRequests(IEnumerable<int> positions)
        {
            foreach (var p in positions) EnqueueRequest(p);
        }

        /// <summary>
        /// Removes all pending requests from the queue.
        /// </summary>
        public void ClearRequests()
        {
            state.pendingRequests.Clear();
            RaiseStateChanged();
        }

        /// <summary>
        /// Executes a single simulation step: moves the head to the next request according to the current algorithm.
        /// Records the step if step recording is enabled.
        /// </summary>
        /// <returns>True if a request was served, false if no pending requests or the step moved to an edge without serving.</returns>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public bool Step()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (!state.pendingRequests.Any()) return false;

            /// <summary>
            /// Total disk size for boundary checking.
            /// </summary>
            int disk = Math.Max(1, state.DiskSize);

            state.LastOperationWasWrap = false;

            /// <summary>
            /// The target position selected by the scheduling algorithm.
            /// </summary>
            int target = strategy.ChooseNextRequest(state);
            
            /// <summary>
            /// Indicates whether the algorithm performed a circular wrap.
            /// </summary>
            bool wrapped = state.LastOperationWasWrap;

            /// <summary>
            /// Seek distance for this step (0 if wrapped).
            /// </summary>
            var distance = wrapped ? 0 : Math.Abs(state.HeadPosition - target);
            stats.TotalSeekDistance += distance;

            /// <summary>
            /// Previous head position before the move.
            /// </summary>
            int prev = state.HeadPosition;
            state.HeadPosition = target;

            // Update direction based on movement (unless wrapped)
            if (!wrapped && distance > 0)
            {
                state.Direction = (target > prev) ? +1 : -1;
            }

            // SCAN algorithm specific: reverse direction at disk boundaries
            if (state.Algorithm == SchedulingAlgorithm.SCAN)
            {
                if (state.HeadPosition == 0)
                {
                    state.Direction = +1;
                }
                else if (state.HeadPosition == disk - 1)
                {
                    state.Direction = -1;
                }
            }

            /// <summary>
            /// Indicates whether a request was actually removed (serviced).
            /// </summary>
            var removed = state.pendingRequests.Remove(target);
            
            /// <summary>
            /// The request position that was served in this step (null if none).
            /// </summary>
            int? servedRequest = removed ? (int?)target : null;
            
            if (removed)
            {
                stats.RequestsServed += 1;
                RaiseStatisticsChanged();
            }

            state.LastOperationWasWrap = false;
            
            // Record this step if recording is enabled
            if (recordingSteps)
            {
                stepRecorder.RecordStep(state, stats, servedRequest, distance);
            }

            RaiseStateChanged();
            return removed;
        }
        
        /// <summary>
        /// Navigates to the previous step in the history.
        /// If at step 0, navigates to the initial state before any steps.
        /// </summary>
        /// <returns>True if navigation was successful, false if already at the beginning.</returns>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public bool StepBack()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            
            // Check if we're at step 0 and need to go to initial state
            if (stepRecorder.CurrentStepIndex == 0 && initialSnapshot != null)
            {
                RestoreSnapshot(initialSnapshot);
                stepRecorder.JumpToStep(-1); // Set recorder to before first step
                return true;
            }
            
            var snapshot = stepRecorder.StepBack();
            if (snapshot == null) return false;
            
            RestoreSnapshot(snapshot);
            return true;
        }
        
        /// <summary>
        /// Navigates to the next step in the history.
        /// If before step 0, navigates to step 0.
        /// </summary>
        /// <returns>True if navigation was successful, false if already at the end.</returns>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public bool StepForward()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            
            // If we're before step 0, move to step 0
            if (stepRecorder.CurrentStepIndex < 0 && stepRecorder.TotalSteps > 0)
            {
                var snapshot = stepRecorder.JumpToStep(0);
                if (snapshot != null)
                {
                    RestoreSnapshot(snapshot);
                    return true;
                }
                return false;
            }
            
            var nextSnapshot = stepRecorder.StepForward();
            if (nextSnapshot == null) return false;
            
            RestoreSnapshot(nextSnapshot);
            return true;
        }
        
        /// <summary>
        /// Restores the simulation state and statistics from a snapshot.
        /// Raises state and statistics change events.
        /// </summary>
        /// <param name="snapshot">The snapshot to restore from.</param>
        private void RestoreSnapshot(SimulationStepRecorder.SimulationSnapshot snapshot)
        {
            state.HeadPosition = snapshot.HeadPosition;
            state.Direction = snapshot.Direction;
            state.pendingRequests.Clear();
            state.pendingRequests.AddRange(snapshot.PendingRequests);
            
            stats.TotalSeekDistance = snapshot.TotalSeekDistance;
            stats.RequestsServed = snapshot.RequestsServed;
            
            RaiseStateChanged();
            RaiseStatisticsChanged();
        }

        /// <summary>
        /// Changes the disk size used by the simulation.
        /// Pending requests outside the new range are removed and head position is clamped.
        /// </summary>
        /// <param name="newSize">The new disk size (must be greater than 0).</param>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when newSize is less than or equal to zero.</exception>
        public void ChangeDiskSize(int newSize)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (newSize <= 0) throw new ArgumentOutOfRangeException(nameof(newSize));

            state.pendingRequests = state.pendingRequests.Where(r => r >= 0 && r < newSize).ToList();
            state.HeadPosition = Math.Clamp(state.HeadPosition, 0, newSize - 1);
            state.DiskSize = newSize;

            RaiseStateChanged();
        }

        /// <summary>
        /// Resets the simulation to its initial state.
        /// Clears all requests, resets statistics, and clears step history.
        /// </summary>
        /// <param name="headPosition">Optional new head position. If null, resets to 0.</param>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public void Reset(int? headPosition = null)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            state.pendingRequests.Clear();
            stats.TotalSeekDistance = 0;
            stats.RequestsServed = 0;
            state.HeadPosition = headPosition.HasValue ? Math.Clamp(headPosition.Value, 0, state.DiskSize - 1) : 0;
            state.Direction = +1;
            
            stepRecorder.Clear();
            CaptureInitialSnapshot();
            
            RaiseStatisticsChanged();
            RaiseStateChanged();
        }

        /// <summary>
        /// Changes the active scheduling algorithm.
        /// Clears step history when the algorithm changes.
        /// </summary>
        /// <param name="algorithm">The new scheduling algorithm to use.</param>
        /// <exception cref="ObjectDisposedException">Thrown if the engine has been disposed.</exception>
        public void ChangeAlgorithm(SchedulingAlgorithm algorithm)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            state.Algorithm = algorithm;
            strategy = new SchedulingStrategy(state.Algorithm);
            
            stepRecorder.Clear();
            CaptureInitialSnapshot();
            
            RaiseStateChanged();
        }

        /// <summary>
        /// Raises the StateChanged event with the current state.
        /// </summary>
        private void RaiseStateChanged()
        {
            StateChanged?.Invoke(this, state);
        }

        /// <summary>
        /// Raises the StatisticsChanged event with the current statistics.
        /// </summary>
        private void RaiseStatisticsChanged()
        {
            StatisticsChanged?.Invoke(this, stats);
        }

        /// <summary>
        /// Disposes the simulation engine, clearing all event handlers.
        /// </summary>
        public void Dispose()
        {
            disposed = true;
            StateChanged = null;
            StatisticsChanged = null;
        }
    }
}
