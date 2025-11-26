using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    internal sealed class SSTFAlgorithm : IDiskSchedulingAlgorithm
    {
        public int ChooseNextRequest(SimulationState state)
        {
            int n = state.FillReusableRequestBuffer();
            if (n == 0) throw new InvalidOperationException("No pending requests");

            var buff = state.reusableRequestBuffer;
            int head = state.HeadPosition;

            int bestIndex = 0;
            int bestDistance = Math.Abs(buff[0] - head);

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
