using LibraryOFBabel.Simulation;

namespace LibraryOFBabel.Simulation.Algorithms
{
    public interface IDiskSchedulingAlgorithm
    {
        // Choose the next request to serve based on the provided simulation state.
        // Implementations must throw an InvalidOperationException if there are no pending requests.
        int ChooseNextRequest(SimulationState state);
    }
}
