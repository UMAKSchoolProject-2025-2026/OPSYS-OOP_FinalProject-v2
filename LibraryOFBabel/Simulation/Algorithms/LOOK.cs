using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the LOOK and Circular LOOK (C-LOOK) disk scheduling algorithms.
    /// LOOK moves in one direction until no more requests exist, then reverses.
    /// C-LOOK moves in one direction, then wraps to the furthest request in the same direction and continues.
    /// Unlike SCAN, LOOK algorithms do not travel to disk boundaries.
    /// </summary>
    public static class LOOK
    {
        /// <summary>
        /// Simulates the LOOK or C-LOOK algorithm and calculates total seek distance and visit order.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, and pending requests.</param>
        /// <param name="circular">If true, uses C-LOOK behavior (wrap to furthest request). If false, uses standard LOOK (reverse direction).</param>
        /// <returns>A tuple containing the total seek distance and the order in which requests are visited.</returns>
        /// <exception cref="ArgumentNullException">Thrown when state is null.</exception>
        public static (long TotalDistance, List<int> VisitOrder) Simulate(SimulationState state, bool circular = false)
        {
            if (state is null) throw new ArgumentNullException(nameof(state));
            
            /// <summary>
            /// Local copy of pending requests sorted in ascending order.
            /// </summary>
            var pending = new List<int>(state.PendingRequests ?? Enumerable.Empty<int>());
            pending.Sort();
            
            /// <summary>
            /// Accumulated seek distance for servicing all requests.
            /// </summary>
            long total = 0;
            
            /// <summary>
            /// Current head position, updated as requests are serviced.
            /// </summary>
            int head = state.HeadPosition;
            
            /// <summary>
            /// Direction of head movement: 1 for increasing (right), -1 for decreasing (left).
            /// </summary>
            int dir = state.Direction >= 0 ? 1 : -1;
            
            /// <summary>
            /// List of requests in the order they will be visited.
            /// </summary>
            var visit = new List<int>(pending.Count);

            if (dir >= 0)
            {
                // Service requests to the right (at or above head position)
                var right = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                
                // Requests to the left (below head position) serviced after reversing or wrapping
                var left = pending.Where(r => r < head).OrderByDescending(r => r).ToList();

                foreach (var r in right)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                if (left.Count == 0) return (total, visit);

                if (circular)
                {
                    // C-LOOK: Wrap to smallest pending request (logical jump, no physical travel)
                    var smallest = pending.Min();
                    head = smallest;

                    // Service remaining requests starting from smallest in ascending order
                    foreach (var r in pending.Where(r => r >= smallest && r < head).OrderBy(r => r))
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }

                    // Service left side in ascending order from smallest
                    foreach (var r in left.OrderBy(r => r))
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
                else
                {
                    // LOOK: Reverse direction and service left side in descending order
                    foreach (var r in left)
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
            }
            else
            {
                // Service requests to the left (at or below head position)
                var left = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                
                // Requests to the right (above head position) serviced after reversing or wrapping
                var right = pending.Where(r => r > head).OrderBy(r => r).ToList();

                foreach (var r in left)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                if (right.Count == 0) return (total, visit);

                if (circular)
                {
                    // C-LOOK: Wrap to largest pending request (logical jump, no physical travel)
                    var largest = pending.Max();
                    head = largest;
                    
                    // Service right side in descending order from largest
                    foreach (var r in right.OrderByDescending(r => r))
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
                else
                {
                    // LOOK: Reverse direction and service right side in ascending order
                    foreach (var r in right)
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
            }

            return (total, visit);
        }
    }
}
