using System;
using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    internal sealed class FCFSAlgorithm : IDiskSchedulingAlgorithm
    {
        public int ChooseNextRequest(SimulationState state)
        {
            int n = state.FillReusableRequestBuffer();
            if (n == 0) throw new InvalidOperationException("No pending requests");
            return state.reusableRequestBuffer[0];
        }
    }
}
