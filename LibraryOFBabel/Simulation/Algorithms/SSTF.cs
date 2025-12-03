using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the Shortest Seek Time First (SSTF) disk scheduling algorithm.
    /// Always selects the pending request that is closest to the current head position.
    /// </summary>
    public static class SSTF
    {
        /// <summary>
        /// Simulates the SSTF algorithm and calculates total seek distance and visit order.
        /// At each step, selects the request with minimum distance from current head position.
        /// </summary>
        /// <param name="state">The current simulation state containing head position and pending requests.</param>
        /// <returns>A tuple containing the total seek distance and the order in which requests are visited.</returns>
        /// <exception cref="ArgumentNullException">Thrown when state is null.</exception>
        public static (long TotalDistance, List<int> VisitOrder) Simulate(SimulationState state)
        {
            if (state is null) throw new ArgumentNullException(nameof(state));
            
            /// <summary>
            /// Local copy of pending requests that will be modified as requests are serviced.
            /// </summary>
            var pending = new List<int>(state.PendingRequests);
            
            /// <summary>
            /// Accumulated seek distance for servicing all requests.
            /// </summary>
            long total = 0;
            
            /// <summary>
            /// Current head position, updated as requests are serviced.
            /// </summary>
            int head = state.HeadPosition;
            
            /// <summary>
            /// List of requests in the order they will be visited.
            /// </summary>
            var visit = new List<int>(pending.Count);
            
            while (pending.Count > 0)
            {
                // Find the request with minimum seek distance from current head position
                int best = pending.OrderBy(r => Math.Abs(r - head)).First();
                total += Math.Abs(head - best);
                head = best;
                visit.Add(best);
                pending.Remove(best);
            }
            
            return (total, visit);
        }
    }
}
