using System;
using System.Linq;

namespace LibraryOFBabel.Simulation.Algorithms
{
    using LibraryOFBabel.Simulation;

    /// <summary>
    /// Factory class that creates and wraps the appropriate disk scheduling algorithm implementation.
    /// Provides a unified interface for executing different scheduling strategies.
    /// </summary>
    public sealed class SchedulingStrategy : IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// The underlying algorithm implementation being used.
        /// </summary>
        private readonly IDiskSchedulingAlgorithm inner;

        /// <summary>
        /// Initializes a new instance of the SchedulingStrategy with the specified algorithm.
        /// </summary>
        /// <param name="algorithm">The scheduling algorithm to use (FCFS, SSTF, SCAN, C-SCAN, LOOK, or C-LOOK).</param>
        public SchedulingStrategy(Simulation.SchedulingAlgorithm algorithm)
        {
            // Map the algorithm enum to the corresponding implementation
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

        /// <summary>
        /// Delegates request selection to the underlying algorithm implementation.
        /// </summary>
        /// <param name="state">The current simulation state containing pending requests.</param>
        /// <returns>The position of the next request to service.</returns>
        public int ChooseNextRequest(SimulationState state)
        {
            return inner.ChooseNextRequest(state);
        }
    }
}
