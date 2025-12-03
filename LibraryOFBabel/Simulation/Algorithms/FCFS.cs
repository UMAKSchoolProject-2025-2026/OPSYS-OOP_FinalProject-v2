using System;
using System.Collections.Generic;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Static helper class for First-Come, First-Served (FCFS) disk scheduling algorithm.
    /// Provides utility methods for FCFS logic, servicing requests in arrival order.
    /// </summary>
    public static class FCFS
    {
        /// <summary>
        /// Selects the next request using FCFS semantics (first item in the pending list).
        /// </summary>
        /// <param name="pendingRequests">The collection of pending requests in arrival order.</param>
        /// <returns>The position of the first pending request.</returns>
        /// <exception cref="ArgumentNullException">Thrown when pendingRequests is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when no pending requests are available.</exception>
        public static int ChooseNext(IReadOnlyList<int> pendingRequests)
        {
            if (pendingRequests is null) throw new ArgumentNullException(nameof(pendingRequests));
            if (pendingRequests.Count == 0) throw new InvalidOperationException("No pending requests available.");

            return pendingRequests[0];
        }

        /// <summary>
        /// Convenience overload that accepts the simulation state and returns the next request.
        /// Uses the state's public PendingRequests collection.
        /// </summary>
        /// <param name="state">The current simulation state containing pending requests.</param>
        /// <returns>The position of the first pending request in the state's queue.</returns>
        /// <exception cref="ArgumentNullException">Thrown when state is null.</exception>
        public static int ChooseNext(SimulationState state)
        {
            if (state is null) throw new ArgumentNullException(nameof(state));
            return ChooseNext(state.PendingRequests);
        }

        /// <summary>
        /// Simulates servicing all pending requests using FCFS order and calculates total seek distance.
        /// This is a pure function that does not mutate the provided state.
        /// </summary>
        /// <param name="state">The current simulation state containing head position and pending requests.</param>
        /// <returns>A tuple containing the total seek distance and the order in which requests are visited.</returns>
        /// <exception cref="ArgumentNullException">Thrown when state is null.</exception>
        public static (long TotalDistance, List<int> VisitOrder) Simulate(SimulationState state)
        {
            if (state is null) throw new ArgumentNullException(nameof(state));
            
            /// <summary>
            /// Local copy of pending requests in arrival order.
            /// </summary>
            var seq = new List<int>(state.PendingRequests);
            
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
            var visit = new List<int>(seq.Count);
            
            // Service each request in arrival order
            foreach (var req in seq)
            {
                total += Math.Abs(head - req);
                head = req;
                visit.Add(req);
            }
            
            return (total, visit);
        }
    }
}