using System;
using System.Collections.Generic;
using System.Linq;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    public static class SCAN
    {
        public static (long TotalDistance, List<int> VisitOrder) Simulate(SimulationState state, bool circular = false)
        {
            if (state is null) throw new ArgumentNullException(nameof(state));
            var pending = new List<int>(state.PendingRequests ?? Enumerable.Empty<int>());
            pending.Sort();

            // no requests -> nothing to move
            if (pending.Count == 0)
            {
                return (0, new List<int>());
            }

            long total = 0;
            int head = state.HeadPosition;
            int disk = Math.Max(1, state.DiskSize);
            int dir = state.Direction >= 0 ? 1 : -1;
            var visit = new List<int>(pending.Count);

            if (dir >= 0)
            {
                var right = pending.Where(r => r >= head).OrderBy(r => r).ToList();
                var left = pending.Where(r => r < head).OrderBy(r => r).ToList(); // ascending

                // service right side (ascending)
                foreach (var r in right)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                // IMPORTANT: Always move head to the end (disk-1) before reversing or wrapping.
                // Add the end position to VisitOrder if not already present so visualizers that
                // draw the head path see the head reach the disk edge.
                if (head != disk - 1)
                {
                    total += Math.Abs((disk - 1) - head);
                    head = disk - 1;
                    if (!visit.Contains(head))
                        visit.Add(head);
                }

                if (circular)
                {
                    // wrap from end to start: physical movement across disk (distance = disk-1)
                    total += (disk - 1);
                    head = 0;
                    if (!visit.Contains(head))
                        visit.Add(head);

                    foreach (var r in left)
                    {
                        total += Math.Abs(head - r);
                        head = r;
                        visit.Add(r);
                    }
                }
                else
                {
                    // reverse direction and service left in descending order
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
                // dir < 0: move left first
                var left = pending.Where(r => r <= head).OrderByDescending(r => r).ToList();
                var right = pending.Where(r => r > head).OrderBy(r => r).ToList(); // ascending

                foreach (var r in left)
                {
                    total += Math.Abs(head - r);
                    head = r;
                    visit.Add(r);
                }

                // Always move head to the start (0) before reversing or wrapping.
                if (head != 0)
                {
                    total += Math.Abs(head - 0);
                    head = 0;
                    if (!visit.Contains(head))
                        visit.Add(head);
                }

                if (circular)
                {
                    // wrap: move from start to end (distance = disk-1)
                    total += (disk - 1);
                    head = disk - 1;
                    if (!visit.Contains(head))
                        visit.Add(head);

                    // service right side but since head is at end, serve in descending order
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
                    // reverse direction and service right ascending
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
