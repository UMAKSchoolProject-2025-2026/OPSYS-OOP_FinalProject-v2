using System;
using System.Linq;

namespace LibraryOFBabel.Simulation.Algorithms
{
    using LibraryOFBabel.Simulation;

    public sealed class SchedulingStrategy : IDiskSchedulingAlgorithm
    {
        private readonly IDiskSchedulingAlgorithm inner;

        public SchedulingStrategy(Simulation.SchedulingAlgorithm algorithm)
        {
            inner = algorithm switch
            {
                Simulation.SchedulingAlgorithm.FCFS => new FCFSAlgorithm(),
                Simulation.SchedulingAlgorithm.SSTF => new SSTFAlgorithm(),
                Simulation.SchedulingAlgorithm.SCAN => new ScanAlgorithm(wrap: false),
                Simulation.SchedulingAlgorithm.CSCAN => new ScanAlgorithm(wrap: true),
                Simulation.SchedulingAlgorithm.LOOK => new LookAlgorithm(wrap: false),
                Simulation.SchedulingAlgorithm.CLOOK => new LookAlgorithm(wrap: true),
                _ => new FCFSAlgorithm()
            };
        }

        public int ChooseNextRequest(SimulationState state)
        {
            return inner.ChooseNextRequest(state);
        }
    }
}
