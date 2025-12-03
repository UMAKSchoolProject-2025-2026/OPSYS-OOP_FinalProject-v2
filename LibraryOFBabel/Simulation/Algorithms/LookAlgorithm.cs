using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the LOOK and Circular LOOK (C-LOOK) disk scheduling algorithms.
    /// LOOK moves in one direction until no more requests exist, then reverses.
    /// C-LOOK wraps to the furthest request in the same direction after servicing one side.
    /// </summary>
    internal sealed class LookAlgorithm : IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// Indicates whether to use circular (C-LOOK) behavior or standard LOOK behavior.
        /// </summary>
        private readonly bool wrap;

        /// <summary>
        /// Initializes a new instance of the LookAlgorithm.
        /// </summary>
        /// <param name="wrap">If true, uses C-LOOK behavior (wrap to furthest request). If false, uses standard LOOK (reverse direction).</param>
        public LookAlgorithm(bool wrap)
        {
            this.wrap = wrap;
        }

        /// <summary>
        /// Selects the next request to service using LOOK or C-LOOK logic.
        /// Prioritizes requests in the current direction, then handles wrap or reversal.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, and pending requests.</param>
        /// <returns>The position of the next request to service.</returns>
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
            /// Direction of head movement: 1 for increasing (right), -1 for decreasing (left).
            /// </summary>
            int dir = state.Direction >= 0 ? 1 : -1;

            if (dir >= 0)
            {
                /// <summary>
                /// Smallest request at or ahead of the head position.
                /// </summary>
                int? smallestAhead = null;
                
                /// <summary>
                /// Largest request behind the head position.
                /// </summary>
                int? largestBehind = null;

                // Find closest request ahead and furthest request behind
                for (int i = 0; i < n; i++)
                {
                    int r = buff[i];
                    if (r >= head)
                    {
                        if (!smallestAhead.HasValue || r < smallestAhead.Value) smallestAhead = r;
                    }
                    else
                    {
                        if (!largestBehind.HasValue || r > largestBehind.Value) largestBehind = r;
                    }
                }

                // Service next request ahead if available
                if (smallestAhead.HasValue) return smallestAhead.Value;

                if (wrap)
                {
                    // C-LOOK: Wrap to smallest pending request (logical jump)
                    int min = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] < min) min = buff[i];
                    state.LastOperationWasWrap = true;
                    return min;
                }

                // LOOK: Reverse direction and service largest behind
                if (largestBehind.HasValue) return largestBehind.Value;

                // Fallback to smallest request if no requests found in expected positions
                int fallbackMin = buff[0];
                for (int i = 1; i < n; i++) if (buff[i] < fallbackMin) fallbackMin = buff[i];
                return fallbackMin;
            }
            else
            {
                /// <summary>
                /// Largest request at or behind the head position.
                /// </summary>
                int? largestBehind = null;
                
                /// <summary>
                /// Smallest request ahead of the head position.
                /// </summary>
                int? smallestAhead = null;

                // Find closest request behind and furthest request ahead
                for (int i = 0; i < n; i++)
                {
                    int r = buff[i];
                    if (r <= head)
                    {
                        if (!largestBehind.HasValue || r > largestBehind.Value) largestBehind = r;
                    }
                    else
                    {
                        if (!smallestAhead.HasValue || r < smallestAhead.Value) smallestAhead = r;
                    }
                }

                // Service next request behind if available
                if (largestBehind.HasValue) return largestBehind.Value;

                if (wrap)
                {
                    // C-LOOK: Wrap to largest pending request (logical jump)
                    int max = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] > max) max = buff[i];
                    state.LastOperationWasWrap = true;
                    return max;
                }

                // LOOK: Reverse direction and service smallest ahead
                if (smallestAhead.HasValue) return smallestAhead.Value;

                // Fallback to largest request if no requests found in expected positions
                int fallbackMax = buff[0];
                for (int i = 1; i < n; i++) if (buff[i] > fallbackMax) fallbackMax = buff[i];
                return fallbackMax;
            }
        }
    }
}
