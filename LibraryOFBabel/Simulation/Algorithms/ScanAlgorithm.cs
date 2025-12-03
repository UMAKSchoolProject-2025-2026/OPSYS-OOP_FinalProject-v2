using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the SCAN and Circular SCAN (C-SCAN) disk scheduling algorithms.
    /// SCAN moves in one direction to the disk edge, then reverses.
    /// C-SCAN moves in one direction to the disk edge, then wraps to the opposite edge.
    /// </summary>
    internal sealed class ScanAlgorithm : IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// Indicates whether to use circular (C-SCAN) behavior or standard SCAN behavior.
        /// </summary>
        private readonly bool wrap;

        /// <summary>
        /// Initializes a new instance of the ScanAlgorithm.
        /// </summary>
        /// <param name="wrap">If true, uses C-SCAN behavior (wrap to opposite edge). If false, uses standard SCAN (reverse direction).</param>
        public ScanAlgorithm(bool wrap)
        {
            this.wrap = wrap;
        }

        /// <summary>
        /// Selects the next request to service using SCAN or C-SCAN logic.
        /// Prioritizes requests in the current direction, moving to disk boundaries before reversing or wrapping.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, disk size, and pending requests.</param>
        /// <returns>The position of the next request or disk boundary to move to.</returns>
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
            
            /// <summary>
            /// Total disk size, used to determine boundary positions.
            /// </summary>
            int disk = Math.Max(1, state.DiskSize);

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

                // Move to disk end boundary before reversing or wrapping
                if (head != disk - 1)
                {
                    return disk - 1;
                }

                if (wrap)
                {
                    // C-SCAN: Wrap to smallest pending request (logical jump from end to start)
                    int min = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] < min) min = buff[i];
                    state.LastOperationWasWrap = true;
                    return min;
                }

                // SCAN: Reverse direction and service largest behind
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

                // Move to disk start boundary before reversing or wrapping
                if (head != 0) return 0;

                if (wrap)
                {
                    // C-SCAN: Wrap to largest pending request (logical jump from start to end)
                    int max = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] > max) max = buff[i];
                    state.LastOperationWasWrap = true;
                    return max;
                }

                // SCAN: Reverse direction and service smallest ahead
                if (smallestAhead.HasValue) return smallestAhead.Value;

                // Fallback to largest request if no requests found in expected positions
                int fallbackMax = buff[0];
                for (int i = 1; i < n; i++) if (buff[i] > fallbackMax) fallbackMax = buff[i];
                return fallbackMax;
            }
        }
    }
}
