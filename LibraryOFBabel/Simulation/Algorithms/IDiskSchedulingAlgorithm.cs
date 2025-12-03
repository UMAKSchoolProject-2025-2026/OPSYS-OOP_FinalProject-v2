using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    /// <summary>
    /// Defines the contract for disk scheduling algorithms.
    /// Implementations must select the next request to service based on the current simulation state.
    /// </summary>
    public interface IDiskSchedulingAlgorithm
    {
        /// <summary>
        /// Selects the next request to service based on the provided simulation state.
        /// </summary>
        /// <param name="state">The current simulation state containing head position, direction, and pending requests.</param>
        /// <returns>The track number of the next request to service.</returns>
        /// <exception cref="System.InvalidOperationException">Thrown when there are no pending requests to service.</exception>
        int ChooseNextRequest(SimulationState state);
    }
}
