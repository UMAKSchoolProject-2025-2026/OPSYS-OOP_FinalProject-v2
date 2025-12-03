using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the Circular LOOK (C-LOOK) disk scheduling algorithm.
    /// Services requests in one direction, then wraps to the smallest pending request and continues in the same direction.
    /// </summary>
    public static class CLOOK
    {
        /// <summary>
        /// Simulates the C-LOOK algorithm and calculates total seek distance and visit order.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, and pending requests.</param>
        /// <returns>A tuple containing the total seek distance and the order in which requests are visited.</returns>
        /// <exception cref="ArgumentNullException">Thrown when state is null.</exception>
        public static (long TotalDistance, List<int> VisitOrder) Simulate(SimulationState state)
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
                
                // Requests to the left (below head position) will be serviced after wrapping
                var left = pending.Where(r => r < head).OrderBy(r => r).ToList();

                foreach (var r in right)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                if (left.Count == 0) return (total, visit);

                // Wrap to smallest pending request (no seek cost for the wrap in C-LOOK)
                int smallest = left.First();
                head = smallest;

                // Service remaining requests in ascending order
                foreach (var r in left)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }
            }
            else
            {
                // Service requests to the left (at or below head position)
                var left = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                
                // Requests to the right (above head position) will be serviced after wrapping
                var right = pending.Where(r => r > head).OrderByDescending(r => r).ToList();

                foreach (var r in left)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                if (right.Count == 0) return (total, visit);

                // Wrap to largest pending request (no seek cost for the wrap in C-LOOK)
                int largest = right.First();
                head = largest;

                // Service remaining requests in descending order
                foreach (var r in right)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }
            }

            return (total, visit);
        }
    }
}
