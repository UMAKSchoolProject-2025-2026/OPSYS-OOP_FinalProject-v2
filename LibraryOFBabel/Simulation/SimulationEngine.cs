using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation.Algorithms;

namespace LibraryOFBabel.Simulation
{
    public enum SchedulingAlgorithm
    {
        FCFS,
        SSTF,
        SCAN,
        CSCAN,
        LOOK,
        CLOOK
    }

    public sealed class SimulationStats
    {
        public long TotalSeekDistance { get; internal set; }
        public int RequestsServed { get; internal set; }
        public double AverageSeek => RequestsServed == 0 ? 0.0 : (double)TotalSeekDistance / RequestsServed;
    }

    public sealed class SimulationState
    {
        public int DiskSize { get; internal set; }
        public int HeadPosition { get; internal set; }
        public int Direction { get; internal set; } // +1 = increasing, -1 = decreasing
        public IReadOnlyList<int> PendingRequests => pendingRequests.AsReadOnly();
        public SchedulingAlgorithm Algorithm { get; internal set; }

        internal List<int> pendingRequests = new();
        internal List<double> layerRotationOffsets = new(); // Added for per-layer rotations

        // Reusable buffer for algorithms to copy pending requests into and operate on without allocations.
        // This buffer is internal and intended for single-threaded use (the SimulationEngine is not thread-safe).
        internal int[] reusableRequestBuffer = Array.Empty<int>();
        internal int reusableRequestCount = 0;

        // Indicates the algorithm chose a target via a wrap/jump (C-LOOK / C-SCAN behavior).
        // When true, the SimulationEngine should treat the head movement as an instantaneous wrap (no seek cost)
        // and preserve the motion direction as appropriate for circular algorithms.
        internal bool LastOperationWasWrap = false;

        internal void EnsureReusableRequestBufferCapacity(int capacity)
        {
            if (reusableRequestBuffer.Length >= capacity) return;
            int newSize = Math.Max(capacity, Math.Max(4, reusableRequestBuffer.Length * 2));
            reusableRequestBuffer = new int[newSize];
        }

        // Copies the current pending requests into the reusable buffer and returns the count copied.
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

    public sealed class SimulationEngine : IDisposable
    {
        private readonly SimulationState state;
        private readonly SimulationStats stats = new();
        private bool disposed;

        private IDiskSchedulingAlgorithm strategy;

        public event EventHandler<SimulationState>? StateChanged;
        public event EventHandler<SimulationStats>? StatisticsChanged;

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
        }

        public SimulationState CurrentState => state;
        public SimulationStats CurrentStats => stats;
        public int? NextRequest => state.pendingRequests.Any() ? strategy.ChooseNextRequest(state) : null;

        // Enqueue a single request (will be ignored if out-of-range)
        public void EnqueueRequest(int position)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (position < 0 || position >= state.DiskSize) return;
            state.pendingRequests.Add(position);
            RaiseStateChanged();
        }

        // Enqueue multiple requests
        public void EnqueueRequests(IEnumerable<int> positions)
        {
            foreach (var p in positions) EnqueueRequest(p);
        }

        // Remove all pending requests
        public void ClearRequests()
        {
            state.pendingRequests.Clear();
            RaiseStateChanged();
        }

        // Step: moves head to the next request according to current algorithm.
        // Returns true if a request was served; false if no pending requests or the step moved to an edge without serving.
        public bool Step()
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (!state.pendingRequests.Any()) return false;

            int disk = Math.Max(1, state.DiskSize);

            // Allow algorithms to set LastOperationWasWrap on the state to indicate a wrap/jump occurred
            state.LastOperationWasWrap = false;

            int target = strategy.ChooseNextRequest(state);

            bool wrapped = state.LastOperationWasWrap;

            // Move head directly to target (single-step behavior per user request)
            var distance = wrapped ? 0 : Math.Abs(state.HeadPosition - target);
            stats.TotalSeekDistance += distance;

            // capture previous head for correct direction
            int prev = state.HeadPosition;
            state.HeadPosition = target;

            if (!wrapped && distance > 0)
            {
                state.Direction = (target > prev) ? +1 : -1;
            }

            // Special-case: for SCAN, if we reached a physical edge, flip direction now so subsequent NextRequest reflects reversal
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

            // remove one instance of the served request (if present)
            var removed = state.pendingRequests.Remove(target);
            if (removed)
            {
                stats.RequestsServed += 1;
                RaiseStatisticsChanged();
            }

            // Clear wrap flag for next step
            state.LastOperationWasWrap = false;

            RaiseStateChanged();
            return removed;
        }

        /// <summary>
        /// Change the disk size used by the simulation. Pending requests outside the new range are removed
        /// and head position is clamped to the new size. Raises StateChanged.
        /// </summary>
        public void ChangeDiskSize(int newSize)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            if (newSize <= 0) throw new ArgumentOutOfRangeException(nameof(newSize));

            // remove requests out of range
            state.pendingRequests = state.pendingRequests.Where(r => r >= 0 && r < newSize).ToList();

            // clamp head position
            state.HeadPosition = Math.Clamp(state.HeadPosition, 0, newSize - 1);

            // update disk size
            state.DiskSize = newSize;

            // notify listeners
            RaiseStateChanged();
        }

        public void Reset(int? headPosition = null)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            state.pendingRequests.Clear();
            stats.TotalSeekDistance = 0;
            stats.RequestsServed = 0;
            state.HeadPosition = headPosition.HasValue ? Math.Clamp(headPosition.Value, 0, state.DiskSize - 1) : 0;
            state.Direction = +1;
            RaiseStatisticsChanged();
            RaiseStateChanged();
        }

        public void ChangeAlgorithm(SchedulingAlgorithm algorithm)
        {
            if (disposed) throw new ObjectDisposedException(nameof(SimulationEngine));
            state.Algorithm = algorithm;
            strategy = new SchedulingStrategy(state.Algorithm);
            RaiseStateChanged();
        }

        private void RaiseStateChanged()
        {
            StateChanged?.Invoke(this, state);
        }

        private void RaiseStatisticsChanged()
        {
            StatisticsChanged?.Invoke(this, stats);
        }

        public void Dispose()
        {
            disposed = true;
            StateChanged = null;
            StatisticsChanged = null;
        }
    }
}
