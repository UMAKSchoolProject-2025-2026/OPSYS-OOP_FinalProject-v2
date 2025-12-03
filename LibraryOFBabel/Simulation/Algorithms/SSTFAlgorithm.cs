using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the Shortest Seek Time First (SSTF) disk scheduling algorithm.
    /// Always selects the pending request that is closest to the current head position.
    /// </summary>
    internal sealed class SSTFAlgorithm : IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// Selects the next request to service by finding the request with minimum seek distance from current head position.
        /// </summary>
        /// <param name="state">The current simulation state containing head position and pending requests.</param>
        /// <returns>The position of the request with the shortest seek time from the current head position.</returns>
        /// <exception cref="InvalidOperationException">Thrown when there are no pending requests to service.</exception>
        public int ChooseNextRequest(SimulationState state)
        {
            /// <summary>
            /// Number of pending requests copied into the reusable buffer.
            /// </summary>
            int n = state.FillReusableRequestBuffer();
            
            if (n == 0) throw new InvalidOperationException("No pending requests");

            /// <summary>
            /// Reference to the reusable request buffer for efficient processing.
            /// </summary>
            var buff = state.reusableRequestBuffer;
            
            /// <summary>
            /// Current head position.
            /// </summary>
            int head = state.HeadPosition;

            /// <summary>
            /// Index of the request with the minimum seek distance found so far.
            /// </summary>
            int bestIndex = 0;
            
            /// <summary>
            /// Minimum seek distance found so far.
            /// </summary>
            int bestDistance = Math.Abs(buff[0] - head);

            // Find the request with minimum seek distance
            for (int i = 1; i < n; i++)
            {
                int d = Math.Abs(buff[i] - head);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    bestIndex = i;
                }
            }

            return buff[bestIndex];
        }
    }
}
