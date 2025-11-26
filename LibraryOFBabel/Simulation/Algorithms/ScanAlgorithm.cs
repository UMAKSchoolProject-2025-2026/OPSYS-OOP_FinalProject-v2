using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    internal sealed class ScanAlgorithm : IDiskSchedulingAlgorithm
    {
        private readonly bool wrap;

        public ScanAlgorithm(bool wrap)
        {
            this.wrap = wrap;
        }

        public int ChooseNextRequest(SimulationState state)
        {
            int n = state.FillReusableRequestBuffer();
            if (n == 0) throw new InvalidOperationException("No pending requests");

            var buff = state.reusableRequestBuffer;
            int head = state.HeadPosition;
            int dir = state.Direction >= 0 ? 1 : -1;
            int disk = Math.Max(1, state.DiskSize);

            if (dir >= 0)
            {
                int? smallestAhead = null;
                int? largestBehind = null;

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

                if (smallestAhead.HasValue) return smallestAhead.Value;

                if (head != disk - 1)
                {
                    return disk - 1;
                }

                if (wrap)
                {
                    // circular: wrap to smallest pending; mark wrap so engine treats movement as instantaneous
                    int min = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] < min) min = buff[i];
                    state.LastOperationWasWrap = true;
                    return min;
                }

                if (largestBehind.HasValue) return largestBehind.Value;

                int fallbackMin = buff[0];
                for (int i = 1; i < n; i++) if (buff[i] < fallbackMin) fallbackMin = buff[i];
                return fallbackMin;
            }
            else
            {
                int? largestBehind = null;
                int? smallestAhead = null;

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

                if (largestBehind.HasValue) return largestBehind.Value;

                if (head != 0) return 0;

                if (wrap)
                {
                    int max = buff[0];
                    for (int i = 1; i < n; i++) if (buff[i] > max) max = buff[i];
                    state.LastOperationWasWrap = true;
                    return max;
                }

                if (smallestAhead.HasValue) return smallestAhead.Value;

                int fallbackMax = buff[0];
                for (int i = 1; i < n; i++) if (buff[i] > fallbackMax) fallbackMax = buff[i];
                return fallbackMax;
            }
        }
    }
}
