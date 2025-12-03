using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Implements the SCAN and Circular SCAN (C-SCAN) disk scheduling algorithms.
    /// SCAN moves in one direction servicing requests, then reverses direction.
    /// C-SCAN moves in one direction, then wraps to the opposite end to continue in the same direction.
    /// </summary>
    public static class SCAN
    {
        /// <summary>
        /// Simulates the SCAN or C-SCAN algorithm and calculates total seek distance and visit order.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, and pending requests.</param>
        /// <param name="circular">If true, uses C-SCAN behavior (wrap to opposite end). If false, uses standard SCAN (reverse direction).</param>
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

            // No requests to service
            if (pending.Count == 0)
            {
                return (0, new List<int>());
            }

            /// <summary>
            /// Accumulated seek distance for servicing all requests.
            /// </summary>
            long total = 0;
            
            /// <summary>
            /// Current head position, updated as requests are serviced.
            /// </summary>
            int head = state.HeadPosition;
            
            /// <summary>
            /// Total disk size, used to determine end boundaries.
            /// </summary>
            int disk = Math.Max(1, state.DiskSize);
            
            /// <summary>
            /// Direction of head movement: 1 for increasing (right), -1 for decreasing (left).
            /// </summary>
            int dir = state.Direction >= 0 ? 1 : -1;
            
            /// <summary>
            /// List of positions visited, including disk boundaries.
            /// </summary>
            var visit = new List<int>(pending.Count);

            if (dir >= 0)
            {
                // Service requests to the right (at or above head position)
                var right = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                
                // Requests to the left (below head position) will be serviced after reaching the end
                var left = pending.Where(r => r < head).OrderBy(r => r).ToList();

                // Service right side in ascending order
                foreach (var r in right)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                // Move head to the disk end boundary before reversing or wrapping
                if (head != disk - 1)
                {
                    total += Math.Abs((disk - 1) - head);
                    head = disk - 1;
                    if (!visit.Contains(head))
                        visit.Add(head);
                }

                if (circular)
                {
                    // C-SCAN: Wrap from end to start (physical movement across disk)
                    total += (disk - 1);
                    head = 0;
                    if (!visit.Contains(head))
                        visit.Add(head);

                    // Service left side in ascending order
                    foreach (var r in left)
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
                else
                {
                    // SCAN: Reverse direction and service left side in descending order
                    var leftDesc = left.OrderByDescending(r => r).ToList();
                    foreach (var r in leftDesc)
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
                
                // Requests to the right (above head position) will be serviced after reaching the start
                var right = pending.Where(r => r > head).OrderBy(r => r).ToList();

                // Service left side in descending order
                foreach (var r in left)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                // Move head to the disk start boundary before reversing or wrapping
                if (head != 0)
                {
                    total += Math.Abs(head - 0);
                    head = 0;
                    if (!visit.Contains(head))
                        visit.Add(head);
                }

                if (circular)
                {
                    // C-SCAN: Wrap from start to end (physical movement across disk)
                    total += (disk - 1);
                    head = disk - 1;
                    if (!visit.Contains(head))
                        visit.Add(head);

                    // Service right side in descending order from the end
                    var rightDesc = right.OrderByDescending(r => r).ToList();
                    foreach (var r in rightDesc)
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
                else
                {
                    // SCAN: Reverse direction and service right side in ascending order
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
