using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the First-Come, First-Served (FCFS) disk scheduling algorithm.
    /// Requests are serviced in the order they arrive, regardless of seek distance.
    /// </summary>
    internal sealed class FCFSAlgorithm : IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// Selects the next request to service using FCFS logic (first request in the queue).
        /// </summary>
        /// <param name="state">The current simulation state containing pending requests.</param>
        /// <returns>The position of the first pending request in the queue.</returns>
        /// <exception cref="InvalidOperationException">Thrown when there are no pending requests to service.</exception>
        public int ChooseNextRequest(SimulationState state)
        {
            /// <summary>
            /// Number of pending requests copied into the reusable buffer.
            /// </summary>
            int n = state.FillReusableRequestBuffer();
            
            if (n == 0) throw new InvalidOperationException("No pending requests");
            
            // Return the first request in arrival order
            return state.reusableRequestBuffer[0];
        }
    }
}
